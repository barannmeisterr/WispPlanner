
/*
 * WispPlanner - POP Keşfi
 * wwwroot/js/pop.js
 *
 * Gereksinimler:
 * - Leaflet 1.9.4
 * - #popWorkspace elementi
 * - pop.css
 *
 * Adres API:
 * GET /api/iller
 * GET /api/iller/{ilId}/ilceler
 * GET /api/ilceler/{ilceId}/mahalleler
 *
 * POP API:
 * GET /api/PopDiscovery/find-pop-candidates?mahalleId=...
 */

(function () {
    "use strict";

    const root = document.getElementById("popWorkspace");

    if (!root) {
        console.error("POP çalışma alanı bulunamadı.");
        return;
    }

    // ==========================================
    // 1. DEĞİŞKENLER
    // ==========================================

    let map = null;
    let baseLayer = null;
    let markerLayer = null;
    let boundaryLayer = null;
    let heatLayer = null;
    let buildingLayer = null;

    let candidates = [];
    let activeCandidate = 0;

    let addressInitialized = false;
    let addressVersion = 0;
    let analysisVersion = 0;
    let analysisBusy = false;
    let mahalleStatisticsRequest = null;
    const addressRecords = new Map();

    const streetUrl =
        "https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png";

    const satelliteUrl =
        "https://server.arcgisonline.com/ArcGIS/rest/services/" +
        "World_Imagery/MapServer/tile/{z}/{y}/{x}";



    const parameterSpecs = [
        ['limit', 'Aday limiti', 1, 300, 1, 100, ''],
        ['minimumSpacing', 'Minimum aday mesafesi', 0, 500, 10, 100, ' m'],
        ['minimumHeight', 'Minimum bina yüksekliği', 0, 50, 1, 10, ' m'],
        ['step', 'LOS örnekleme aralığı', 1, 15, 0.5, 7.5, ' m'],
        ['maxDegreeOfParallelism', 'Paralel işçi sınırı', 1, 4, 1, 4, '']
    ];

    let summaryTab = 'LOS';
    const section = (number, title) => `
        <h3>
            <span style="color:#5b9cff">${number}</span>
            ${title}
        </h3>
    `;

    // ==========================================
    // 2. HTML ARAYÜZÜ
    // ==========================================

    root.innerHTML = `
        <div class="pop-shell">

            <div class="pop-tabs">
               

                <button class="pop-tab active"
                        data-tab="best">
                    ◉ POP Keşfi
                </button>

                <button class="pop-tab"
                        data-tab="list">
                    ▤ Aday Listesi
                </button>

               
            </div>

            


<section
    id="popCandidateListView"
    class="pop-list-view"
    hidden>

    <div class="pop-list-heading">
        <div>
            <h2>POP Aday Portföyü</h2>
            <p>
                Kaydedilen POP noktalarını yönetin,
                değerlendirin ve saha keşfine hazırlayın.
            </p>
        </div>

        <button
            id="popRefreshList"
            class="pop-list-refresh"
            type="button">
            ↻ Listeyi Yenile
        </button>
    </div>

    <div class="pop-list-stats">
        <div class="pop-stat">
            <span>Toplam POP Adayı</span>
            <strong id="popListTotal">0</strong>
        </div>

        <div class="pop-stat">
            <span>Ön Onaylı</span>
            <strong id="popListApproved">0</strong>
        </div>

        <div class="pop-stat">
            <span>İncelenecek</span>
            <strong id="popListPending">0</strong>
        </div>
    </div>

    <div class="pop-list-toolbar">
        <input
            type="search"
            id="popListSearch"
            placeholder="Aday adı veya konum ara..."
            autocomplete="off">

        <select id="popListFilter">
            <option value="all">Tüm Adaylar</option>
            <option value="approved">Ön Onaylı</option>
            <option value="pending">İncelenecek</option>
        </select>

        <select id="popListSort">
            <option value="newest">En Yeni</option>
            <option value="oldest">En Eski</option>
            <option value="visible">En Çok Görünür Bina</option>
        </select>
    </div>

    <div
        id="popListCards"
        class="pop-list-cards"
        aria-live="polite">
        Adaylar yükleniyor...
    </div>
</section>

<div class="pop-grid" id="popGrid">
                <!-- SOL PANEL -->
                <aside class="pop-card pop-left">

                    <div class="pop-head">
                        <h2>◉ En İyi POP Noktası Analizi</h2>
                        <p>
                            Bölgedeki bina ve arazi verilerini
                            kullanarak ön değerlendirme
                            adaylarını belirleyin.
                        </p>
                    </div>

                    <div class="pop-section">

                        ${section("①", "Analiz Alanı")}

                       

                        <label>İl</label>
                        <select id="popProvince">
                            <option value="">
                                İller yükleniyor...
                            </option>
                        </select>

                        <label>İlçe</label>
                        <select id="popDistrict" disabled>
                            <option value="">
                                Önce il seçiniz
                            </option>
                        </select>

                        <label>Mahalle</label>
                        <select id="popQuarter" disabled>
                            <option value="">
                                Önce ilçe seçiniz
                            </option>
                        </select>

                    </div>

               

                 
<div class="pop-section pop-parameters">
    ${section('②', 'Analiz Parametreleri')}
    ${parameterSpecs.map(([key, label, min, max, step, value, unit]) => `<label for="popParam-${key}">${label}<output id="popValue-${key}">${value}${unit}</output></label><input id="popParam-${key}" type="range" min="${min}" max="${max}" step="${step}" value="${value}">`).join('')}
    <button type="button" id="popResetParams">Varsayılanlara dön</button>
    <small>Target-Level Parallel LOS · 3 km yarıçap</small>
</div>
<div class="pop-section">
    <button
        class="pop-run"
        id="popRun" disabled
        type="button">

        ▶ En İyi POP Noktasını Bul

    </button>

</div>



                </aside>

                <!-- HARİTA -->
                <div class="pop-card pop-map-wrap">

                    <div id="popMap" class="pop-map"></div>

                    <div class="pop-map-tools">

                        <button data-base="street">
                            Harita
                        </button>

                        <button class="active"
                                data-base="satellite">
                            Uydu
                        </button>

                        <button id="pop3d"
                                title="3D henüz desteklenmiyor">
                            3D
                        </button>

                        <button id="popFullscreen">
                            ⛶
                        </button>

                    </div>

                    <div class="pop-layer-box">

                        <strong>Katmanlar</strong>

                        <label><input type="checkbox" data-layer="heat" checked> LOS aday işaretleri</label>
                        <label>
                            <input type="checkbox"
                                   data-layer="markers"
                                   checked>
                            POP Adayları
                        </label>

                        <label>
                            <input type="checkbox"
                                   data-layer="boundary"
                                   checked>
                            Analiz Sınırı
                        </label>

                    </div>

                    <div class="pop-legend">

                        <b>LOS görünürlük oranı</b>
                        <div><span class="pop-swatch" style="background:#36c870"></span> ≥ 30%</div>
                        <div><span class="pop-swatch" style="background:#eab308"></span> 15–30%</div>
                        <div><span class="pop-swatch" style="background:#4388f5"></span> &lt; 15%</div>
                        <small>Aday işaretleri; kapsama alanı değil.</small>
                    </div>

                </div>

                <!-- SAĞ PANEL -->
                <aside class="pop-right">

                    <div class="pop-card">

                        <h3>◉ Analiz Sonucu</h3>

                        <div class="pop-winner">

                            <div class="pop-crown">
                                <span id="popSelectedTitle">♛ En İyi POP Noktası</span>
                            </div>

                            <div class="pop-winner-main">

                                <div class="pop-winner-photo"
                                     aria-label="POP adayı">
                                </div>

                                <div class="pop-winner-info">

                                    <strong id="popWinnerId">
                                        Henüz analiz yapılmadı
                                    </strong>

                                    <span class="pop-score"
                                          id="popWinnerScore">
                                    </span>

                                    <div id="popWinnerCoords"></div>
                                    <div id="popWinnerName"></div>
                                    <div id="popWinnerBuilding"></div>

                                </div>

                            </div>

                          
<button
    id="popAddCandidate"
    type="button"
    class="pop-run"
    style="margin-top:12px"
    disabled>
    ＋ Aday Ekle
</button>

<div
    id="popAddCandidateMessage"
    role="status"
    aria-live="polite"
    style="margin-top:8px;font-size:12px">
</div>


                        </div>

                    </div>

                    <div class="pop-card">

                        <h3>♛ Aday Sıralaması <span id="popRankCount"></span></h3>

                        <input id="popRankSearch" type="search" placeholder="Aday ara…" aria-label="Aday ara">
                        <div class="pop-ranking"
                             id="popRanking">
                            Analiz bekleniyor.
                        </div>

                    </div>

                    <div class="pop-card">

                        <h3>◉ Analiz Özeti</h3>

                        <div class="pop-analysis-tabs" id="popAnalysisTabs">${["LOS", "GDAL", "GEM-15", "Sistem"].map(t => `<button type="button" data-summary-tab="${t}">${t}</button>`).join("")}</div>
                        <div class="pop-summary"
                             id="popSummary">
                            Mahalle seçip analizi başlatın.
                        </div>

                    </div>
                    <details class="pop-card">

    <summary>Genel analiz raporu</summary>

    <div id="popGeneralReport"></div>

    <h3>Mahalle Coğrafi İstatistikleri</h3>

    <div
        id="popMahalleStatistics"
        class="pop-summary"
        aria-live="polite">

        Mahalle seçiniz.

    </div>

</details>
                </aside>

            </div>
        </div>
    `;

    // ==========================================
    // 3. DOM ELEMENTLERİ
    // ==========================================

    const provinceSelect =
        root.querySelector("#popProvince");

    const districtSelect =
        root.querySelector("#popDistrict");

    const quarterSelect =
        root.querySelector("#popQuarter");

    const runButton =
        root.querySelector("#popRun");

    const rankingElement =
        root.querySelector("#popRanking");

    const summaryElement =
        root.querySelector("#popSummary");

    function setText(id, value) {
        const element = root.querySelector("#" + id);

        if (element) {
            element.textContent = String(value ?? "");
        }
    }

    function formatNumber(value, digits = 1) {
        const number = optionalNumber(value);

        return number !== null
            ? number.toLocaleString("tr-TR", {
                maximumFractionDigits: digits
            })
            : "-";
    }

    function escapeHtml(value) {
        return String(value ?? "").replace(
            /[&<>"']/g,
            character => ({
                "&": "&amp;",
                "<": "&lt;",
                ">": "&gt;",
                '"': "&quot;",
                "'": "&#39;"
            })[character]
        );
    }

    // ==========================================
    // 4. ADRES API
    // ==========================================

    async function getData(url) {
        const response = await fetch(url, {
            headers: {
                "Accept": "application/json"
            }
        });

        if (!response.ok) {
            throw new Error(
                `API hatası: ${response.status}`
            );
        }

        return await response.json();
    }

    function resetSelect(select, placeholder) {
        select.replaceChildren(
            new Option(placeholder, "")
        );

        select.disabled = true;
        addressRecords.delete(select.id);
    }

    function populateSelect(select, data) {
        if (!Array.isArray(data)) {
            throw new Error(
                "Adres API yanıtı dizi olmalıdır."
            );
        }

        const recordMap = new Map();

        for (const item of data) {
            if (!item.id) continue;

            select.add(
                new Option(
                    item.name || item.id,
                    item.id
                )
            );

            recordMap.set(
                String(item.id),
                item
            );
        }

        addressRecords.set(
            select.id,
            recordMap
        );

        select.disabled = recordMap.size === 0;
    }

    function getSelectedRecord(select) {
        return addressRecords
            .get(select.id)
            ?.get(select.value);
    }

    async function loadProvinces() {
        const version = ++addressVersion;

        resetSelect(
            provinceSelect,
            "İller yükleniyor..."
        );

        resetSelect(
            districtSelect,
            "Önce il seçiniz"
        );

        resetSelect(
            quarterSelect,
            "Önce ilçe seçiniz"
        );

        try {
            const provinces = await getData(
                "/api/iller"
            );

            if (version !== addressVersion) {
                return;
            }

            resetSelect(
                provinceSelect,
                "İl seçiniz"
            );

            populateSelect(
                provinceSelect,
                provinces
            );

            const antalya = provinces.find(
                item =>
                    item.name
                        ?.trim()
                        .toLocaleLowerCase("tr-TR")
                    === "antalya"
            );

            if (antalya) {
                provinceSelect.value =
                    String(antalya.id);

                await loadDistricts(antalya.id);
            }

        } catch (error) {
            if (version !== addressVersion) {
                return;
            }

            console.error(
                "İller yüklenemedi:",
                error
            );

            resetSelect(
                provinceSelect,
                "İller yüklenemedi"
            );

            alert(
                "İller yüklenemedi: " +
                error.message
            );
        }
    }

    async function loadDistricts(ilId) {
        const version = ++addressVersion;

        resetSelect(
            districtSelect,
            "İlçeler yükleniyor..."
        );

        resetSelect(
            quarterSelect,
            "Önce ilçe seçiniz"
        );

        if (!ilId) {
            resetSelect(
                districtSelect,
                "Önce il seçiniz"
            );
            return;
        }

        try {
            const districts = await getData(
                `/api/iller/${encodeURIComponent(ilId)}/ilceler`
            );

            if (version !== addressVersion) {
                return;
            }

            resetSelect(
                districtSelect,
                "İlçe seçiniz"
            );

            populateSelect(
                districtSelect,
                districts
            );

        } catch (error) {
            if (version !== addressVersion) {
                return;
            }

            console.error(
                "İlçeler yüklenemedi:",
                error
            );

            resetSelect(
                districtSelect,
                "İlçeler yüklenemedi"
            );

            alert(
                "İlçeler yüklenemedi: " +
                error.message
            );
        }
    }

    async function loadQuarters(ilceId) {
        const version = ++addressVersion;

        resetSelect(
            quarterSelect,
            "Mahalleler yükleniyor..."
        );

        if (!ilceId) {
            resetSelect(
                quarterSelect,
                "Önce ilçe seçiniz"
            );
            return;
        }

        try {
            const quarters = await getData(
                `/api/ilceler/${encodeURIComponent(ilceId)}/mahalleler`
            );

            if (version !== addressVersion) {
                return;
            }

            resetSelect(
                quarterSelect,
                "Mahalle seçiniz"
            );

            populateSelect(
                quarterSelect,
                quarters
            );



            quarterSelect.disabled = false;
            quarterSelect.value = "";

        } catch (error) {
            if (version !== addressVersion) {
                return;
            }

            console.error(
                "Mahalleler yüklenemedi:",
                error
            );

            resetSelect(
                quarterSelect,
                "Mahalleler yüklenemedi"
            );

            alert(
                "Mahalleler yüklenemedi: " +
                error.message
            );
        }
    }

    // ==========================================
    // 5. LEAFLET HARİTA
    // ==========================================

    function initMap() {
        if (map) return;

        if (typeof L === "undefined") {
            console.error(
                "Leaflet kütüphanesi yüklenmemiş."
            );
            return;
        }

        map = L.map("popMap", {
            zoomControl: true
        }).setView(
            [37.008, 30.615],
            11
        );

        boundaryLayer =
            L.layerGroup().addTo(map);

        heatLayer =
            L.layerGroup().addTo(map);

        buildingLayer =
            L.layerGroup().addTo(map);

        markerLayer =
            L.layerGroup().addTo(map);

        setBase("satellite");

        map.invalidateSize();
    }

    function setBase(mode) {
        if (!map) return;

        if (baseLayer) {
            map.removeLayer(baseLayer);
        }

        const isSatellite =
            mode === "satellite";

        baseLayer = L.tileLayer(
            isSatellite
                ? satelliteUrl
                : streetUrl,
            {
                maxZoom: 19,
                attribution: isSatellite
                    ? "Tiles © Esri"
                    : "© OpenStreetMap contributors"
            }
        ).addTo(map);

        root.querySelectorAll("[data-base]")
            .forEach(button => {
                button.classList.toggle(
                    "active",
                    button.dataset.base === mode
                );
            });
    }

    // ==========================================
    // 6. GERÇEK COĞRAFİ SINIRLAR
    // ==========================================

    function parseGeometry(value) {
        if (!value) return null;

        try {
            const geometry =
                typeof value === "string"
                    ? JSON.parse(value)
                    : value;

            if (
                geometry?.type === "Feature" ||
                geometry?.type === "FeatureCollection"
            ) {
                return geometry;
            }

            if (
                geometry?.type &&
                geometry?.coordinates
            ) {
                return geometry;
            }

            return null;

        } catch (error) {
            console.error(
                "GeoJSON okunamadı:",
                error
            );

            return null;
        }
    }

    function showBoundary(geometryValue) {
        if (!map || !boundaryLayer) {
            return;
        }

        boundaryLayer.clearLayers();

        const geometry =
            parseGeometry(geometryValue);

        if (!geometry) {
            return;
        }

        try {
            const boundary = L.geoJSON(
                geometry,
                {
                    style: {
                        color: "#5b9cff",
                        weight: 2,
                        fillColor: "#1688bc",
                        fillOpacity: 0.08
                    },

                    pointToLayer: (
                        feature,
                        latlng
                    ) => L.circleMarker(
                        latlng,
                        {
                            radius: 6,
                            color: "#5b9cff"
                        }
                    )
                }
            );

            boundary.addTo(boundaryLayer);

            const bounds = boundary.getBounds();

            if (bounds.isValid()) {
                map.fitBounds(bounds, {
                    padding: [25, 25],
                    maxZoom: 15
                });
            }

        } catch (error) {
            console.error(
                "Sınır çizilemedi:",
                error
            );
        }
    }

    function showSelectedBoundary() {
        const quarter =
            getSelectedRecord(quarterSelect);

        const district =
            getSelectedRecord(districtSelect);

        const province =
            getSelectedRecord(provinceSelect);

        showBoundary(
            quarter?.geometry ??
            district?.geometry ??
            province?.geometry
        );
    }

    // ==========================================
    // 7. ADAY GÖSTERİMİ
    // ==========================================

    function visibilityColor(ratio) {
        return ratio >= 30 ? '#36c870' : ratio >= 15 ? '#eab308' : '#4388f5';
    }
    function syncRunButton() { runButton.disabled = analysisBusy || !quarterSelect.value; }
    function readParameters() { return Object.fromEntries(parameterSpecs.map(([key]) => [key, Number(root.querySelector('#popParam-' + key).value)])); }
    function syncParameters() { for (const [key, , , , , value, unit] of parameterSpecs) { const input = root.querySelector('#popParam-' + key); setText('popValue-' + key, input.value + unit); input.disabled = analysisBusy; } root.querySelector('#popResetParams').disabled = analysisBusy; }
    function coordinatesText(g, geographic = true) { const c = g?.coordinates; return Array.isArray(c) && c.length >= 2 && c.slice(0, 2).every(Number.isFinite) ? (geographic ? `${c[1]}, ${c[0]}` : `${c[0]}, ${c[1]}`) : '—'; }
    const analysisFields = {
        'GEM-15': [
            ['DSM', 'gem15Dsm', 'gem15_dsm', ' m'], ['DTM', 'gem15Dtm', 'gem15_dtm', ' m'], ['DSM P05', 'gem15DsmP05', 'gem15_dsm_p05', ' m'], ['DSM P50', 'gem15DsmP50', 'gem15_dsm_p50', ' m'], ['DSM P95', 'gem15DsmP95', 'gem15_dsm_p95', ' m'], ['DSM standart sapması', 'gem15DsmStd', 'gem15_dsm_std', ' m'], ['nDSM', 'gem15Ndsm', 'gem15_ndsm', ' m'], ['nDSM P05', 'gem15NdsmP05', 'gem15_ndsm_p05', ' m'], ['nDSM P50', 'gem15NdsmP50', 'gem15_ndsm_p50', ' m'], ['Bina yüksekliği (nDSM P95)', 'gem15NdsmP95', 'gem15_ndsm_p95', ' m'], ['Percentile spread', 'gem15PercentileSpread', 'gem15_percentile_spread', ' m'], ['Upper deviation', 'gem15UpperDeviation', 'gem15_upper_deviation', ' m'], ['Lower deviation', 'gem15LowerDeviation', 'gem15_lower_deviation', ' m']
        ],
        'Örnekleme': [['X ofset', 'gem15OffsetX', 'gem15_offset_x'], ['Y ofset', 'gem15OffsetY', 'gem15_offset_y'], ['Örnekleme koordinatı', 'gem15SampleGeometry', 'gem15_sample_geometry', 'geo'], ['Merkez nDSM P95', 'gem15CenterNdsmP95', 'gem15_center_ndsm_p95', ' m'], ['Yükseklik kazancı', 'gem15HeightGain', 'gem15_height_gain', ' m'], ['UTM koordinatı (EPSG:32636)', 'geometryUtm', 'geometry_utm', 'utm']],
        GDAL: [['Yükseklik ön seçim sırası', 'popRank', 'popRank'], ['Toplam hedef bina', 'gdalTotalBuildings', 'totalBuildings'], ['Görünür bina', 'gdalVisibleBuildings', 'visibleBuildings'], ['Görünmeyen bina', 'gdalInvisibleBuildings', 'invisibleBuildings'], ['Belirsiz bina', 'gdalUnknownBuildings', 'unknownBuildings'], ['Görünürlük oranı', 'gdalVisibilityRatio', 'visibilityRatio', '%'], ['Görünür alan', 'gdalVisibleAreaKm2', 'visibleAreaKm2', ' km²']],
        LOS: [['Analiz edilen bina', 'losAnalyzedBuildings', 'losAnalyzedBuildings'], ['Görünür bina', 'losVisibleBuildings', 'losVisibleBuildings'], ['Engelli bina', 'losBlockedBuildings', 'losBlockedBuildings'], ['Belirsiz bina', 'losUnknownBuildings', 'losUnknownBuildings'], ['Görünürlük oranı', 'losVisibilityRatio', 'losVisibilityRatio', '%'], ['LOS hesaplama süresi', 'losAnalysisTimeMs', 'losAnalysisTimeMs', ' ms'], ['Hedef bina sayısı', 'targetBuildings', 'losAnalyzedBuildings']],
        Sistem: [['Optimizasyon sırası', 'optimizationRank', 'optimizationRank'], ['Kontrol edilen raster örneği', 'losTotalSamplesChecked', 'losTotalSamplesChecked'], ['STRtree sorgu süresi', 'spatialQueryMs', 'spatialQueryMs', ' ms'], ['RasterGridView oluşturma', 'rasterViewCreationMs', 'rasterViewCreationMs', ' ms'], ['Toplam aday analiz süresi', 'totalAnalysisTimeMs', 'totalAnalysisTimeMs', ' ms'], ['LOS sayım tutarlılığı', 'losCountValidation', 'losCountValidation', 'bool']],
        Parametreler: [['Analiz yarıçapı', 'analysisRadius', null, ' m'], ['Örnekleme aralığı', 'samplingStep', null, ' m'], ['Paralel işçi sınırı', 'maxDegreeOfParallelism'], ['Çalıştırma modu', 'executionMode', null, 'text'], ['Aday limiti', 'candidateLimit'], ['Minimum aday mesafesi', 'minimumSpacing', null, ' m'], ['Minimum bina yüksekliği', 'minimumHeight', null, ' m'], ['Analiz çalıştırma ID', 'analysisRunId', null, 'text'], ['Analiz tarihi', 'analyzedAt', null, 'date']]
    };
    function buildAnalysis(item, metadata) {
        const result = {};
        for (const [group, fields] of Object.entries(analysisFields)) for (const [, key, source] of fields) result[key] = (group === 'Parametreler' ? metadata[key] : item[source]) ?? null;
        return result;
    }
    function analysisValue(value, unit) {
        if (value == null) return '—';
        if (unit === 'geo' || unit === 'utm') return coordinatesText(value, unit === 'geo');
        if (unit === 'bool') return value === true ? 'Başarılı' : value === false ? 'Başarısız' : '—';
        if (unit === 'text') return String(value);
        if (unit === 'date') { const d = new Date(value); return Number.isNaN(d.getTime()) ? '—' : d.toLocaleString('tr-TR'); }
        const n = optionalNumber(value); if (n === null) return '—';
        return (unit === '%' ? '%' : '') + formatNumber(n, unit === ' ms' ? 4 : unit === '%' ? 2 : unit === ' km²' ? 6 : unit ? 3 : 0) + (unit === '%' ? '' : unit || '');
    }
    function analysisRows(a, group) { return analysisFields[group].map(([label, key, , unit]) => [label, analysisValue(a[key], unit)]); }
    function pixelGrid(a) {
        if (a.gem15OffsetX == null || a.gem15OffsetY == null) return '';
        return `<div class="pop-pixel-grid" aria-label="3 × 3 örnekleme">${Array.from({ length: 9 }, (_, i) => { const x = i % 3 - 1, y = 1 - Math.floor(i / 3), selected = x === a.gem15OffsetX && y === a.gem15OffsetY, center = x === 0 && y === 0; return `<div class="${selected ? 'chosen' : ''} ${center ? 'center' : ''}">(${x}, ${y})<br>${selected ? 'Seçilen' : center ? 'Merkez' : '—'}<br>${selected ? analysisValue(a.gem15NdsmP95, ' m') : center ? analysisValue(a.gem15CenterNdsmP95, ' m') : ''}</div>`; }).join('')}</div><small>↑ Kuzey · 15 m piksel · Diğer piksel değerleri kayıtlı değil.</small>`;
    }
    function visibilityChart(a, kind) {
        const vals = kind === 'LOS' ? [a.losVisibleBuildings, a.losBlockedBuildings, a.losUnknownBuildings] : [a.gdalVisibleBuildings, a.gdalInvisibleBuildings, a.gdalUnknownBuildings];
        if (vals.some(v => v == null || !Number.isFinite(v) || v < 0)) return '';
        const total = vals.reduce((x, y) => x + y, 0); if (!total) return '';
        const colors = ['#36c870', '#e45c65', '#eab308'];
        return `<div class="pop-vis-chart"><div class="pop-vis-donut" style="background:conic-gradient(${colors[0]} 0 ${vals[0] / total * 100}%,${colors[1]} ${vals[0] / total * 100}% ${(vals[0] + vals[1]) / total * 100}%,${colors[2]} ${(vals[0] + vals[1]) / total * 100}% 100%)"><strong>${analysisValue(kind === 'LOS' ? a.losVisibilityRatio : a.gdalVisibilityRatio, '%')}</strong></div><div>${vals.map((v, i) => `<div style="color:${colors[i]}">${['Görünür', 'Engelli / görünmeyen', 'Belirsiz'][i]}: ${formatNumber(v, 0)}</div>`).join('')}</div></div>`;
    }
    function comparisonChart(a) { const g = a.gdalVisibleBuildings, l = a.losVisibleBuildings; if (!Number.isFinite(g) || !Number.isFinite(l)) return ''; const max = Math.max(g, l, 1); return `<div class="pop-compare">${[['GDAL', g, '#4388f5'], ['LOS', l, '#36c870']].map(([label, v, color]) => `<div>${label}: ${formatNumber(v, 0)}</div><div class="pop-bar"><i style="width:${v / max * 100}%;background:${color}"></i></div>`).join('')}<small>Fark: ${formatNumber(l - g, 0)} bina · Yöntem farkı doğruluk kanıtı değildir.</small></div>`; }
    function performanceChart(a) { const vals = [a.losAnalysisTimeMs, a.spatialQueryMs, a.rasterViewCreationMs]; if (vals.some(v => !Number.isFinite(v) || v < 0)) return ''; const total = vals.reduce((x, y) => x + y, 0); if (!total) return ''; return `<div class="pop-bar pop-time-bar">${vals.map((v, i) => `<i style="width:${v / total * 100}%;background:${['#4388f5', '#eab308', '#36c870'][i]}"></i>`).join('')}</div><small>LOS (mavi) · STRtree (sarı) · RasterGridView (yeşil)</small>`; }

    function clearResults(message) {
        candidates = [];
        activeCandidate = 0;
        setText("popRankCount", "");
        setText("popGeneralReport", "Henüz analiz yok.");
        syncRunButton();

        markerLayer?.clearLayers();
        heatLayer?.clearLayers();
        buildingLayer?.clearLayers();

        setText(
            "popWinnerId",
            message || "Henüz analiz yapılmadı"
        );

        setText("popWinnerScore", "");
        setText("popWinnerCoords", "");
        setText("popWinnerName", "");
        setText("popWinnerBuilding", "");

        rankingElement.textContent =
            message || "Analiz bekleniyor.";

        summaryElement.textContent =
            "Henüz analiz sonucu yok.";

        const addButton =
            root.querySelector("#popAddCandidate");

        if (addButton) {
            addButton.disabled = true;
            addButton.textContent = "＋ Aday Ekle";
        }

        setText("popAddCandidateMessage", "");

    }

    function drawCandidateMarkers() {
        if (!markerLayer) return;

        markerLayer.clearLayers();

        candidates.forEach(
            (candidate, index) => {

                const selected =
                    index === activeCandidate;

                const markerIcon = L.divIcon({
                    className: "",
                    html: `
                        <div class="
                            pop-dot-marker
                            ${selected ? "selected" : ""}
                        "></div>
                    `,
                    iconSize: [29, 29],
                    iconAnchor: [14, 14]
                });

                L.marker(
                    [candidate.lat, candidate.lng],
                    {
                        icon: markerIcon
                    }
                )
                    .on("click", () => {
                        selectCandidate(index);
                    })
                    .bindTooltip(
                        `Aday ${index + 1} — ` +
                        `${formatNumber(candidate.losVisibilityRatio, 2)}% LOS`
                    )
                    .addTo(markerLayer);
            }
        );
    }

    function drawCandidateVisibility() {
        if (!heatLayer) return;

        heatLayer.clearLayers();

        // Bunlar RF kapsama veya LOS alanı değildir.
        // Sadece adayların LOS görünürlük oranlarını gösteren
        // küçük görsel işaretlerdir.

        candidates.forEach(candidate => {
            L.circleMarker(
                [candidate.lat, candidate.lng],
                {
                    radius: 15,
                    color: visibilityColor(candidate.losVisibilityRatio),
                    weight: 2,
                    fillColor: visibilityColor(candidate.losVisibilityRatio),
                    fillOpacity: 0.22
                }
            ).addTo(heatLayer);
        });
    }

    function renderRanking() {
        const q = root.querySelector('#popRankSearch').value.toLocaleLowerCase('tr-TR').trim();
        rankingElement.innerHTML = candidates.map((c, i) => ({ c, i })).filter(({ c }) => [c.name, c.ilceAdi, c.mahalleAdi, c.yolAdi].join(' ').toLocaleLowerCase('tr-TR').includes(q)).map(({ c, i }) => `<button type="button" class="pop-rank ${i === activeCandidate ? 'active' : ''}" data-candidate="${i}"><span>${i === 0 ? '♛ ' : ''}#${c.optimizationRank} ${escapeHtml(c.name)}<small>${analysisValue(c.gem15_ndsm_p95, ' m')} · ${analysisValue(c.losVisibilityRatio, '%')}</small></span><b>${formatNumber(c.losVisibleBuildings, 0)}</b></button>`).join('') || 'Aday bulunamadı.';
        setText('popRankCount', `(${candidates.length})`);
    }
    function renderSummary() {
        const c = candidates[activeCandidate]; if (!c) return;
        const a = c.analysis;
        root.querySelectorAll('[data-summary-tab]').forEach(b => { b.classList.toggle('active', b.dataset.summaryTab === summaryTab); b.setAttribute('aria-pressed', String(b.dataset.summaryTab === summaryTab)); });
        const rows = analysisRows(a, summaryTab).concat(summaryTab === 'GEM-15' ? analysisRows(a, 'Örnekleme') : summaryTab === 'Sistem' ? analysisRows(a, 'Parametreler') : []);
        summaryElement.innerHTML = (summaryTab === 'LOS' || summaryTab === 'GDAL' ? visibilityChart(a, summaryTab) : summaryTab === 'GEM-15' ? pixelGrid(a) : performanceChart(a)) + rows.map(([label, value]) => `<div class="pop-metric"><span>${escapeHtml(label)}</span><strong>${escapeHtml(value)}</strong></div>`).join('') + (summaryTab === 'GDAL' ? comparisonChart(a) : '');
    }
    // ==========================================
    // MAHALLE COĞRAFİ İSTATİSTİKLERİ
    // ==========================================

    const mahalleStatisticsFields = [
        ['Ortalama DSM kotu',
            'ortalamaDsmKotu', 2, ' m'],

        ['Ortalama DTM kotu',
            'ortalamaDtmKotu', 2, ' m'],

        ['Ortalama bina yüksekliği',
            'ortalamaBinaYuksekligi', 2, ' m'],

        ['Arazi kot farkı',
            'araziKotFarki', 2, ' m'],

        ['Minimum DSM kotu',
            'minimumDsmKotu', 2, ' m'],

        ['Maksimum DSM kotu',
            'maksimumDsmKotu', 2, ' m'],

        ['Minimum DTM kotu',
            'minimumDtmKotu', 2, ' m'],

        ['Maksimum DTM kotu',
            'maksimumDtmKotu', 2, ' m'],

        ['Mahalle yüzölçümü',
            'mahalleYuzolcumuKm2', 4, ' km²'],

        ['Mahalledeki toplam bina',
            'toplamBinaSayisi', 0, ''],

        ['Maksimum bina yüksekliği',
            'maksimumBinaYuksekligi', 2, ' m'],

        ['Ortanca bina yüksekliği',
            'ortancaBinaYuksekligi', 2, ' m'],

        ['DTM standart sapması',
            'dtmStandartSapmasi', 2, ' m']
    ];


    function resetMahalleStatistics() {

        mahalleStatisticsRequest?.abort();

        mahalleStatisticsRequest = null;

        setText(
            'popMahalleStatistics',
            'Mahalle seçiniz.'
        );
    }


    async function loadMahalleStatistics() {

        resetMahalleStatistics();

        const mahalleId = quarterSelect.value;

        if (!mahalleId) return;

        const request = new AbortController();

        mahalleStatisticsRequest = request;

        const panel = root.querySelector(
            '#popMahalleStatistics'
        );

        panel.textContent =
            'Mahalle istatistikleri hesaplanıyor...';

        try {

            const response = await fetch(
                `/api/PopDiscovery/mahalle-statistics?mahalleId=${encodeURIComponent(mahalleId)}`,
                {
                    signal: request.signal,
                    headers: {
                        Accept: 'application/json'
                    }
                }
            );

            if (!response.ok) {
                throw new Error(
                    `API hatası: ${response.status}`
                );
            }

            const data = await response.json();

            if (
                mahalleStatisticsRequest !== request ||
                quarterSelect.value !== mahalleId
            ) {
                return;
            }

            if (
                !data ||
                typeof data !== 'object' ||
                Array.isArray(data)
            ) {
                throw new Error(
                    'Geçersiz istatistik yanıtı.'
                );
            }

            panel.innerHTML = mahalleStatisticsFields
                .map(([label, key, digits, unit]) => {

                    const value = optionalNumber(data[key]);

                    const formatted = value === null
                        ? '—'
                        : value.toLocaleString('tr-TR', {
                            minimumFractionDigits: digits,
                            maximumFractionDigits: digits
                        }) + unit;

                    return `
                    <div class="pop-metric">
                        <span>
                            ${escapeHtml(label)}
                        </span>
                        <strong>
                            ${escapeHtml(formatted)}
                        </strong>
                    </div>
                `;

                }).join('');

        } catch (error) {

            if (
                request.signal.aborted ||
                mahalleStatisticsRequest !== request
            ) {
                return;
            }

            panel.textContent =
                'Mahalle istatistikleri alınamadı: ' +
                error.message;

            console.error(
                'Mahalle istatistikleri:',
                error
            );

        } finally {

            if (mahalleStatisticsRequest === request) {
                mahalleStatisticsRequest = null;
            }

        }
    }

    function renderGeneralReport(elapsed) {
        const sum = k => candidates.reduce((n, c) => n + (optionalNumber(c[k]) ?? 0), 0), total = sum('losAnalyzedBuildings'), visible = sum('losVisibleBuildings');
        const rows = [['Aday sayısı', candidates.length], ['Toplam LOS testi', total], ['Görünür test', visible], ['Engelli test', sum('losBlockedBuildings')], ['Belirsiz test', sum('losUnknownBuildings')], ['Raster örneği', sum('losTotalSamplesChecked')], ['Ağırlıklı görünürlük', total ? analysisValue(visible / total * 100, '%') : '—'], ['Ortalama görünür bina', formatNumber(visible / candidates.length, 2)], ['En iyi aday', candidates[0]?.name], ['API yanıt süresi', analysisValue(elapsed, ' ms')]];
        root.querySelector('#popGeneralReport').innerHTML = rows.map(([k, v]) => `<div class="pop-metric"><span>${escapeHtml(k)}</span><strong>${escapeHtml(typeof v === 'number' ? formatNumber(v, 0) : v)}</strong></div>`).join('') + '<small>Toplam testler benzersiz bina sayısı değildir.</small>';
    }
    function selectCandidate(index) {
        const c = candidates[index]; if (!c) return;
        activeCandidate = index;
        const button = root.querySelector('#popAddCandidate'); button.disabled = candidateSaveBusy || !!c.saved; button.textContent = c.saved ? '✓ Aday Eklendi' : '＋ Aday Ekle';
        setText('popAddCandidateMessage', ''); setText('popSelectedTitle', index === 0 ? '♛ En İyi POP Noktası' : 'Seçilen POP Adayı');
        setText('popWinnerId', `Aday #${c.optimizationRank}`); setText('popWinnerScore', `${formatNumber(c.losVisibleBuildings, 0)} görünür · ${analysisValue(c.losVisibilityRatio, '%')}`); setText('popWinnerCoords', `${c.lat}, ${c.lng}`); setText('popWinnerName', c.name); setText('popWinnerBuilding', c.building);
        rankingElement.querySelectorAll('[data-candidate]').forEach(b => b.classList.toggle('active', Number(b.dataset.candidate) === index));
        const selected = rankingElement.querySelector(`[data-candidate="${index}"]`); if (selected) { const top = selected.offsetTop; if (top < rankingElement.scrollTop || top + selected.offsetHeight > rankingElement.scrollTop + rankingElement.clientHeight) rankingElement.scrollTop = Math.max(0, top); }
        renderSummary(); if (map) { map.panTo([c.lat, c.lng]); drawCandidateMarkers(); }
    }

    // ==========================================
    // 8. GERÇEK POP ANALİZ API
    // ==========================================



    let candidateSaveBusy = false;

    function optionalGuid(value) {
        if (typeof value !== "string") {
            return null;
        }

        const guidPattern =
            /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i;

        return guidPattern.test(value) ? value : null;
    }

    function optionalNumber(value) {
        if (value === null ||
            value === undefined ||
            value === "") {
            return null;
        }

        const number = Number(value);

        return Number.isFinite(number) ? number : null;
    }

    async function adayEkle() {
        const candidate = candidates[activeCandidate];

        if (!candidate || candidateSaveBusy || candidate.saved) {
            return;
        }

        const button =
            root.querySelector("#popAddCandidate");

        candidateSaveBusy = true;
        button.disabled = true;
        button.textContent = "Kaydediliyor...";

        setText("popAddCandidateMessage", "");

        try {
            const original = candidate.originalData;

            const payload = {
                id: optionalGuid(original.id), name: candidate.name,
                latitude: candidate.lat, longitude: candidate.lng,
                mahalleId: optionalGuid(original.mahalleId), yolId: optionalGuid(original.yolId),
                ilceAdi: original.ilceAdi, mahalleAdi: original.mahalleAdi, yolAdi: original.yolAdi,
                adayTuru: 1, yapiTuru: 1, konumTarifi: [original.mahalleAdi, original.yolAdi, original.name, original.ilceAdi, 'Antalya'].filter(Boolean).join(' // '),
                dtmYukseklik: optionalNumber(original.gem15_dtm), dsmYukseklik: optionalNumber(original.gem15_dsm_p95),
                tahminiBinaYuksekligi: optionalNumber(original.gem15_ndsm_p95), antenYuksekligi: null, elektrikDurumu: 0, mulkIzniDurumu: 0,
                analysis: candidate.analysis
            };

            // Eksik adres bilgilerini sessizce
            // yanlış ilişkiye dönüştürme.
            if (payload.yolId && !payload.mahalleId) {
                throw new Error(
                    "Yol ID mevcut ancak mahalle ID eksik. " +
                    "Discovery API yanıtını kontrol edin."
                );
            }

            const response = await fetch(
                "/api/pop-adaylari",
                {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/json"
                    },
                    body: JSON.stringify(payload)
                }
            );

            if (!response.ok) {
                const errorText = await response.text();

                throw new Error(
                    `HTTP ${response.status}: ${errorText}`
                );
            }

            const saved = await response.json();

            console.log("POP adayı kaydedildi:", saved);

            if (candidates[activeCandidate] === candidate) setText("popAddCandidateMessage", "POP adayı başarıyla kaydedildi.");

            candidate.saved = true;
            if (candidates[activeCandidate] === candidate) button.textContent = "✓ Aday Eklendi";

        } catch (error) {
            console.error("Aday kayıt hatası:", error);

            setText(
                "popAddCandidateMessage",
                "Kayıt başarısız: " + error.message
            );

            button.textContent = "＋ Aday Ekle";

        } finally {
            candidateSaveBusy = false;
            button.disabled = !candidates[activeCandidate] || !!candidates[activeCandidate].saved;
            button.textContent = candidates[activeCandidate]?.saved ? "✓ Aday Eklendi" : "＋ Aday Ekle";
        }
    }

    async function loadPopCandidates() {
        const mahalleId = quarterSelect.value;
        if (!mahalleId || analysisBusy) return;
        analysisBusy = true; const version = ++analysisVersion;
        const params = readParameters();
        clearResults('Analiz devam ediyor...'); syncParameters(); syncRunButton(); runButton.textContent = 'Analiz yapılıyor...';
        try {
            const metadata = { analysisRadius: 3000, samplingStep: params.step, maxDegreeOfParallelism: params.maxDegreeOfParallelism, executionMode: 'TargetLevelParallel', candidateLimit: params.limit, minimumSpacing: params.minimumSpacing, minimumHeight: params.minimumHeight, analysisRunId: crypto.randomUUID(), analyzedAt: new Date().toISOString() };
            const url = new URL('/api/PopDiscovery/find-pop-candidates', window.location.origin);
            for (const [k, v] of Object.entries({ mahalleId, ...params, includeTargetBuildings: false })) url.searchParams.set(k, String(v));
            const start = performance.now(), result = await getData(url.toString()), elapsed = performance.now() - start;
            if (version !== analysisVersion) return;
            if (!Array.isArray(result)) throw new Error('API aday dizisi döndürmedi.');
            candidates = result.filter(item => item.geometry?.type === 'Point' && Array.isArray(item.geometry.coordinates) && item.geometry.coordinates.slice(0, 2).length === 2 && item.geometry.coordinates.slice(0, 2).every(Number.isFinite) && Math.abs(item.geometry.coordinates[0]) <= 180 && Math.abs(item.geometry.coordinates[1]) <= 90).map(item => ({ ...item, originalData: item, name: item.name || 'Çatı adayı', building: [item.ilceAdi, item.mahalleAdi, item.yolAdi].filter(Boolean).join(' · '), lat: item.geometry.coordinates[1], lng: item.geometry.coordinates[0], analysis: buildAnalysis(item, metadata) })).sort((a, b) => a.optimizationRank - b.optimizationRank);
            if (!candidates.length) { clearResults('Bu mahallede POP adayı bulunamadı.'); return; }
            root.querySelector('#popRankSearch').value = ''; summaryTab = 'LOS'; renderRanking(); drawCandidateVisibility(); selectCandidate(0); renderGeneralReport(elapsed);
            if (map) { const bounds = L.latLngBounds(candidates.map(c => [c.lat, c.lng])); if (bounds.isValid()) map.fitBounds(bounds, { padding: [40, 40], maxZoom: 14 }); }
        } catch (error) { if (version === analysisVersion) { clearResults('POP analizi başarısız.'); alert('POP adayları yüklenemedi: ' + error.message); } }
        finally { analysisBusy = false; syncRunButton(); syncParameters(); runButton.textContent = '▶ En İyi POP Noktasını Bul'; }
    }

    let savedCandidates = [];
    let listVersion = 0;

    const listView =
        root.querySelector("#popCandidateListView");

    const listCards =
        root.querySelector("#popListCards");

    function getAnalysis(candidate) {
        return candidate.analysis ?? {};
    }

    function getCandidateVisibleCount(candidate) {
        return optionalNumber(
            getAnalysis(candidate).losVisibleBuildings
        );
    }

    function isApproved(candidate) {
        return candidate.mulkIzniDurumu ===
            "OnOnayAlindi" ||
            candidate.mulkIzniDurumu ===
            "YaziliIzinAlindi";
    }

    function displayMetric(value, suffix = "") {
        const number = optionalNumber(value);

        return number === null
            ? "—"
            : formatNumber(number) + suffix;
    }

    function formatCandidateDate(value) {
        if (!value) return "—";

        const date = new Date(value);

        return Number.isNaN(date.getTime())
            ? "—"
            : date.toLocaleDateString("tr-TR", {
                day: "2-digit",
                month: "long",
                year: "numeric"
            });
    }



    async function deletePopCandidate(candidate) {
        if (!candidate?.id) {
            alert("Silinecek POP adayı bulunamadı.");
            return;
        }

        const confirmed = window.confirm(
            `"${candidate.name}" adlı POP adayını kalıcı olarak silmek istiyor musunuz?\n\nBu işlem geri alınamaz.`
        );

        if (!confirmed) {
            return;
        }

        try {
            const response = await fetch(
                `/api/pop-adaylari/${encodeURIComponent(candidate.id)}`,
                {
                    method: "DELETE"
                }
            );

            if (!response.ok) {
                if (response.status === 404) {
                    throw new Error("POP adayı veritabanında bulunamadı.");
                }

                throw new Error(
                    `Silme işlemi başarısız. HTTP: ${response.status}`
                );
            }

            // Veritabanından silme başarılı.
            // Şimdi listeyi ve sayaçları güncelle.
            await loadSavedCandidates();

        } catch (error) {
            console.error("POP adayı silme hatası:", error);

            alert(
                error.message || "POP adayı silinirken bir hata oluştu."
            );
        }
    }


    function createCandidateCard(candidate) {
        const analysis = getAnalysis(candidate);
        const approved = isApproved(candidate);

        const card = document.createElement("article");
        card.className = "pop-list-card";

        card.dataset.editId = candidate.id;
        card.tabIndex = 0;
        card.setAttribute("role", "button");

        card.setAttribute(
            "aria-label",
            `${candidate.name} adayını düzenle`
        );

        card.dataset.editId = candidate.id;
        card.tabIndex = 0;
        card.setAttribute("role", "button");
        card.setAttribute(
            "aria-label",
            `${candidate.name} adayını düzenle`
        );

        const coordinatesValid =
            Number.isFinite(candidate.latitude) &&
            Number.isFinite(candidate.longitude);


        const location = [
            candidate.ilceAdi,
            candidate.mahalleAdi,
            candidate.yolAdi
        ]
            .filter(value =>
                value !== null &&
                value !== undefined &&
                String(value).trim() !== ""
            )
            .join(" · ") || "Konum açıklaması yok";


        card.innerHTML = `
        <div class="pop-list-card-top">
            <div class="pop-list-card-identity">
                <div class="pop-list-card-icon">⌖</div>

                <div>
                    <h3>${escapeHtml(candidate.name)}</h3>
                    <p>${escapeHtml(location)}</p>
                </div>
            </div>

            <span class="pop-list-status
                ${approved ? "approved" : "pending"}">
                ${approved ? "✓ Ön Onaylı" : "◷ İncelenecek"}
            </span>
        </div>

        <div class="pop-list-card-metrics">
            <div class="pop-list-metric">
                <span>Bina Yüksekliği (GEM-15)</span>
                <strong>${analysisValue(analysis.gem15NdsmP95, " m")}</strong>
            </div>

            <div class="pop-list-metric">
                <span>GEM-15 DSM P95</span>
                <strong>${displayMetric(
            analysis.gem15DsmP95, " m"
        )}</strong>
            </div>

            <div class="pop-list-metric">
                <span>GEM-15 DTM</span>
                <strong>${displayMetric(
            analysis.gem15Dtm, " m"
        )}</strong>
            </div>

            <div class="pop-list-metric">
                <span>LOS Analiz Edilen Bina</span>
                <strong>${displayMetric(
            analysis.losAnalyzedBuildings
        )}</strong>
            </div>
        </div>

        <div class="pop-list-card-details">
            <span>
                ⚡ Elektrik:
                ${escapeHtml(candidate.elektrikDurumu)}
            </span>

            <span>
                ◈ Mülk izni:
                ${escapeHtml(candidate.mulkIzniDurumu)}
            </span>

            <span>
                ◉ Backhaul:
                ${candidate.backhaulAciklamasi
                ? "Bilgi girilmiş"
                : "Doğrulanmadı"}
            </span>
        </div>

        <div class="pop-list-card-footer">
            <span class="pop-list-date">
                ◷ ${formatCandidateDate(
                    candidate.createdAt
                )}
            </span>

            <div class="pop-list-actions">
            <button type="button" class="pop-copy-btn" data-copy-id="${escapeHtml(candidate.id)}" ${coordinatesValid ? "" : "disabled"}>Koordinatları Kopyala</button>
             <button
        type="button"
        class="pop-delete-btn"
        data-delete-id="${escapeHtml(candidate.id)}">
        🗑 Sil
    </button>   
            
            
            <button
                    class="pop-list-map-btn"
                    data-map-id="${candidate.id}"
                    ${coordinatesValid ? "" : "disabled"}>
                   📍 Haritada Gör
                </button>

                <button
                    class="pop-list-detail-btn"
                    data-detail-id="${candidate.id}">
                   📋 Detaylar
                </button>
            </div>
        </div>
    `;

        return card;
    }

    function renderCandidateList() {
        const search =
            root.querySelector("#popListSearch")
                .value.toLocaleLowerCase("tr-TR").trim();

        const filter =
            root.querySelector("#popListFilter").value;

        const sort =
            root.querySelector("#popListSort").value;

        const approvedCount =
            savedCandidates.filter(isApproved).length;

        setText("popListTotal", savedCandidates.length);
        setText("popListApproved", approvedCount);
        setText(
            "popListPending",
            savedCandidates.length - approvedCount
        );

        const filtered = savedCandidates.filter(candidate => {
            const searchable = [
                candidate.name,
                candidate.konumTarifi,
                candidate.ilceAdi, candidate.mahalleAdi, candidate.yolAdi
            ].join(" ").toLocaleLowerCase("tr-TR");

            if (!searchable.includes(search)) {
                return false;
            }

            if (filter === "approved" &&
                !isApproved(candidate)) {
                return false;
            }

            if (filter === "pending" &&
                isApproved(candidate)) {
                return false;
            }

            return true;
        });

        filtered.sort((a, b) => {
            if (sort === "visible") {
                return (getCandidateVisibleCount(b) ?? -1) -
                    (getCandidateVisibleCount(a) ?? -1);
            }

            const aDate = new Date(a.createdAt).getTime();
            const bDate = new Date(b.createdAt).getTime();

            return sort === "oldest"
                ? aDate - bDate
                : bDate - aDate;
        });

        listCards.replaceChildren();

        if (filtered.length === 0) {
            const empty = document.createElement("div");
            empty.className = "pop-list-empty";

            empty.textContent = savedCandidates.length === 0
                ? "Henüz kayıtlı POP adayı bulunmuyor."
                : "Arama kriterlerine uygun aday bulunamadı.";

            listCards.appendChild(empty);
            return;
        }

        const fragment = document.createDocumentFragment();

        filtered.forEach(candidate => {
            fragment.appendChild(
                createCandidateCard(candidate)
            );
        });

        listCards.appendChild(fragment);
    }



    function formatPopAddress(candidate) {
        const mahalle = candidate.mahalleAdi;
        const yol = candidate.yolAdi;
        const binaAdi = candidate.name;
        const ilce = candidate.ilceAdi;
        const il = "Antalya";

        return [
            mahalle,
            yol,
            binaAdi ? `(${binaAdi})` : null,
            ilce,
            il
        ]
            .filter(value =>
                value !== null &&
                value !== undefined &&
                String(value).trim() !== ""
            )
            .join(" // ") || "Adres bilgisi bulunamadı";
    }



    function showCandidateDetails(candidate) {
        document.getElementById("popCandidateDialog")?.remove();

        const analysis = getAnalysis(candidate);

        const dialog = document.createElement("dialog");
        dialog.id = "popCandidateDialog";
        dialog.className = "pop-candidate-dialog pop-details-dialog";

        // HTML içine veritabanı metinlerini güvenli yerleştir.
        const safe = value => escapeHtml(String(value ?? ""));

        const textValue = value =>
            value === null || value === undefined ||
                String(value).trim() === ""
                ? "Belirtilmedi"
                : String(value);

        const numberValue = (value, decimals = 2, unit = "") => {
            const number = optionalNumber(value);
            return number === null
                ? "—"
                : number.toLocaleString("tr-TR", {
                    maximumFractionDigits: decimals
                }) + unit;
        };

        const enumNames = {
            PopNoktasi: "POP Noktası",
            MerkezIstasyon: "Merkez İstasyon",
            RoleAraNokta: "Röle / Ara Nokta",
            BinaCatisi: "Bina Çatısı",
            Direk: "Direk",
            TelekomunikasyonKulesi: "Telekomünikasyon Kulesi",
            Tepe: "Tepe",
            DagZirvesi: "Dağ Zirvesi",
            SanayiTesisi: "Sanayi Tesisi",
            SuDeposu: "Su Deposu",
            Bilinmiyor: "Bilinmiyor",
            VarHazir: "Var / Hazır",
            VarYeniHatGerekli: "Var / Yeni Hat Gerekli",
            YokGetirilebilir: "Yok / Getirilebilir",
            YokGetirilemez: "Yok / Getirilemez",
            Gorusulmedi: "Görüşülmedi",
            GorusulduKararYok: "Görüşüldü / Karar Yok",
            OnOnayAlindi: "Sözlü İzin Alındı",
            YaziliIzinAlindi: "Yazılı İzin Alındı",
            Reddedildi: "Reddedildi"
        };

        const friendly = value =>
            enumNames[value] ?? textValue(value);

        const field = (label, value) => `
        <div class="pop-details-field">
            <span>${safe(label)}</span>
            <strong>${safe(textValue(value))}</strong>
        </div>
    `;

        const section = (icon, title, content) => `
        <section class="pop-details-section">
            <h3>
                <span class="pop-details-section-icon">${icon}</span>
                ${safe(title)}
            </h3>
            ${content}
        </section>
    `;

        const grid = items => `
        <div class="pop-details-fields">
            ${items.map(([label, value]) =>
            field(label, value)
        ).join("")}
        </div>
    `;

        const note = (title, value) => `
        <div class="pop-details-note">
            <div class="pop-details-note-title">${safe(title)}</div>
            <div class="pop-details-note-content">
                ${safe(textValue(value))}
            </div>
        </div>
    `;

        const metric = (label, value, unit = "") => `
        <div class="pop-details-metric">
            <span>${safe(label)}</span>
            <strong>${safe(value)}</strong>
            ${unit ? `<small>${safe(unit)}</small>` : ""}
        </div>
    `;

        const approved = isApproved(candidate);
        const locationName = [candidate.ilceAdi, candidate.mahalleAdi, candidate.yolAdi].filter(Boolean).join(' · ') || 'Konum belirtilmedi';
        const measuredBuildingHeight = optionalNumber(candidate.olculenYapiYuksekligi), antennaHeight = optionalNumber(candidate.antenYuksekligi);
        const totalAntennaHeight = measuredBuildingHeight !== null && antennaHeight !== null ? measuredBuildingHeight + antennaHeight : null;
        const analysisSection = (icon, title, group, extra = '') => section(icon, title, extra + grid(analysisRows(analysis, group)));

        dialog.innerHTML = `
        <div class="pop-details-layout">

            <header class="pop-details-header">
                <div class="pop-details-heading">
                    <div class="pop-details-eyebrow">
                        WISPPLANNER / POP ADAYI ANALİZ DOSYASI
                    </div>
                    <h2>${safe(candidate.name)}</h2>
                    <p>${safe(locationName)}</p>

                    <div class="pop-details-tags">
                        <span>${safe(friendly(candidate.adayTuru))}</span>
                        <span>${safe(friendly(candidate.yapiTuru))}</span>
                        <span class="${approved ? "is-approved" : "is-pending"}">
                            ${approved ? "✓ Ön Onaylı" : "◷ İncelenecek"}
                        </span>
                    </div>
                </div>

                <button type="button"
                        class="pop-details-close"
                        aria-label="Detayları kapat"
                        data-close-details>
                    ×
                </button>
            </header>

            <div class="pop-details-content">

                <div class="pop-details-metrics">
                    ${[['DSM P95', 'gem15DsmP95', ' m'], ['DTM', 'gem15Dtm', ' m'], ['Bina yüksekliği', 'gem15NdsmP95', ' m'], ['Analiz edilen', 'losAnalyzedBuildings'], ['Görünür bina', 'losVisibleBuildings'], ['Engelli bina', 'losBlockedBuildings'], ['LOS görünürlük', 'losVisibilityRatio', '%'], ['Optimizasyon sırası', 'optimizationRank']].map(([label, key, unit]) => metric(label, analysisValue(analysis[key], unit))).join('')}
                </div>

                ${section("⌖", "Konum ve Adres Bilgileri", grid([
            ["Enlem", candidate.latitude],
            ["Boylam", candidate.longitude],
            ["İl", "Antalya"],
            ["İlçe", candidate.ilceAdi],
            ["Mahalle", candidate.mahalleAdi],
            ["Yol / Cadde / Sokak", candidate.yolAdi],
            ["Bina Adı", candidate.name],
            ["Konum Tarifi", formatPopAddress(candidate)],

            ["Aday Türü", friendly(candidate.adayTuru)],
            ["Yapı Türü", friendly(candidate.yapiTuru)]
        ]))}


                ${analysisSection('△', 'GEM-15 Yükseklik Analizi', 'GEM-15')}
                ${analysisSection('▦', 'GEM-15 Mekânsal Örnekleme', 'Örnekleme', pixelGrid(analysis))}
                ${analysisSection('◉', 'GDAL Viewshed Analizi', 'GDAL', visibilityChart(analysis, 'GDAL'))}
                ${analysisSection('◎', 'LOS Görünürlük Analizi', 'LOS', visibilityChart(analysis, 'LOS'))}
                ${section('▥', 'GDAL ve LOS Karşılaştırması', comparisonChart(analysis) || '<p>Karşılaştırma verisi yok.</p>')}
                ${analysisSection('⚙', 'Optimizasyon ve Performans', 'Sistem', performanceChart(analysis))}
                ${analysisSection('☷', 'Analiz Parametreleri', 'Parametreler')}

                ${section("⚡", "Altyapı ve Operasyon Durumu", grid([
            ["Elektrik Durumu",
                friendly(candidate.elektrikDurumu)],
            ["Mülk İzni Durumu",
                friendly(candidate.mulkIzniDurumu)],
            ["Backhaul Açıklaması",
                candidate.backhaulAciklamasi],
            ["Anten Yüksekliği", numberValue(antennaHeight, 2, " m")], ["Ölçülen Yapı Yüksekliği", numberValue(measuredBuildingHeight, 2, " m")], ["Toplam Anten Yüksekliği (AGL)", numberValue(totalAntennaHeight, 2, " m")], ["Tahmini Hane Sayısı", numberValue(candidate.tahminiHaneSayisi, 0)]
        ]))}

                ${section("▤", "Saha Keşfi ve Pazar Notları", `
                    <div class="pop-details-notes">
                        ${note("Saha Gözlem Notu",
            candidate.sahaGozlemNotu)}
                        ${note("Rakip Pazar Notu",
                candidate.rakipPazarNotu)}
                        ${note("Mülk Sahibi Görüşme Notu",
                    candidate.mulkSahibiGorusmeNotu)}
                    </div>
                `)}

                ${section("◷", "Kayıt Bilgileri", grid([
                        ["POP Adayı ID", candidate.id],
                        ["Oluşturulma Tarihi",
                            analysisValue(candidate.createdAt, "date")],
                        ["Son Güncelleme",
                            analysisValue(candidate.updatedAt, "date")],
                        ["Değerlendirme Durumu",
                            approved ? "Ön Onaylı" : "İncelenecek"]
                    ]))}

            </div>

            <footer class="pop-details-footer">
                <span>WispPlanner · POP Adayı Analiz Dosyası</span>
                <button type="button"
                        class="pop-details-close-button"
                        data-close-details>
                    Kapat
                </button>
            </footer>

        </div>
    `;

        document.body.appendChild(dialog);

        dialog.querySelectorAll("[data-close-details]")
            .forEach(button => {
                button.addEventListener("click", () => {
                    dialog.close();
                });
            });

        dialog.addEventListener("click", event => {
            if (event.target === dialog) {
                dialog.close();
            }
        });

        dialog.addEventListener("close", () => {
            dialog.remove();
        }, { once: true });

        dialog.showModal();
    }



    function openCandidateEditor(candidate) {
        document.getElementById("popEditDialog")?.remove();

        const dialog = document.createElement("dialog");
        dialog.id = "popEditDialog";
        dialog.className = "pop-edit-dialog";

        dialog.innerHTML = `
        <form id="popEditForm">
            <div class="pop-edit-header">
                <div>
                    <h2>POP Adayı Düzenle</h2>
                    <p>Mevcut aday bilgilerini güncelleyin.</p>
                </div>
                <button type="button"
                        id="popEditClose">✕</button>
            </div>

            <div class="pop-edit-body">
                <div class="pop-edit-map"
                     id="popEditMap"></div>

                <div class="pop-edit-fields">
                    <label>Aday Adı
                        <input name="name" required
                               maxlength="200">
                    </label>

                    <label>Aday Türü
                        <select name="adayTuru">
                            <option value="1">POP Noktası</option>
                            <option value="2">Merkez İstasyon</option>
                            <option value="3">Röle / Ara Nokta</option>
                        </select>
                    </label>

                    <label>Yapı Türü
                        <select name="yapiTuru">
                            <option value="1">Bina Çatısı</option>
                            <option value="2">Direk</option>
                            <option value="3">Telekomünikasyon Kulesi</option>
                            <option value="4">Tepe</option>
                            <option value="5">Dağ Zirvesi</option>
                            <option value="6">Sanayi Tesisi</option>
                            <option value="7">Su Deposu</option>
                            <option value="99">Diğer</option>
                        </select>
                    </label>

                    <div class="pop-edit-two">
                        <label>Enlem
                            <input name="latitude"
                                   type="number"
                                   step="any"
                                   min="-90" max="90"
                                   required>
                        </label>
                        <label>Boylam
                            <input name="longitude"
                                   type="number"
                                   step="any"
                                   min="-180" max="180"
                                   required>
                        </label>
                    </div>


<div class="pop-edit-two">
    <label>Ölçülen Yapı Yüksekliği (m)
        <input
            name="olculenYapiYuksekligi"
            type="number"
            step="any"
            min="0"
            placeholder="Örn: 18.5">
    </label>

    <label>Anten Yüksekliği (m)
        <input
            name="antenYuksekligi"
            type="number"
            step="any"
            min="0"
            placeholder="Örn: 3">
    </label>
</div>

<label>Tahmini Hane Sayısı
    <input
        name="tahminiHaneSayisi"
        type="number"
        step="1"
        min="0">
</label>


                    <label>Elektrik Durumu
                        <select name="elektrikDurumu">
                            <option value="0">Bilinmiyor</option>
                            <option value="1">Var (Hazır)</option>
                            <option value="2">Yeni Hat Gerekli</option>
                            <option value="3">Yok (Getirilebilir)</option>
                            <option value="4">Yok (Getirilemez)</option>
                        </select>
                    </label>

                    <label>Mülk İzni
                        <select name="mulkIzniDurumu">
                            <option value="0">Görüşülmedi</option>
                            <option value="1">Görüşüldü (Karar Yok)</option>
                            <option value="2">Sözlü İzin Alındı</option>
                            <option value="3">Yazılı İzin Alındı</option>
                            <option value="4">Reddedildi</option>
                        </select>
                    </label>

                    <label>Konum Tarifi
                        <textarea name="konumTarifi"></textarea>
                    </label>

                    <label>Mülk Sahibi / Görüşme Notu
                        <textarea
                            name="mulkSahibiGorusmeNotu"></textarea>
                    </label>

                    <label>Backhaul Açıklaması
                        <textarea
                            name="backhaulAciklamasi"></textarea>
                    </label>

<label>Saha Gözlem Notu
    <textarea
        name="sahaGozlemNotu"
        maxlength="5000"
        rows="5"
        placeholder="Sahadaki fiziksel koşulları, görüş hattını ve diğer gözlemlerinizi yazın..."></textarea>
</label>

<label>Rakip Pazar Notu
    <textarea
        name="rakipPazarNotu"
        maxlength="5000"
        rows="5"
        placeholder="Rakip WISP firmaları, mevcut altyapı ve pazar koşullarını yazın..."></textarea>
</label>


                </div>
            </div>

            <div class="pop-edit-footer">
                <span id="popEditMessage" role="status"></span>
                <button type="submit" id="popEditSave">
                    Kaydet
                </button>
            </div>
        </form>
    `;

        document.body.appendChild(dialog);

        const form = dialog.querySelector("#popEditForm");

        const enumValues = {
            adayTuru: {
                PopNoktasi: 1,
                MerkezIstasyon: 2,
                RoleAraNokta: 3
            },
            yapiTuru: {
                BinaCatisi: 1,
                Direk: 2,
                TelekomunikasyonKulesi: 3,
                Tepe: 4,
                DagZirvesi: 5,
                SanayiTesisi: 6,
                SuDeposu: 7,
                Diger: 99
            },
            elektrikDurumu: {
                Bilinmiyor: 0,
                VarHazir: 1,
                VarYeniHatGerekli: 2,
                YokGetirilebilir: 3,
                YokGetirilemez: 4
            },
            mulkIzniDurumu: {
                Gorusulmedi: 0,
                GorusulduKararYok: 1,
                OnOnayAlindi: 2,
                YaziliIzinAlindi: 3,
                Reddedildi: 4
            }
        };

        function enumNumber(field, value) {
            if (Number.isInteger(value)) return value;

            const numeric = Number(value);
            if (value !== null &&
                value !== "" &&
                Number.isInteger(numeric)) {
                return numeric;
            }

            return enumValues[field]?.[value] ?? 0;
        }

        function setField(name, value) {
            form.elements.namedItem(name).value = value ?? "";
        }

        setField("name", candidate.name);
        setField("latitude", candidate.latitude);
        setField("longitude", candidate.longitude);
        setField("konumTarifi", candidate.konumTarifi);
        setField(
            "olculenYapiYuksekligi",
            candidate.olculenYapiYuksekligi
        );
        setField("antenYuksekligi", candidate.antenYuksekligi);
        setField("tahminiHaneSayisi", candidate.tahminiHaneSayisi);
        setField("mulkSahibiGorusmeNotu",
            candidate.mulkSahibiGorusmeNotu);
        setField("backhaulAciklamasi",
            candidate.backhaulAciklamasi);

        setField(
            "sahaGozlemNotu",
            candidate.sahaGozlemNotu
        );

        setField(
            "rakipPazarNotu",
            candidate.rakipPazarNotu
        );

        for (const field of Object.keys(enumValues)) {
            setField(
                field,
                enumNumber(field, candidate[field])
            );
        }

        dialog.querySelector("#popEditClose")
            .addEventListener("click", () => dialog.close());

        dialog.addEventListener("close", () => {
            dialog.remove();
        });

        dialog.showModal();

        // Leaflet haritasını dialog açıldıktan sonra oluştur.
        let editMap = null;

        const lat = Number(candidate.latitude);
        const lng = Number(candidate.longitude);

        if (typeof L !== "undefined" &&
            Number.isFinite(lat) &&
            Number.isFinite(lng)) {

            editMap = L.map("popEditMap")
                .setView([lat, lng], 16);

            L.tileLayer(satelliteUrl, {
                maxZoom: 19,
                attribution: "Tiles © Esri"
            }).addTo(editMap);

            const marker = L.marker([lat, lng], {
                draggable: true
            }).addTo(editMap);

            marker.on("dragend", () => {
                const position = marker.getLatLng();

                setField("latitude",
                    position.lat.toFixed(7));
                setField("longitude",
                    position.lng.toFixed(7));
            });

            editMap.on("click", event => {
                marker.setLatLng(event.latlng);

                setField("latitude",
                    event.latlng.lat.toFixed(7));
                setField("longitude",
                    event.latlng.lng.toFixed(7));
            });

            for (const field of ["latitude", "longitude"]) {
                form.elements.namedItem(field)
                    .addEventListener("change", () => {
                        const newLat = Number(
                            form.elements.namedItem("latitude").value
                        );
                        const newLng = Number(
                            form.elements.namedItem("longitude").value
                        );

                        if (Number.isFinite(newLat) &&
                            Number.isFinite(newLng) &&
                            Math.abs(newLat) <= 90 &&
                            Math.abs(newLng) <= 180) {
                            marker.setLatLng([newLat, newLng]);
                            editMap.panTo([newLat, newLng]);
                        }
                    });
            }

            setTimeout(() => editMap.invalidateSize(), 100);
        }

        dialog.addEventListener("close", () => {
            editMap?.remove();
        });

        form.addEventListener("submit", async event => {
            event.preventDefault();

            const saveButton =
                dialog.querySelector("#popEditSave");
            const message =
                dialog.querySelector("#popEditMessage");

            const numberOrNull = name => {
                const value =
                    form.elements.namedItem(name).value;

                return value === "" ? null : Number(value);
            };

            const payload = {
                name: form.elements.namedItem("name").value.trim(),
                latitude: numberOrNull("latitude"),
                longitude: numberOrNull("longitude"),
                adayTuru: Number(form.elements.namedItem("adayTuru").value),
                yapiTuru: Number(form.elements.namedItem("yapiTuru").value),
                konumTarifi: form.elements.namedItem("konumTarifi").value,
                olculenYapiYuksekligi:
                    numberOrNull("olculenYapiYuksekligi"),


                antenYuksekligi: numberOrNull("antenYuksekligi"),
                tahminiHaneSayisi: numberOrNull("tahminiHaneSayisi"),
                elektrikDurumu: Number(
                    form.elements.namedItem("elektrikDurumu").value
                ),
                mulkIzniDurumu: Number(
                    form.elements.namedItem("mulkIzniDurumu").value
                ),
                mulkSahibiGorusmeNotu:
                    form.elements.namedItem("mulkSahibiGorusmeNotu").value,
                backhaulAciklamasi:
                    form.elements.namedItem("backhaulAciklamasi").value,
                sahaGozlemNotu:
                    form.elements.namedItem("sahaGozlemNotu").value,

                rakipPazarNotu:
                    form.elements.namedItem("rakipPazarNotu").value
            };

            saveButton.disabled = true;
            saveButton.textContent = "Kaydediliyor...";
            message.textContent = "";

            try {
                const response = await fetch(
                    `/api/pop-adaylari/${encodeURIComponent(candidate.id)}`,
                    {
                        method: "PUT",
                        headers: {
                            "Content-Type": "application/json"
                        },
                        body: JSON.stringify(payload)
                    }
                );

                if (!response.ok) {
                    throw new Error(
                        `Güncelleme başarısız: HTTP ${response.status}`
                    );
                }

                await loadSavedCandidates();
                dialog.close();

            } catch (error) {
                console.error("POP güncelleme hatası:", error);
                message.textContent = error.message;

            } finally {
                saveButton.disabled = false;
                saveButton.textContent = "Kaydet";
            }
        });
    }

    async function loadSavedCandidates() {
        const version = ++listVersion;

        listCards.textContent = "POP adayları yükleniyor...";

        try {
            const data = await getData("/api/pop-adaylari");

            if (version !== listVersion) return;

            if (!Array.isArray(data)) {
                throw new Error("Beklenmeyen API yanıtı.");
            }

            savedCandidates = data;
            renderCandidateList();

        } catch (error) {
            if (version !== listVersion) return;

            console.error("POP aday listesi hatası:", error);

            listCards.textContent =
                "Adaylar yüklenemedi: " + error.message;
        }
    }


    // ==========================================
    // 9. ADRES DEĞİŞİKLİKLERİ
    // ==========================================

    provinceSelect.addEventListener(
        "change",
        async () => {

            ++analysisVersion;
            resetMahalleStatistics();
            clearResults();

            showSelectedBoundary();

            await loadDistricts(
                provinceSelect.value
            );

            showSelectedBoundary();
            syncRunButton();
        }
    );

    districtSelect.addEventListener(
        "change",
        async () => {

            ++analysisVersion;
            resetMahalleStatistics();
            clearResults();

            showSelectedBoundary();

            await loadQuarters(
                districtSelect.value
            );

            showSelectedBoundary();
            syncRunButton();
        }
    );

    quarterSelect.addEventListener("change", () => {
        ++analysisVersion;
        resetMahalleStatistics();
        clearResults();
        showSelectedBoundary();
        void loadMahalleStatistics();
    });

    // ==========================================
    // 10. BUTON OLAYLARI
    // ==========================================

    root.addEventListener(
        "click",
        async event => {

            const target = event.target;

            if (!(target instanceof Element)) {
                return;
            }

            const copyButton = target.closest('[data-copy-id]');
            if (copyButton) { event.stopPropagation(); const c = savedCandidates.find(x => String(x.id) === copyButton.dataset.copyId); if (c && Number.isFinite(c.latitude) && Number.isFinite(c.longitude)) { try { await navigator.clipboard.writeText(`${c.latitude}, ${c.longitude}`); copyButton.textContent = '✓ Kopyalandı'; setTimeout(() => copyButton.textContent = 'Koordinatları Kopyala', 2000); } catch (e) { alert('Koordinatlar kopyalanamadı: ' + e.message); } } return; }
            const summaryButton = target.closest('[data-summary-tab]'); if (summaryButton) { summaryTab = summaryButton.dataset.summaryTab; renderSummary(); return; }
            if (target.closest('#popResetParams')) { for (const [key, , , , , value] of parameterSpecs) root.querySelector('#popParam-' + key).value = value; syncParameters(); return; }
            if (target.closest("#popRefreshList")) {
                await loadSavedCandidates();
                return;
            }

            const deleteButton = event.target.closest("[data-delete-id]");

            if (deleteButton) {
                event.preventDefault();
                event.stopPropagation();

                const candidateId = deleteButton.dataset.deleteId;

                const candidate = savedCandidates.find(
                    x => String(x.id) === String(candidateId)
                );

                if (candidate) {
                    void deletePopCandidate(candidate);
                }

                return;
            }



            const mapButton = target.closest("[data-map-id]");

            if (mapButton) {
                event.preventDefault();
                event.stopPropagation();

                const candidate = savedCandidates.find(
                    item => item.id === mapButton.dataset.mapId
                );

                if (!candidate) return;

                const lat = candidate.latitude;
                const lng = candidate.longitude;

                if (
                    lat == null ||
                    lng == null ||
                    !Number.isFinite(Number(lat)) ||
                    !Number.isFinite(Number(lng))
                ) {
                    alert("Bu adayın koordinat bilgisi yok.");
                    return;
                }

                const params = new URLSearchParams({
                    lat: String(lat),
                    lng: String(lng),
                    name: candidate.name || "POP Adayı"
                });

                const url = `/pop-map.html?${params.toString()}`;

                window.open(url, "_blank", "noopener,noreferrer");

                return;
            }


            const detailButton =
                target.closest("[data-detail-id]");

            if (detailButton) {
                const candidate = savedCandidates.find(
                    item => item.id === detailButton.dataset.detailId
                );

                if (!candidate) return;

                showCandidateDetails(candidate);
                return;
            }

            // ==========================================
            // POP ADAYI KARTINA TIKLANDIĞINDA DÜZENLE
            // ==========================================

            const editCard = target.closest("[data-edit-id]");

            if (editCard) {
                const candidate = savedCandidates.find(
                    item => item.id === editCard.dataset.editId
                );

                if (!candidate) return;

                openCandidateEditor(candidate);
                return;
            }

            // Üst sekmeler
            const tab =
                target.closest("[data-tab]");





            if (tab) {
                const selectedTab = tab.dataset.tab;

                if (selectedTab !== "best" &&
                    selectedTab !== "list") {
                    alert(
                        "Bu sekme sonraki aşamada geliştirilecek."
                    );
                    return;
                }

                root.querySelectorAll("[data-tab]")
                    .forEach(button => {
                        button.classList.toggle(
                            "active",
                            button === tab
                        );
                    });

                const grid = root.querySelector("#popGrid");

                grid.hidden = selectedTab !== "best";
                listView.hidden = selectedTab !== "list";

                if (selectedTab === "list") {
                    await loadSavedCandidates();
                } else {
                    setTimeout(() => {
                        map?.invalidateSize();
                    }, 100);
                }

                return;
            }


            // Aday seçimi
            const rankingButton =
                target.closest("[data-candidate]");

            if (rankingButton) {
                selectCandidate(
                    Number(
                        rankingButton.dataset.candidate
                    )
                );

                return;
            }

            // Harita / Uydu
            const baseButton =
                target.closest("[data-base]");

            if (baseButton) {
                setBase(
                    baseButton.dataset.base
                );
                return;
            }

            // Analiz kapsamı

            // POP adayını PostgreSQL'e kaydet
            if (target.closest("#popAddCandidate")) {
                await adayEkle();
                return;
            }
            // Analizi başlat

            // Analizi başlat
            if (target.closest("#popRun")) {
                await loadPopCandidates();
                return;
            }


            // 3D
            if (target.closest("#pop3d")) {
                alert(
                    "3D görünüm henüz entegre edilmedi."
                );
                return;
            }

            // Tam ekran
            if (target.closest("#popFullscreen")) {

                const container =
                    root.querySelector(
                        ".pop-map-wrap"
                    );

                if (document.fullscreenElement) {
                    await document.exitFullscreen();
                } else {
                    await container
                        ?.requestFullscreen?.();
                }

                setTimeout(() => {
                    map?.invalidateSize();
                }, 150);

                return;
            }
        }
    );



    // ==========================================
    // 12. HARİTA KATMANLARI
    // ==========================================

    root.addEventListener(
        "change",
        event => {

            const layerName =
                event.target.dataset?.layer;

            if (!layerName || !map) {
                return;
            }

            const layers = {
                buildings: buildingLayer,
                heat: heatLayer,
                markers: markerLayer,
                boundary: boundaryLayer
            };

            const layer =
                layers[layerName];

            if (!layer) {
                return;
            }

            if (event.target.checked) {
                layer.addTo(map);
            } else {
                map.removeLayer(layer);
            }
        }
    );


    // ==========================================
    // ADAY LİSTESİ - ARAMA VE FİLTRELEME
    // ==========================================

    root.querySelector("#popListSearch")
        .addEventListener("input", renderCandidateList);

    root.querySelector("#popListFilter")
        .addEventListener("change", renderCandidateList);

    root.querySelector("#popListSort")
        .addEventListener("change", renderCandidateList);





    // ==========================================
    // 13. DIŞARIDAN ERİŞİM
    // ==========================================

    root.querySelector('#popRankSearch').addEventListener('input', () => { if (candidates.length) renderRanking(); });
    for (const [key] of parameterSpecs) root.querySelector('#popParam-' + key).addEventListener('input', syncParameters);
    syncParameters(); syncRunButton();
    window.WispPop = {

        show: function () {

            initMap();

            if (!addressInitialized) {
                addressInitialized = true;

                loadProvinces();
            }

            if (candidates.length > 0) {
                selectCandidate(
                    activeCandidate
                );
            }

            setTimeout(() => {
                map?.invalidateSize();
            }, 100);
        },

        hide: function () {
            // Gerektiğinde genişletilebilir.
        }
    };

})();
