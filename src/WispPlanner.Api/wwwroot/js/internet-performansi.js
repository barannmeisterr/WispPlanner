
/*
 * WispPlanner - İnternet Performans Analizi
 *
 * Özellikler:
 * - Mahalle bazlı internet performansı
 * - İlçe filtreleme
 * - Download / Upload / Ping analizi
 * - GeoJSON mahalle poligonları
 * - Renk skalası
 * - İstatistik kartları
 * - Leaflet popup bilgileri
 *
 * Mevcut map.js dosyasındaki map nesnesini kullanır.
 */

(() => {
    "use strict";

    const API = "/api/internet-performansi";

    let layer = null;
    let data = null;

    let initialized = false;
    let visible = false;
    let requestVersion = 0;

    const districtNames = new Map();

    // ========================================
    // 1. YARDIMCI FONKSİYONLAR
    // ========================================

    const $ = id =>
        document.getElementById(id);

    const safe = value =>
        String(value ?? "").replace(
            /[&<>"']/g,
            c => ({
                "&": "&amp;",
                "<": "&lt;",
                ">": "&gt;",
                '"': "&quot;",
                "'": "&#39;"
            }[c])
        );

    const fmt = (value, digits = 2) => {

        if (
            value == null ||
            !Number.isFinite(Number(value))
        ) {
            return "Veri yok";
        }

        return Number(value).toLocaleString(
            "tr-TR",
            {
                maximumFractionDigits: digits
            }
        );
    };

    const currentMetric = () =>
        $("performansMetrikSelect")?.value ||
        "downloadMbps";

    const selectedDistrict = () =>
        $("performansIlceSelect")?.value || "";

    const enabled = () =>
        $("performansKatmanAktif")?.checked ?? true;

    const mapInstance = () =>
        typeof map !== "undefined" ? map : null;


    // ========================================
    // 2. PERFORMANS RENK SKALALARI
    // ========================================

    const palettes = {

        downloadMbps: [

            {
                max: 16,
                color: "#dc2626",
                label: "0–16 Mbps"
            },
            {
                max: 35,
                color: "#f97316",
                label: "16–35 Mbps"
            },
            {
                max: 50,
                color: "#eab308",
                label: "35–50 Mbps"
            },
            {
                max: 100,
                color: "#22c55e",
                label: "50–100 Mbps"
            },
            {
                max: Infinity,
                color: "#2563eb",
                label: "100+ Mbps"
            }
        ],

        uploadMbps: [

            {
                max: 5,
                color: "#dc2626",
                label: "0–5 Mbps"
            },
            {
                max: 10,
                color: "#f97316",
                label: "5–10 Mbps"
            },
            {
                max: 20,
                color: "#eab308",
                label: "10–20 Mbps"
            },
            {
                max: 50,
                color: "#22c55e",
                label: "20–50 Mbps"
            },
            {
                max: Infinity,
                color: "#2563eb",
                label: "50+ Mbps"
            }
        ],

        latencyMs: [

            {
                max: 20,
                color: "#2563eb",
                label: "0–20 ms"
            },
            {
                max: 40,
                color: "#22c55e",
                label: "20–40 ms"
            },
            {
                max: 70,
                color: "#eab308",
                label: "40–70 ms"
            },
            {
                max: 120,
                color: "#f97316",
                label: "70–120 ms"
            },
            {
                max: Infinity,
                color: "#dc2626",
                label: "120+ ms"
            }
        ]
    };


    // ========================================
    // 3. PERFORMANS RENGİNİ HESAPLA
    // ========================================

    function colorFor(value) {

        if (
            value == null ||
            !Number.isFinite(Number(value))
        ) {
            return "#94a3b8";
        }

        const numericValue = Number(value);

        const metric = currentMetric();

        const palette = palettes[metric];

        const range = palette.find(
            item => numericValue < item.max
        );

        return range?.color || "#94a3b8";
    }


    // ========================================
    // 4. DURUM MESAJLARI
    // ========================================

    function setStatus(message, error = false) {

        const element = $("performansDurum");

        if (!element) {
            return;
        }

        element.textContent = message;

        element.classList.toggle(
            "error",
            error
        );
    }


    // ========================================
    // 5. RENK SKALASINI OLUŞTUR
    // ========================================

    function renderLegend() {

        const element = $("performansRenkSkalasi");

        if (!element) {
            return;
        }

        const metric = currentMetric();

        const palette = palettes[metric];

        element.innerHTML = palette.map(item => {

            return `
                <div class="performans-legend-row">

                    <i style="background:${item.color}"></i>

                    <span>${item.label}</span>

                </div>
            `;

        }).join("");

        element.innerHTML += `
            <div class="performans-legend-row">

                <i style="background:#94a3b8"></i>

                <span>Veri yok</span>

            </div>
        `;
    }


    // ========================================
    // 6. MAHALLE POPUP BİLGİLERİ
    // ========================================

    function popupHtml(properties) {

        const p = properties || {};

        return `
            <div class="performans-popup">

                <strong>
                    ${safe(p.mahalleAdi)}
                </strong>

                <div>
                    Download:
                    <b>${fmt(p.downloadMbps)} Mbps</b>
                </div>

                <div>
                    Upload:
                    <b>${fmt(p.uploadMbps)} Mbps</b>
                </div>

                <div>
                    Ping:
                    <b>${fmt(p.latencyMs)} ms</b>
                </div>

                <div>
                    Performans hücresi:
                    <b>${fmt(p.hucreSayisi, 0)}</b>
                </div>

                <div>
                    Tahmini test ağırlığı:
                    <b>${fmt(p.tahminiTestAgirligi)}</b>
                </div>

                <small>
                    Mahalle değerleri coğrafi
                    ağırlıklandırmayla tahmin edilmiştir.
                </small>

            </div>
        `;
    }


    // ========================================
    // 7. İSTATİSTİKLERİ HESAPLA
    // ========================================

    function renderStats(features) {

        const element = $("performansIstatistikler");

        if (!element) {
            return;
        }

        const metric = currentMetric();

        const values = features
            .map(feature => feature.properties?.[metric])
            .filter(value =>
                value != null &&
                Number.isFinite(Number(value))
            )
            .map(Number);

        const average = values.length > 0
            ? values.reduce(
                (sum, value) => sum + value,
                0
            ) / values.length
            : null;

        const unit = metric === "latencyMs"
            ? "ms"
            : "Mbps";

        element.innerHTML = `

            <div class="performans-stat">

                <span>Gösterilen mahalle</span>

                <b>${features.length}</b>

            </div>

            <div class="performans-stat">

                <span>Ölçüm verisi olan</span>

                <b>${values.length}</b>

            </div>

            <div class="performans-stat">

                <span>
                    Mahalle ortalamalarının ortalaması
                </span>

                <b>${fmt(average)} ${unit}</b>

            </div>
        `;
    }


    // ========================================
    // 8. LEAFLET HARİTASINI ÇİZ
    // ========================================

    function draw(fit = false) {

        const leafletMap = mapInstance();

        if (!leafletMap || !data) {
            return;
        }

        // Önceki performans katmanını kaldır.
        if (layer) {

            leafletMap.removeLayer(layer);

            layer = null;
        }

        const features = data.features || [];

        renderLegend();

        renderStats(features);

        // Modül kapalıysa poligon çizme.
        if (!visible || !enabled()) {
            return;
        }

        // GeoJSON katmanını oluştur.
        layer = L.geoJSON(data, {

            style: feature => {

                const value =
                    feature.properties?.[currentMetric()];

                return {

                    color: "#f8fafc",

                    weight: 1,

                    opacity: 0.9,

                    fillColor: colorFor(value),

                    fillOpacity: 0.65
                };
            },

            onEachFeature: (feature, polygon) => {

                // Mahalle popup bilgileri
                polygon.bindPopup(
                    popupHtml(feature.properties)
                );

                // Fare mahalle üzerine geldiğinde
                polygon.on("mouseover", () => {

                    polygon.setStyle({

                        weight: 2.5,

                        color: "#0f172a",

                        fillOpacity: 0.8
                    });
                });

                // Fare mahalleden ayrıldığında
                polygon.on("mouseout", () => {

                    layer?.resetStyle(polygon);
                });
            }

        }).addTo(leafletMap);

        // İstenirse mahallelere yakınlaş.
        if (
            fit &&
            layer.getBounds().isValid()
        ) {

            leafletMap.fitBounds(
                layer.getBounds(),
                {
                    padding: [20, 20],
                    maxZoom: 13
                }
            );
        }
    }


    // ========================================
    // 9. İLÇE İSİMLERİNİ API'DEN AL
    // ========================================


    async function loadDistrictNames() {

        try {

            const response = await fetch(
                "/api/iller/c9f49f91-ec26-4570-9c23-b5a431fd12c6/ilceler"
            );

            if (!response.ok) {
                throw new Error(
                    `İlçeler API hatası: ${response.status}`
                );
            }

            const json = await response.json();

            if (!Array.isArray(json)) {
                throw new Error(
                    "İlçeler API yanıtı bir dizi değil."
                );
            }

            districtNames.clear();

            for (const ilce of json) {

                if (!ilce.id || !ilce.name) {
                    continue;
                }

                districtNames.set(
                    String(ilce.id).toLowerCase(),
                    ilce.name
                );
            }

            console.log(
                "Yüklenen ilçe isimleri:",
                districtNames.size
            );

            // Mahalle verileri daha önce geldiyse
            // ilçe listesini yeniden oluştur.
            if (data?.features) {

                fillDistricts(data.features);
            }

        } catch (error) {

            console.error(
                "İlçe isimleri yüklenemedi:",
                error
            );
        }
    }



    // ========================================
    // 10. İLÇE SELECT KUTUSUNU DOLDUR
    // ========================================

    function fillDistricts(features) {

        const select = $("performansIlceSelect");

        if (!select) {
            return;
        }

        const ids = [

            ...new Set(

                features
                    .map(feature =>
                        feature.properties?.ilceId
                    )
                    .filter(Boolean)
            )
        ];

        ids.sort((a, b) => {

            const nameA =
                districtNames.get(
                    String(a).toLowerCase()
                ) || a;

            const nameB =
                districtNames.get(
                    String(b).toLowerCase()
                ) || b;

            return nameA.localeCompare(
                nameB,
                "tr"
            );
        });

        select.replaceChildren(
            new Option("Tüm İlçeler", "")
        );

        for (const id of ids) {

            const name =
                districtNames.get(
                    String(id).toLowerCase()
                ) ||
                `İlçe (${String(id).slice(0, 8)}…)`;

            select.add(
                new Option(name, id)
            );
        }
    }


    // ========================================
    // 11. API'DEN GEOJSON VERİLERİNİ AL
    // ========================================

    async function load(fit = false) {

        const version = ++requestVersion;

        setStatus(
            "Mahalle performans verileri yükleniyor…"
        );

        try {

            const districtId = selectedDistrict();

            const url = districtId

                ? `${API}/geojson?ilceId=${encodeURIComponent(districtId)
                }`

                : `${API}/geojson`;

            const response = await fetch(url);

            if (!response.ok) {

                throw new Error(
                    `HTTP ${response.status}`
                );
            }

            const json = await response.json();

            if (
                json?.type !== "FeatureCollection" ||
                !Array.isArray(json.features)
            ) {

                throw new Error(
                    "Beklenmeyen GeoJSON yanıtı"
                );
            }

            // Eski API isteklerinin sonucunu yok say.
            if (version !== requestVersion) {
                return;
            }

            data = json;

            // Tüm ilçeler seçiliyse listeyi oluştur.
            if (!districtId) {

                fillDistricts(json.features);
            }

            draw(fit);

            setStatus(
                `${json.features.length} mahalle yüklendi.`
            );

        } catch (error) {

            if (version !== requestVersion) {
                return;
            }

            setStatus(
                `Veriler alınamadı: ${error.message}`,
                true
            );

            console.error(
                "İnternet Performansı:",
                error
            );
        }
    }


    // ========================================
    // 12. MODÜLÜ AÇ
    // ========================================

    async function show() {

        visible = true;

        // Event listener'ları sadece bir kez ekle.
        if (!initialized) {

            initialized = true;

            // İlçe değiştiğinde API'yi yeniden çağır.
            $("performansIlceSelect")
                ?.addEventListener(
                    "change",
                    () => load(true)
                );

            // Metrik değiştiğinde renkleri güncelle.
            $("performansMetrikSelect")
                ?.addEventListener(
                    "change",
                    () => draw(false)
                );

            // Katman açma / kapatma
            $("performansKatmanAktif")
                ?.addEventListener(
                    "change",
                    () => draw(false)
                );

            // Mahalle sınırlarına yakınlaşma
            $("performansHaritayaSigdir")
                ?.addEventListener(
                    "click",
                    () => {

                        if (
                            layer &&
                            layer.getBounds().isValid()
                        ) {

                            mapInstance()?.fitBounds(
                                layer.getBounds(),
                                {
                                    padding: [20, 20],
                                    maxZoom: 13
                                }
                            );
                        }
                    }
                );

            await loadDistrictNames();
        }

        // Veri önceden yüklendiyse yeniden kullan.
        if (data) {

            draw(false);

        } else {

            await load(false);
        }
    }


    // ========================================
    // 13. MODÜLÜ GİZLE
    // ========================================

    function hide() {

        visible = false;

        // Devam eden eski istekleri geçersiz kıl.
        requestVersion++;

        const leafletMap = mapInstance();

        if (layer && leafletMap) {

            leafletMap.removeLayer(layer);
        }

        layer = null;
    }


    // ========================================
    // 14. GLOBAL MODÜL API
    // ========================================

    window.WispInternetPerformansi = {

        show,

        hide,

        reload: () => load(false)
    };

})();
