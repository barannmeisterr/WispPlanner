/* WispPlanner — POP Site Analizi | Otomatik senaryo karşılaştırması */
(function () {
    'use strict';

    const CONFIG = {
        candidatesEndpoint: '/api/pop-adaylari',
        antennaEndpoint: '/api/pop-optimization/optimize-antennas',
        geometricEndpoint: '/api/pop-optimization/optimize',
        defaultRadius: 3000,
        // Mevcut backend frekans ve link bütçesi parametrelerini istiyorsa,
        // bunlar yalnızca analiz profili olarak gönderilir; optimize edilmez.
        profile: {
            frequencyMHz: 5800,
            transmitPowerDbm: 25,
            receiverSensitivityDbm: -78,
            subscriberGainDbi: 20,
            fadeMarginDb: 10,
            additionalLossDb: 0
        },
        // Farklı DTO alanları için yalnızca bu fonksiyonu değiştirmeniz yeterli.
        buildAntennaRequest(popId) {
            // PopOptimizationRequest: yalnızca bu iki alan JSON body içinde.
            return {
                popCandidateId: popId,
                subscriberGainDbi: this.profile.subscriberGainDbi
            };
        },
        buildAntennaUrl(radiusMeters) {
            const query = new URLSearchParams({
                radiusMeters: String(radiusMeters),
                frequencyMHz: String(this.profile.frequencyMHz),
                transmitPowerDbm: String(this.profile.transmitPowerDbm),
                receiverSensitivityDbm: String(this.profile.receiverSensitivityDbm),
                fadeMarginDb: String(this.profile.fadeMarginDb),
                additionalLossDb: String(this.profile.additionalLossDb),
                azimuthStepDegrees: '1'
            });
            return `${this.antennaEndpoint}?${query}`;
        }
    };

    const state = {
        initialized: false, initPromise: null, map: null,
        candidates: [], selectedCandidate: null, radius: CONFIG.defaultRadius,
        activeScenario: '90', scenarios: [], selectedTarget: null,
        mapMode: 'coverage', runId: 0, abortController: null,
        popMarker: null, radiusCircle: null, sectorPolygon: null,
        targetMarker: null, targetLine: null, geometryResults: null,
        layerGroup: null
    };

    const $ = id => document.getElementById(id);
    const number = value => value === null || value === undefined || value === '' ? null : (Number.isFinite(Number(value)) ? Number(value) : null);
    const fmt = (v, digits = 0) => number(v) === null ? '—' : Number(v).toLocaleString('tr-TR', { maximumFractionDigits: digits, minimumFractionDigits: digits });
    const escapeHtml = value => String(value ?? '').replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
    const first = (obj, ...keys) => keys.map(k => obj?.[k]).find(v => v !== undefined && v !== null);
    const normalizeAngle = deg => ((deg % 360) + 360) % 360;
    const rad = deg => deg * Math.PI / 180;
    const deg = radian => radian * 180 / Math.PI;
    const SCENARIOS = [
        { key: '90', title: '90° Sektör (5 GHz)', color: '#18d58a', icon: '◔', target: 90 },
        { key: '120', title: '120° Sektör (5 GHz)', color: '#2585ff', icon: '◕', target: 120 },
        { key: '360', title: 'Omni 360° (5 GHz)', color: '#a16bfa', icon: '◎', target: 360 }
    ];

    function status(message, kind = 'info') {
        const node = $('psaAnalysisStatus');
        if (node) { node.textContent = message; node.dataset.kind = kind; }
    }

    function createInterface() {
        const root = $('popSiteWorkspace');
        if (!root) { console.error('popSiteWorkspace bulunamadı'); return false; }
        root.innerHTML = `
      <div class="psa-shell">
        <aside class="psa-sidebar">
          <header class="psa-sidebar-heading">
            <span class="psa-heading-icon">⌖</span>
            <div><h2>POP Site Analizi</h2><p>Seçilen POP noktası için otomatik anten analizi</p></div>
          </header>
          <div class="psa-section">
            <h3>Analiz Edilecek POP</h3>
            <select id="psaCandidateSelect" aria-label="POP seç"> <option>Yükleniyor...</option> </select>
            <div class="psa-pop-card"><div class="psa-pop-symbol">◎</div><div class="psa-pop-information">
              <strong id="psaPopTitle">POP seçilmedi</strong><span id="psaPopSubtitle">Bir POP seçiniz</span>
              <span class="psa-status-tag">Kaydedilmiş</span>
            </div></div>
            <p id="psaDataSource" class="psa-help"></p>
            <h3 class="psa-section-subtitle">Analiz Kapsamı</h3>
            <div class="psa-radius-group" role="group" aria-label="Analiz yarıçapı">
              <button type="button" data-radius="1000">1 km</button>
              <button type="button" data-radius="3000" class="active">3 km</button>
              <button type="button" data-radius="5000">5 km</button>
              <button type="button" data-radius="10000">10 km</button>
            </div>
            <button type="button" id="psaUpdateButton" class="psa-primary-button">▶ Analizi Başlat</button>
            <p id="psaAnalysisStatus" class="psa-help" role="status" aria-live="polite">Analiz için hazır.</p>
            <div class="psa-explain"><strong>ϟ Otomatik Analiz</strong><p>Sistem, uygun antenleri karşılaştırarak 90°, 120° ve 360° senaryolarını ayrı ayrı değerlendirir. Gerçek anten bulunamayan senaryo sonuçsuz bırakılır.</p></div>
          </div>
          <details class="psa-details"><summary>POP yükseklik bilgileri</summary>

<div class="psa-elevation-grid">
    <div>
        <span>DTM</span>
        <strong id="psaDtm">—</strong>
    </div>

    <div>
        <span>DSM</span>
        <strong id="psaDsm">—</strong>
    </div>

    <div>
        <span>DSM − DTM</span>
        <strong id="psaHeight">—</strong>
    </div>

    <div>
        <span>Ölçülen Bina Yüksekliği</span>
        <strong id="psaBuildingHeight">—</strong>
    </div>

    <div>
        <span>Anten Montaj Yüksekliği</span>
        <strong id="psaAntennaHeight">—</strong>
    </div>

    <div>
        <span>Antenin Zeminden Yüksekliği</span>
        <strong id="psaAntennaAgl">—</strong>
    </div>
</div>

            <p class="psa-help">DSM − DTM farkı ölçülmüş bina yüksekliği değildir.</p>
          </details>
          <details class="psa-details"><summary>Saha notları</summary><p id="psaFieldNote" class="psa-note">—</p><p id="psaCompetitorNote" class="psa-note">—</p></details>
        </aside>
        <main class="psa-main">
          <section class="psa-map-panel">
            <div id="psaMap"></div>
            <nav class="psa-map-tabs" aria-label="Harita analizi">
              <button class="active" type="button" data-tab="coverage">◉ Kapsama</button>
          
            </nav>
            <div class="psa-map-layers"><h3>Katmanlar</h3>
              <label><input id="psaShowSector" type="checkbox" checked> Sektör</label>
              <label><input id="psaShowRadius" type="checkbox" checked> Analiz Yarıçapı</label>
              <label class="psa-muted"><input type="checkbox" disabled> Arazi (DTM)</label>
              <label class="psa-muted"><input type="checkbox" disabled> Yüzey (DSM)</label>
              <p class="psa-help">DTM/DSM raster katmanları henüz bağlanmadı.</p>
            </div>
            <div class="psa-map-caption"><span id="psaMapMode">Analiz bekleniyor</span><span id="psaRadiusInfo">3 km</span></div>
          </section>
          <section class="psa-results-panel">
            <div class="psa-results-header">
              <div class="psa-result-tabs"><button type="button" class="active" data-result-tab="results">◉ Analiz Sonuçları</button>
                <button type="button" data-result-tab="compare">♧ Karşılaştırma</button>
                <button type="button" data-result-tab="summary">▣ Özet</button></div>
              <div class="psa-slider-controls"><span>Senaryoları yana kaydır</span>
                <button id="psaPrev" type="button" aria-label="Önceki senaryo">‹</button>
                <button id="psaNext" type="button" aria-label="Sonraki senaryo">›</button></div>
            </div>
            <div id="psaResultsContent" class="psa-results-content">
              <div id="psaScenarioTrack" class="psa-scenario-track" aria-label="Anten senaryoları"></div>
              <div id="psaCompare" class="psa-compare" hidden></div>
              <div id="psaSummary" class="psa-summary" hidden></div>
            </div>
            <p class="psa-results-footnote">RF eşik sonucu, LOS/Fresnel doğrulaması değildir. Sektör çizimleri geometrik gösterimdir.</p>
          </section>
          <section class="psa-target-panel">
            <strong>Haritadan hedef seç</strong>
            <span>Mesafe: <b id="psaDistance">—</b></span>
            <span>Azimut: <b id="psaBearing">—</b></span>
            <span>Sektör içinde: <b id="psaInsideSector">—</b></span>
            <span>FSPL: <b id="psaFspl">—</b></span>
          </section>
        </main>
      </div>`;
        renderScenarios();
        return true;
    }

    function initializeMap() {
        state.map = L.map('psaMap', { zoomControl: true }).setView([37.02534, 30.608], 13);
        const satellite = L.tileLayer('https://server.arcgisonline.com/ArcGIS/rest/services/World_Imagery/MapServer/tile/{z}/{y}/{x}', { attribution: 'Tiles © Esri', maxZoom: 19 });
        const osm = L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', { attribution: '© OpenStreetMap', maxZoom: 19 });
        satellite.addTo(state.map);
        L.control.layers({ 'Esri Uydu': satellite, 'OpenStreetMap': osm }, null, { position: 'bottomleft', collapsed: true }).addTo(state.map);
        state.map.on('click', event => selectTarget(event.latlng));
    }

    function normalizeCandidate(r) {
        if (!r || !r.id) return null;

        const latitude = number(first(r, 'latitude', 'lat'));
        const longitude = number(first(r, 'longitude', 'lng'));

        if (
            latitude === null ||
            longitude === null ||
            Math.abs(latitude) > 90 ||
            Math.abs(longitude) > 180
        ) {
            return null;
        }

        return {
            id: String(r.id),
            name: String(r.name ?? 'İsimsiz POP'),

            latitude,
            longitude,

            locationDescription: first(
                r,
                'locationDescription',
                'konumTarifi',
                'konum_tarifi'
            ) ?? '',

            dtmElevation: number(first(
                r,
                'dtmYukseklik',
                'dtmElevation',
                'dtm_yukseklik'
            )),

            dsmElevation: number(first(
                r,
                'dsmYukseklik',
                'dsmElevation',
                'dsm_yukseklik'
            )),

            buildingHeight: number(first(
                r,
                'olculenYapiYuksekligi',
                'measuredBuildingHeightMeters',
                'buildingHeight'
            )),

            antennaHeight: number(first(
                r,
                'antenYuksekligi',
                'antennaHeight'
            )),

            antennaAgl: null,

            fieldNote: first(
                r,
                'fieldNote',
                'sahaGozlemNotu',
                'saha_gozlem_notu'
            ) ?? '',

            competitorNote: first(
                r,
                'competitorNote',
                'rakipPazarNotu',
                'rakip_pazar_notu'
            ) ?? ''
        };
    }

    async function loadCandidates() {
        try {
            const response = await fetch(CONFIG.candidatesEndpoint, { headers: { Accept: 'application/json' } });
            if (!response.ok) throw new Error(`HTTP ${response.status}`);
            const payload = await response.json();
            const records = Array.isArray(payload) ? payload : first(payload, 'candidates', 'items', 'data');
            if (!Array.isArray(records)) throw new Error('POP listesi beklenen biçimde değil.');
            state.candidates = records.map(normalizeCandidate).filter(Boolean);
            $('psaDataSource').textContent = 'Veri kaynağı: PostgreSQL API';
        } catch (error) {
            state.candidates = [];
            $('psaDataSource').textContent = `POP adayları alınamadı: ${error.message}`;
            status('POP API bağlantısını kontrol edin.', 'error');
        }
        const select = $('psaCandidateSelect');
        select.replaceChildren();
        if (!state.candidates.length) {
            select.add(new Option('POP bulunamadı', '')); select.disabled = true; return;
        }
        state.candidates.forEach(c => select.add(new Option(c.name, c.id)));
        const preferred = state.candidates.find(c => c.id === 'ffacde65-2063-4ecd-b574-64c242ad4b5a') ?? state.candidates[0];
        select.value = preferred.id;
        selectCandidate(preferred.id);
    }

    function selectCandidate(id) {
        const candidate = state.candidates.find(c => c.id === id);
        if (!candidate) return;
        cancelAnalysis();
        state.selectedCandidate = candidate;
        state.scenarios = []; state.geometryResults = null;
        state.activeScenario = '90'; state.selectedTarget = null;
        removeLayer('targetMarker'); removeLayer('targetLine');
        ['psaDistance', 'psaBearing', 'psaInsideSector', 'psaFspl'].forEach(k => $(k).textContent = '—');
        $('psaPopTitle').textContent = candidate.name;
        $('psaPopSubtitle').textContent = `${candidate.locationDescription} · ${candidate.latitude.toFixed(6)}° N, ${candidate.longitude.toFixed(6)}° E`;
        $('psaDtm').textContent = candidate.dtmElevation == null ? '—' : `${fmt(candidate.dtmElevation, 2)} m`;
        $('psaDsm').textContent = candidate.dsmElevation == null ? '—' : `${fmt(candidate.dsmElevation, 2)} m`;
        $('psaHeight').textContent = number(candidate.dtmElevation) === null || number(candidate.dsmElevation) === null ? '—' : `${fmt(Number(candidate.dsmElevation) - Number(candidate.dtmElevation), 2)} m`;

        const buildingHeight = number(candidate.buildingHeight);
        const antennaHeight = number(candidate.antennaHeight);

        $('psaBuildingHeight').textContent =
            buildingHeight === null
                ? '—'
                : `${fmt(buildingHeight, 2)} m`;

        $('psaAntennaHeight').textContent =
            antennaHeight === null
                ? '—'
                : `${fmt(antennaHeight, 2)} m`;

        const antennaAgl =
            buildingHeight !== null && antennaHeight !== null
                ? buildingHeight + antennaHeight
                : null;

        $('psaAntennaAgl').textContent =
            antennaAgl === null
                ? '—'
                : `${fmt(antennaAgl, 2)} m`;



        $('psaFieldNote').textContent = candidate.fieldNote || 'Saha notu yok.';
        $('psaCompetitorNote').textContent = candidate.competitorNote || 'Rakip notu yok.';
        status('Analiz için hazır.'); renderScenarios(); updateMap(true);
    }

    function cancelAnalysis() {
        state.runId += 1;
        if (state.abortController) state.abortController.abort();
        state.abortController = null;
        $('psaUpdateButton')?.removeAttribute('disabled');
    }

    async function postJson(url, body, signal) {
        const response = await fetch(url, {
            method: 'POST', headers: { 'Content-Type': 'application/json', Accept: 'application/json' },
            body: JSON.stringify(body), signal
        });
        if (!response.ok) {
            let detail = '';
            try { const p = await response.json(); detail = p?.error ?? p?.title ?? p?.detail ?? ''; } catch (_) { }
            throw new Error(`${url}: HTTP ${response.status}${detail ? ' — ' + detail : ''}`);
        }
        return response.json();
    }

    // AutomaticAntennaOptimizationDto ve AntennaOptimizationResultDto
    // ASP.NET Core varsayılan camelCase JSON sözleşmesine birebir eşlenir.
    function normalizeAntenna(raw, totalBuildingCount) {
        if (!raw || typeof raw !== 'object') return null;
        const model = raw.modelName;
        const beamwidth = number(raw.beamwidthDegrees);
        const gain = number(raw.nominalGainDbi);
        const azimuth = number(raw.bestAzimuthDegrees);
        const txPower = 25;
        const rxPower = number(raw.averageReceivedPowerDbm);
        const count = number(raw.reachableBuildingCount);
        const percent = number(raw.coveragePercentage);
        if (!model || beamwidth === null || gain === null || azimuth === null || count === null) return null;
        return {
            model: String(model),
            manufacturer: String(raw.manufacturer ?? ''),
            polarization: String(raw.polarization ?? ''),
            beamwidth, gain, azimuth, txPower,rxPower, count,
            total: totalBuildingCount,
            percent,
            sha: raw.patternSha256 ?? null
        };
    }

    function extractAntennas(payload) {
        if (!payload || !Array.isArray(payload.antennas)) {
            if (payload?.evaluatedAntennaCount === 0) return [];
            throw new Error('Anten API yanıtında antennas dizisi yok. Backend DTO sözleşmesini kontrol edin.');
        }
        const total = number(payload.totalBuildingCount);
        return payload.antennas.map(a => normalizeAntenna(a, total)).filter(Boolean);
    }

    function scenarioMatches(antenna, scenario) {
        if (
            antenna.beamwidth === null ||
            !antenna.model ||
            antenna.gain === null
        ) {
            return false;
        }

        const model = antenna.model.trim().toUpperCase();
        const manufacturer = antenna.manufacturer
            .trim()
            .toUpperCase();

        const isUbiquiti =
            manufacturer.includes('UBIQUITI');

        // Üretici modeli bilinen 120° sınıfı sektör anteni.
        // RF hesaplarında gerçek MSI paterni kullanılmaya devam eder.
        if (isUbiquiti && model === 'AM-5G19-120') {
            return scenario.target === 120;
        }

        // Üretici modeli bilinen Omni anten.
        if (isUbiquiti && model === 'AMO-5G13') {
            return scenario.target === 360;
        }

        // Diğer antenlerde mevcut hüzme sınıflandırması.
        if (scenario.target === 360) {
            return antenna.beamwidth >= 350;
        }

        return Math.abs(
            antenna.beamwidth - scenario.target
        ) <= 10;
    }

    function normalizeGeometric(payload) {
        const records = Array.isArray(payload) ? payload : first(payload, 'configurations', 'results', 'sectors');
        if (!Array.isArray(records)) return [];
        return records.map(x => ({
            type: String(first(x, 'configuration', 'configurationType', 'type') ?? ''),
            beamwidth: number(first(x, 'beamwidthDegrees', 'beamwidth')),
            count: number(first(x, 'coveredBuildingCount', 'buildingCount')),
            total: number(first(payload, 'totalBuildingCount', 'buildingCount')),
            percent: number(first(x, 'coveragePercentage', 'coveragePercent')),
            azimuth: number(first(x, 'azimuthDegrees') ?? first(x?.sectors?.[0], 'azimuthDegrees'))
        }));
    }

    function findGeometry(key) {
        const items = state.geometryResults ?? [];
        return items.find(x => {
            const t = x.type.toLowerCase();
            if (key === '360') return t.includes('omni') || t === '3' || x.beamwidth === 360;
            if (key === '120') return t.includes('120') || t === '2' || x.beamwidth === 120;
            return (t.includes('90') && !t.includes('four') && !t.includes('4')) || t === '1' || x.beamwidth === 90;
        });
    }

    function pickScenarios(antennas) {
        const used = new Set();
        return SCENARIOS.map(spec => {
            const matches = antennas.filter(a => scenarioMatches(a, spec) && !used.has(a.sha || `${a.manufacturer}:${a.model}:${a.beamwidth}`));
            // Sonuçlarda gerçek RF sayımı varsa ona göre sırala. Sadece metadata varsa kazanım üzerinden seçme.
            matches.sort((a, b) => (b.count ?? -1) - (a.count ?? -1) || (b.percent ?? -1) - (a.percent ?? -1));
            const best = matches[0] ?? null;
            if (best) used.add(best.sha || `${best.manufacturer}:${best.model}:${best.beamwidth}`);
            const geometry = findGeometry(spec.key);
            return { ...spec, antenna: best, geometry, available: !!best };
        });
    }

    async function runAnalysis() {
        const pop = state.selectedCandidate;
        if (!pop) { status('Önce POP seçin.', 'error'); return; }
        cancelAnalysis();
        const runId = state.runId;
        const controller = new AbortController();
        state.abortController = controller;
        const button = $('psaUpdateButton');
        button.disabled = true; button.textContent = '◌ Analiz yapılıyor...';
        status('Antenler karşılaştırılıyor, lütfen bekleyin.');
        state.scenarios = []; state.geometryResults = null; renderScenarios();
        try {
            const antennaBody = CONFIG.buildAntennaRequest(pop.id);
            const geometryBody = { popCandidateId: pop.id, subscriberGainDbi: CONFIG.profile.subscriberGainDbi };
            const radius = `?radiusMeters=${encodeURIComponent(state.radius)}`;
            const [antennaResult, geometryResult] = await Promise.allSettled([
                postJson(CONFIG.buildAntennaUrl(state.radius), antennaBody, controller.signal),
                postJson(CONFIG.geometricEndpoint + radius, geometryBody, controller.signal)
            ]);
            if (runId !== state.runId) return;
            if (geometryResult.status === 'fulfilled') state.geometryResults = normalizeGeometric(geometryResult.value);
            if (antennaResult.status !== 'fulfilled') throw antennaResult.reason;
            const antennas = extractAntennas(antennaResult.value);
            state.scenarios = pickScenarios(antennas);
            const available = state.scenarios.filter(s => s.available);
            state.activeScenario = available[0]?.key ?? '90';
            renderScenarios(); updateMap(false);
            if (available.length) {
                const missing = state.scenarios.filter(s => !s.available).map(s => s.target + '°');
                status(`${available.length} senaryo için anten bulundu.${missing.length ? ' Uygun anten bulunamayan: ' + missing.join(', ') + '.' : ''}`, 'success');
            } else status('Bu frekans ve hüzmeler için uygun doğrulanmış anten sonucu bulunamadı.', 'warning');
            if (geometryResult.status === 'rejected') console.warn('Geometrik API yanıtı alınamadı:', geometryResult.reason);
        } catch (error) {
            if (error.name !== 'AbortError' && runId === state.runId) {
                status(`Analiz başarısız: ${error.message}`, 'error');
                console.error('POP analiz hatası:', error);
                renderScenarios();
            }
        } finally {
            if (runId === state.runId) {
                button.disabled = false; button.textContent = '▶ Analizi Başlat';
                state.abortController = null;
            }
        }
    }

  
function cardHtml(s) {
    const a = s.antenna;
    const selected = s.key === state.activeScenario;

    const percent = a
        ? (a.percent ?? (
            a.count !== null && a.total > 0
                ? 100 * a.count / a.total
                : null
        ))
        : null;

    const percentValid =
        percent !== null &&
        percent >= 0 &&
        percent <= 100;

    const total = a?.total ?? s.geometry?.total ?? null;

    return `
        <button
            type="button"
            class="psa-scenario-card ${selected ? 'is-selected' : ''} ${!a ? 'is-unavailable' : ''}"
            data-scenario="${s.key}"
            style="--scenario-color:${s.color}"
            aria-pressed="${selected}">

            <div class="psa-card-title">
                <span class="psa-card-icon">${s.icon}</span>
                <strong>${escapeHtml(s.title)}</strong>
                ${selected && a
                    ? '<span class="psa-card-tag">Seçili</span>'
                    : ''}
            </div>

            ${a ? `

                <!-- ANTEN MODELİ -->
                <div class="psa-card-model">
                    ♧ ${escapeHtml(
                        [a.manufacturer, a.model]
                            .filter(Boolean)
                            .join(' ')
                    )}
                </div>

                <!-- 1. SATIR: AZİMUT, HÜZME, KAZANÇ -->
                <div class="psa-card-stats">

                    <div>
                        <small>Azimut</small>
                        <strong>
                            ${a.azimuth == null
                                ? '—'
                                : fmt(a.azimuth, 1) + '°'}
                        </strong>
                    </div>

                    <div>
                        <small>Gerçek hüzme</small>
                        <strong>
                            ${a.beamwidth == null
                                ? '—'
                                : fmt(a.beamwidth) + '°'}
                        </strong>
                    </div>

                    <div>
                        <small>Kazanç</small>
                        <strong>
                            ${a.gain == null
                                ? '—'
                                : fmt(a.gain, 1) + ' dBi'}
                        </strong>
                    </div>

                </div>

                <!-- 2. SATIR: TX VE RX -->
                <div class="psa-card-stats psa-power-stats">

                    <div>
                        <small>TX Gücü</small>
                        <strong>
                            ${a.txPower == null
                                ? '—'
                                : fmt(a.txPower, 1) + ' dBm'}
                        </strong>
                    </div>

                    <div>
                        <small>Ortalama RX Gücü</small>
                        <strong>
                            ${a.rxPower == null
                                ? '—'
                                : fmt(a.rxPower, 1) + ' dBm'}
                        </strong>
                    </div>

                </div>

                <!-- RF KAPSAMA SONUÇLARI -->
                <div class="psa-card-coverage">

                    <div>
                        <small>RF eşiğini sağlayan</small>
                        <strong>
                            ${a.count === null
                                ? 'Veri yok'
                                : fmt(a.count)}
                            ${total !== null
                                ? ' / ' + fmt(total)
                                : ''}
                        </strong>
                    </div>

                    <div>
                        <small>Kapsama oranı</small>
                        <strong>
                            ${percentValid
                                ? '%' + fmt(percent, 2)
                                : '—'}
                        </strong>
                    </div>

                </div>

                <!-- KAPSAMA İLERLEME ÇUBUĞU -->
                <div class="psa-progress">
                    <span style="width:${percentValid ? percent : 0}%"></span>
                </div>

            ` : `

                <div class="psa-card-empty">
                    <strong>Uygun anten sonucu yok</strong>
                    <p>
                        ${s.target}° için doğrulanmış anten paterni
                        veya API sonucu bulunamadı.
                    </p>
                </div>

            `}

        </button>
    `;
}


    function renderScenarios() {
        const track = $('psaScenarioTrack'); if (!track) return;
        const data = state.scenarios.length ? state.scenarios : SCENARIOS.map(s => ({ ...s, antenna: null, available: false }));
        track.innerHTML = data.map(cardHtml).join('');
        track.querySelectorAll('[data-scenario]').forEach(node => node.addEventListener('click', () => selectScenario(node.dataset.scenario)));
        renderComparison(); renderSummary();
    }

    function selectScenario(key) {
        state.activeScenario = key;
        renderScenarios(); updateMap(false);
        const node = document.querySelector(`#psaScenarioTrack [data-scenario="${key}"]`);
        node?.scrollIntoView({ behavior: 'smooth', block: 'nearest', inline: 'nearest' });
    }


    function renderComparison() {
        const root = $('psaCompare');
        if (!root) return;

        const data = state.scenarios.length
            ? state.scenarios
            : SCENARIOS.map(s => ({ ...s, antenna: null }));

        const rows = [
            ['Model', s =>
                s.antenna?.model ?? '—'
            ],

            ['Azimut', s =>
                s.antenna?.azimuth == null
                    ? '—'
                    : fmt(s.antenna.azimuth, 1) + '°'
            ],

            ['Gerçek hüzme', s =>
                s.antenna?.beamwidth == null
                    ? '—'
                    : fmt(s.antenna.beamwidth) + '°'
            ],

            ['Kazanç', s =>
                s.antenna?.gain == null
                    ? '—'
                    : fmt(s.antenna.gain, 1) + ' dBi'
            ],

            ['TX Gücü', s =>
                s.antenna == null
                    ? '—'
                    : fmt(s.antenna.txPower ?? 25, 1) + ' dBm'
            ],

            ['Ortalama RX Gücü', s =>
                s.antenna?.rxPower == null
                    ? '—'
                    : fmt(s.antenna.rxPower, 1) + ' dBm'
            ],

            ['RF bina', s =>
                s.antenna?.count == null
                    ? '—'
                    : fmt(s.antenna.count)
            ],

            ['RF kapsama', s =>
                s.antenna?.percent == null
                    ? '—'
                    : '%' + fmt(s.antenna.percent, 2)
            ]
        ];

        root.innerHTML = `
        <div class="psa-comparison-table">
            <table>
                <thead>
                    <tr>
                        <th>Özellik</th>
                        ${data.map(s => `
                            <th>${escapeHtml(s.target + '°')}</th>
                        `).join('')}
                    </tr>
                </thead>

                <tbody>
                    ${rows.map(([label, fn]) => `
                        <tr>
                            <td>${escapeHtml(label)}</td>
                            ${data.map(s => `
                                <td>${escapeHtml(fn(s))}</td>
                            `).join('')}
                        </tr>
                    `).join('')}
                </tbody>
            </table>
        </div>
    `;
    }


    function renderSummary() {
        const root = $('psaSummary'); if (!root) return;
        const valid = state.scenarios.filter(s => s.antenna);
        const ranked = valid.filter(s => s.antenna.count !== null).sort((a, b) => b.antenna.count - a.antenna.count);
        const best = ranked[0];
        root.innerHTML = `<div class="psa-summary-card"><h3>${best ? 'En fazla RF erişimi sağlayan senaryo' : 'Henüz doğrulanmış sonuç yok'}</h3>
      <p>${best ? escapeHtml(best.title + ' — ' + [best.antenna.manufacturer, best.antenna.model].filter(Boolean).join(' ')) : 'Analizi Başlat ile backend sonuçlarını getirin.'}</p>
      <p>${best ? `${fmt(best.antenna.count)} bina RF eşiğini sağlıyor.` : 'Kapsama sıralaması için bina bazlı RF sayısı gereklidir.'}</p>
      <small>Bu sıralama LOS, Fresnel, parazit, kapasite veya kurulum maliyetini içermez.</small></div>`;
    }

    function destinationPoint(lat, lon, meters, bearing) {
        const d = meters / 6371008.8, b = rad(bearing), lat1 = rad(lat), lon1 = rad(lon);
        const lat2 = Math.asin(Math.sin(lat1) * Math.cos(d) + Math.cos(lat1) * Math.sin(d) * Math.cos(b));
        const lon2 = lon1 + Math.atan2(Math.sin(b) * Math.sin(d) * Math.cos(lat1), Math.cos(d) - Math.sin(lat1) * Math.sin(lat2));
        return [deg(lat2), deg(lon2)];
    }
    function calculateBearing(lat1, lon1, lat2, lon2) {
        const p1 = rad(lat1), p2 = rad(lat2), dLon = rad(lon2 - lon1);
        return normalizeAngle(deg(Math.atan2(Math.sin(dLon) * Math.cos(p2), Math.cos(p1) * Math.sin(p2) - Math.sin(p1) * Math.cos(p2) * Math.cos(dLon))));
    }
    function buildSector(lat, lon, radius, azimuth, beamwidth) {
        const points = beamwidth >= 360 ? [] : [[lat, lon]];
        const start = beamwidth >= 360 ? 0 : azimuth - beamwidth / 2;
        const end = beamwidth >= 360 ? 360 : azimuth + beamwidth / 2;
        const steps = Math.max(48, Math.ceil(beamwidth / 2));
        for (let i = 0; i <= steps; i++) points.push(destinationPoint(lat, lon, radius, start + (end - start) * i / steps));
        return points;
    }
    function removeLayer(key) { if (state[key] && state.map) state.map.removeLayer(state[key]); state[key] = null; }
    function currentScenario() { return state.scenarios.find(s => s.key === state.activeScenario) ?? null; }

    function updateMap(fitBounds = false) {
        const c = state.selectedCandidate; if (!c || !state.map) return;
        const center = [c.latitude, c.longitude];
        removeLayer('popMarker'); removeLayer('radiusCircle'); removeLayer('sectorPolygon');
        state.popMarker = L.circleMarker(center, { radius: 9, color: '#fff', weight: 3, fillColor: '#2563eb', fillOpacity: 1 }).addTo(state.map);
        const popup = document.createElement('div'); const title = document.createElement('strong'); title.textContent = c.name; popup.appendChild(title); state.popMarker.bindPopup(popup);
        state.radiusCircle = L.circle(center, { radius: state.radius, color: '#e2e8f0', weight: 2, dashArray: '7 7', fillOpacity: .015, interactive: false });
        const s = currentScenario();
        if (s?.antenna && s.antenna.beamwidth !== null && (s.antenna.azimuth !== null || s.antenna.beamwidth >= 350)) {
            const az = s.antenna.azimuth ?? 0;
            state.sectorPolygon = L.polygon(buildSector(c.latitude, c.longitude, state.radius, az, s.antenna.beamwidth), {
                color: s.color, fillColor: s.color, fillOpacity: .24, weight: 2, interactive: false
            });
            $('psaMapMode').textContent = `${s.target}° senaryosu · geometrik sektör çizimi`;
        } else $('psaMapMode').textContent = 'Uygun anten seçilmedi';
        $('psaRadiusInfo').textContent = `${state.radius / 1000} km`;
        updateLayerVisibility();
        if (fitBounds) state.map.fitBounds(state.radiusCircle.getBounds(), { padding: [35, 35], maxZoom: 16 });
        if (state.selectedTarget) calculateTargetResults();
    }
    function updateLayerVisibility() {
        [['psaShowRadius', 'radiusCircle'], ['psaShowSector', 'sectorPolygon']].forEach(([id, key]) => {
            const layer = state[key]; if (!layer) return;
            if ($(id)?.checked) { if (!state.map.hasLayer(layer)) layer.addTo(state.map); }
            else if (state.map.hasLayer(layer)) state.map.removeLayer(layer);
        });
    }
    function selectTarget(latlng) {
        const c = state.selectedCandidate; if (!c) return;
        state.selectedTarget = latlng; removeLayer('targetMarker'); removeLayer('targetLine');
        state.targetMarker = L.circleMarker(latlng, { radius: 7, color: '#fff', weight: 2, fillColor: '#f97316', fillOpacity: 1 }).addTo(state.map);
        state.targetLine = L.polyline([[c.latitude, c.longitude], latlng], { color: '#f97316', weight: 3, dashArray: '7 7', interactive: false }).addTo(state.map);
        calculateTargetResults();
    }
    function calculateTargetResults() {
        const c = state.selectedCandidate, t = state.selectedTarget; if (!c || !t) return;
        const distance = L.latLng(c.latitude, c.longitude).distanceTo(t);
        const bearing = calculateBearing(c.latitude, c.longitude, t.lat, t.lng);
        const a = currentScenario()?.antenna;
        const inside = a && a.beamwidth !== null && (a.azimuth !== null || a.beamwidth >= 350) && distance <= state.radius &&
            (a.beamwidth >= 360 || Math.abs(((bearing - (a.azimuth ?? 0) + 540) % 360) - 180) <= a.beamwidth / 2);
        $('psaDistance').textContent = fmt(distance, 1) + ' m';
        $('psaBearing').textContent = fmt(bearing, 1) + '°';
        $('psaInsideSector').textContent = !a ? '—' : inside ? 'Evet' : 'Hayır';
        const frequency = CONFIG.profile.frequencyMHz;
        $('psaFspl').textContent = distance > 0 && frequency > 0 ? fmt(32.44 + 20 * Math.log10(distance / 1000) + 20 * Math.log10(frequency), 2) + ' dB' : '—';
    }

    function bindEvents() {
        $('psaCandidateSelect').addEventListener('change', e => selectCandidate(e.target.value));
        $('psaUpdateButton').addEventListener('click', runAnalysis);
        document.querySelectorAll('#popSiteWorkspace [data-radius]').forEach(button => button.addEventListener('click', () => {
            document.querySelectorAll('#popSiteWorkspace [data-radius]').forEach(b => b.classList.remove('active'));
            button.classList.add('active'); state.radius = Number(button.dataset.radius);
            cancelAnalysis(); state.scenarios = []; state.geometryResults = null;
            renderScenarios(); updateMap(true); status('Yarıçap değişti. Yeniden analiz başlatın.');
        }));
        ['psaShowRadius', 'psaShowSector'].forEach(id => $(id).addEventListener('change', updateLayerVisibility));
        document.querySelectorAll('#popSiteWorkspace [data-tab]').forEach(button => button.addEventListener('click', () => {
            document.querySelectorAll('#popSiteWorkspace [data-tab]').forEach(b => b.classList.remove('active'));
            button.classList.add('active'); state.mapMode = button.dataset.tab;
            if (state.mapMode === 'coverage') updateMap(false);
            else $('psaMapMode').textContent = `${button.textContent.trim()} için LOS/Fresnel/RSSI API henüz bağlanmadı`;
        }));
        document.querySelectorAll('#popSiteWorkspace [data-result-tab]').forEach(button => button.addEventListener('click', () => {
            document.querySelectorAll('#popSiteWorkspace [data-result-tab]').forEach(b => b.classList.remove('active'));
            button.classList.add('active'); const tab = button.dataset.resultTab;
            $('psaScenarioTrack').hidden = tab !== 'results'; $('psaCompare').hidden = tab !== 'compare'; $('psaSummary').hidden = tab !== 'summary';
        }));
        $('psaPrev').addEventListener('click', () => $('psaScenarioTrack').scrollBy({ left: -350, behavior: 'smooth' }));
        $('psaNext').addEventListener('click', () => $('psaScenarioTrack').scrollBy({ left: 350, behavior: 'smooth' }));
    }

    async function initialize() {
        if (state.initialized) return;
        if (typeof L === 'undefined') { console.error('Leaflet yüklenmedi'); return; }
        if (!createInterface()) return;
        initializeMap(); bindEvents(); state.initialized = true; await loadCandidates();
    }
    async function show() {
        if (!state.initPromise) state.initPromise = initialize().finally(() => { state.initPromise = null; });
        await state.initPromise;
        if (state.map) requestAnimationFrame(() => state.map.invalidateSize());
    }
    window.WispPopSite = { show, runAnalysis };
})();
