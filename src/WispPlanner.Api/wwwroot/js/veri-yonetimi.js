
/* ============================================
   WISPPLANNER - VERİ YÖNETİMİ
   PostgreSQL / PostGIS Dashboard
============================================ */

(function () {
    "use strict";

    const API_URL = "/api/veri-yonetimi/ozet";

    const state = {
        data: null,
        schema: "all",
        search: "",
        selectedObject: null,
        distributionChart: null,
        sizeChart: null,
        loading: false
    };

    const numberFormat = new Intl.NumberFormat("tr-TR");

    const COLORS = [
        "#3b82f6",
        "#22c55e",
        "#f59e0b",
        "#a855f7",
        "#ec4899",
        "#06b6d4",
        "#94a3b8",
        "#f97316"
    ];

    function element(id) {
        return document.getElementById(id);
    }

    function formatNumber(value) {
        if (value === null || value === undefined) {
            return "—";
        }

        return numberFormat.format(value);
    }

    function formatBytes(bytes) {
        if (bytes === null || bytes === undefined) {
            return "—";
        }

        if (bytes === 0) return "0 B";

        const units = ["B", "KB", "MB", "GB", "TB"];

        const index = Math.min(
            Math.floor(Math.log(bytes) / Math.log(1024)),
            units.length - 1
        );

        return (
            (bytes / Math.pow(1024, index))
                .toLocaleString("tr-TR", {
                    maximumFractionDigits: 2
                })
            + " " + units[index]
        );
    }

    function formatDate(value) {
        if (!value) return "—";

        const date = new Date(value);

        if (Number.isNaN(date.getTime())) {
            return "—";
        }

        return date.toLocaleString("tr-TR", {
            day: "2-digit",
            month: "short",
            year: "numeric",
            hour: "2-digit",
            minute: "2-digit",
            timeZone: "Europe/Istanbul"
        });
    }

    function setText(id, value) {
        const target = element(id);

        if (target) {
            target.textContent = value;
        }
    }

    // ========================================
    // API
    // ========================================

    async function loadData() {
        if (state.loading) return;

        state.loading = true;
        setText("vyApiDurumu", "Yükleniyor...");

        try {
            const response = await fetch(API_URL, {
                method: "GET",
                headers: {
                    "Accept": "application/json"
                },
                cache: "no-store"
            });

            if (!response.ok) {
                throw new Error(
                    "HTTP " + response.status
                );
            }

            const data = await response.json();

            if (!Array.isArray(data.nesneler)) {
                throw new Error(
                    "API beklenen nesneler listesini döndürmedi."
                );
            }

            state.data = data;

            state.selectedObject = null;
            updateExportButton();

            const detailPanel = element("vyDetailPanel");

            if (detailPanel) {
                detailPanel.hidden = true;
            }


            renderStatistics();
            renderAll();

            setText("vyApiDurumu", "Bağlı");

            console.log(
                "Veri Yönetimi verileri yüklendi:",
                data
            );

        } catch (error) {
            console.error(
                "Veri Yönetimi API hatası:",
                error
            );

            setText("vyApiDurumu", "Bağlantı hatası");

            showTableMessage(
                "Veritabanı istatistikleri alınamadı."
            );
        } finally {
            state.loading = false;
        }
    }

    // ========================================
    // ÜST İSTATİSTİKLER
    // ========================================

    function renderStatistics() {
        if (!state.data) return;

        const data = state.data;

        setText(
            "vyToplamTablo",
            formatNumber(data.toplamTablo)
        );

        setText(
            "vyCografiTablo",
            formatNumber(data.cografiNesne)
        );

        setText(
            "vyVeritabaniBoyutu",
            formatBytes(data.toplamBoyutByte)
        );

        setText(
            "vyToplamKayit",
            formatNumber(data.toplamKayit)
        );

        const dates = data.nesneler
            .flatMap(item => [
                item.sonAnaliz,
                item.sonOtomatikAnaliz
            ])
            .filter(Boolean)
            .map(value => new Date(value))
            .filter(date => !Number.isNaN(date.getTime()));

        const latestDate = dates.length
            ? new Date(Math.max(
                ...dates.map(date => date.getTime())
            ))
            : null;

        setText(
            "vySonGuncelleme",
            latestDate ? formatDate(latestDate) : "—"
        );
    }

    // ========================================
    // FİLTRELEME
    // ========================================

    function getFilteredObjects() {
        if (!state.data) return [];

        return state.data.nesneler.filter(item => {
            const schemaMatches =
                state.schema === "all" ||
                item.semaAdi === state.schema;

            const query = state.search
                .toLocaleLowerCase("tr-TR");

            const name = (
                item.semaAdi + "." + item.nesneAdi
            ).toLocaleLowerCase("tr-TR");

            return schemaMatches && name.includes(query);
        });
    }

    function renderAll() {
        const objects = getFilteredObjects();

        renderTable(objects);
        renderDistributionChart(objects);
        renderSizeChart(objects);
    }

    // ========================================
    // TABLO
    // ========================================

    function showTableMessage(message) {
        const tbody = element("vyTabloGovdesi");

        if (!tbody) return;

        tbody.replaceChildren();

        const row = document.createElement("tr");
        const cell = document.createElement("td");

        cell.colSpan = 10;
        cell.textContent = message;

        row.appendChild(cell);
        tbody.appendChild(row);
    }

    function createCell(value) {
        const cell = document.createElement("td");

        cell.textContent = value ?? "—";

        return cell;
    }

    function renderTable(objects) {
        const tbody = element("vyTabloGovdesi");

        if (!tbody) return;

        tbody.replaceChildren();

        if (objects.length === 0) {
            showTableMessage("Eşleşen veri nesnesi bulunamadı.");
            return;
        }

        const fragment = document.createDocumentFragment();

        for (const item of objects) {
            const row = document.createElement("tr");

            row.appendChild(createCell(item.semaAdi));
            row.appendChild(createCell(item.nesneAdi));
            row.appendChild(createCell(item.nesneTuru));

            const countText =
                item.kayitSayisi === null
                    ? "—"
                    : "≈ " + formatNumber(item.kayitSayisi);

            row.appendChild(createCell(countText));

            row.appendChild(
                createCell(formatBytes(item.boyutByte))
            );

            let spatialType = "—";

            if (item.geometriVar) {
                spatialType =
                    item.geometriTurleri || "Geometri";
            } else if (
                item.semaAdi === "terrain" &&
                ["dsm_antalya", "dtm_antalya"]
                    .includes(item.nesneAdi)
            ) {
                // Geçici etiket: Raster metadata
                // endpoint'i ile doğrulanacak.
                spatialType = "Raster (kontrol edilecek)";
            }

            row.appendChild(createCell(spatialType));

            row.appendChild(
                createCell(item.sridListesi || "—")
            );

            row.appendChild(
                createCell(formatNumber(item.sutunSayisi))
            );

            row.appendChild(
                createCell(formatNumber(item.indeksSayisi))
            );

            const actionCell = document.createElement("td");

            const detailButton =
                document.createElement("button");

            detailButton.type = "button";
            detailButton.className = "vy-detail-btn";
            detailButton.textContent = "Detay";

            detailButton.addEventListener("click", () => {
                showDetails(item);
            });

            actionCell.appendChild(detailButton);
            row.appendChild(actionCell);

            fragment.appendChild(row);
        }

        tbody.appendChild(fragment);
    }

    // ========================================
    // DETAY PANELİ
    // ========================================

    function showDetails(item) {

        state.selectedObject = item;
        updateExportButton();

        const panel = element("vyDetailPanel");

        if (!panel) return;

        const fields = [
            ["Şema", item.semaAdi],
            ["Nesne", item.nesneAdi],
            ["Tür", item.nesneTuru],
            ["Tahmini kayıt", formatNumber(item.kayitSayisi)],
            ["Toplam boyut", formatBytes(item.boyutByte)],
            ["Ana ilişki boyutu", formatBytes(item.tabloBoyutByte)],
            ["İndeks boyutu", formatBytes(item.indeksBoyutByte)],
            ["Sütun sayısı", formatNumber(item.sutunSayisi)],
            ["İndeks sayısı", formatNumber(item.indeksSayisi)],
            ["Geometri türü", item.geometriTurleri],
            ["SRID", item.sridListesi],
            ["Son manuel analiz", formatDate(item.sonAnaliz)],
            ["Son otomatik analiz", formatDate(item.sonOtomatikAnaliz)],
            ["Son manuel VACUUM", formatDate(item.sonVacuum)],
            ["Son otomatik VACUUM", formatDate(item.sonOtomatikVacuum)],
            ["İstatistiksel ekleme", formatNumber(item.istatistikselEkleme)],
            ["İstatistiksel güncelleme", formatNumber(item.istatistikselGuncelleme)],
            ["İstatistiksel silme", formatNumber(item.istatistikselSilme)],
            ["Materialized view dolu",
                item.materializedDolu === null
                    ? "Uygulanamaz"
                    : item.materializedDolu ? "Evet" : "Hayır"]
        ];

        panel.replaceChildren();

        const title = document.createElement("h3");
        title.textContent =
            item.semaAdi + "." + item.nesneAdi;

        panel.appendChild(title);

        for (const [label, value] of fields) {
            const row = document.createElement("div");
            row.className = "vy-detail-row";

            const labelElement = document.createElement("span");
            labelElement.textContent = label;

            const valueElement = document.createElement("strong");
            valueElement.textContent = value ?? "—";

            row.append(labelElement, valueElement);
            panel.appendChild(row);
        }

        panel.hidden = false;
    }

    // ========================================
    // GRAFİKLER
    // ========================================

    function renderDistributionChart(objects) {
        const canvas = element("vyDagilimGrafigi");

        if (!canvas || typeof Chart === "undefined") {
            return;
        }

        if (state.distributionChart) {
            state.distributionChart.destroy();
        }

        const rows = objects.filter(
            item => item.nesneKodu === "r" &&
                item.kayitSayisi !== null &&
                item.kayitSayisi > 0
        );

        state.distributionChart = new Chart(canvas, {
            type: "doughnut",
            data: {
                labels: rows.map(
                    item => item.semaAdi + "." + item.nesneAdi
                ),
                datasets: [{
                    data: rows.map(item => item.kayitSayisi),
                    backgroundColor: rows.map(
                        (_, index) => COLORS[index % COLORS.length]
                    ),
                    borderWidth: 0,
                    hoverOffset: 8
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                cutout: "68%",
                plugins: {
                    legend: {
                        position: "right",
                        labels: {
                            color: "#dbeafe",
                            boxWidth: 12,
                            font: { size: 11 }
                        }
                    },
                    tooltip: {
                        callbacks: {
                            label(context) {
                                return (
                                    " ≈ " +
                                    formatNumber(context.parsed) +
                                    " kayıt"
                                );
                            }
                        }
                    }
                }
            }
        });
    }

    function renderSizeChart(objects) {
        const canvas = element("vyBoyutGrafigi");

        if (!canvas || typeof Chart === "undefined") {
            return;
        }

        if (state.sizeChart) {
            state.sizeChart.destroy();
        }

        const rows = [...objects]
            .filter(item => item.boyutByte > 0)
            .sort((a, b) => b.boyutByte - a.boyutByte)
            .slice(0, 10);

        state.sizeChart = new Chart(canvas, {
            type: "bar",
            data: {
                labels: rows.map(
                    item => item.semaAdi + "." + item.nesneAdi
                ),
                datasets: [{
                    label: "Disk Kullanımı (MiB)",
                    data: rows.map(
                        item => item.boyutByte / 1048576
                    ),
                    backgroundColor: rows.map(
                        (_, index) => COLORS[index % COLORS.length]
                    ),
                    borderRadius: 5
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: {
                        display: false
                    },
                    tooltip: {
                        callbacks: {
                            label(context) {
                                return formatBytes(
                                    context.parsed.y * 1048576
                                );
                            }
                        }
                    }
                },
                scales: {
                    x: {
                        ticks: {
                            color: "#cbd5e1",
                            maxRotation: 45,
                            minRotation: 0
                        },
                        grid: { display: false }
                    },
                    y: {
                        beginAtZero: true,
                        ticks: {
                            color: "#cbd5e1"
                        },
                        grid: {
                            color: "#253e60"
                        }
                    }
                }
            }
        });
    }

    // ========================================
    // OLAYLAR
    // ========================================


    function updateExportButton() {
        const button = element("vyGeojsonExport");

        if (!button) return;

        const item = state.selectedObject;

        // Yalnızca geometry içeren nesneler
        // GeoJSON olarak dışa aktarılabilir.
        const canExport =
            item !== null &&
            item.geometriVar === true;

        button.disabled = !canExport;

        button.title = canExport
            ? `${item.semaAdi}.${item.nesneAdi} dışa aktar`
            : "GeoJSON için geometri içeren bir tablo seçin.";
    }

    function exportGeoJson() {
        const item = state.selectedObject;

        if (!item || !item.geometriVar) {
            alert(
                "Önce geometri içeren bir tablo seçmelisiniz."
            );
            return;
        }

        const params = new URLSearchParams({
            schema: item.semaAdi,
            table: item.nesneAdi
        });

        const url =
            "/api/veri-yonetimi/geojson?" +
            params.toString();

        // Tarayıcının dosya indirme mekanizmasını kullan.
        const link = document.createElement("a");

        link.href = url;
        link.download =
            `${item.semaAdi}_${item.nesneAdi}.geojson`;

        document.body.appendChild(link);
        link.click();
        link.remove();
    }



    function initialize() {
        const searchInput = element("vyTabloAra");

        if (searchInput) {
            searchInput.addEventListener("input", event => {
                state.search = event.target.value;
                renderAll();
            });
        }

        document.querySelectorAll(".vy-schema-btn")
            .forEach(button => {
                button.addEventListener("click", () => {
                    state.schema = button.dataset.schema;

                    document.querySelectorAll(".vy-schema-btn")
                        .forEach(btn => {
                            btn.classList.toggle(
                                "active",
                                btn === button
                            );
                        });

                    renderAll();
                });
            });

        const exportButton = element("vyGeojsonExport");

        if (exportButton) {
            exportButton.addEventListener(
                "click",
                exportGeoJson
            );

            updateExportButton();
        }

        // Dashboard başlangıçta gizli olabilir.
        // API çağrısını modül açıldığında yapacağız.
    }

    // ========================================
    // DIŞA AÇILAN MODÜL API'Sİ
    // ========================================

    window.WispVeriYonetimi = {
        show: async function () {
            await loadData();

            requestAnimationFrame(() => {
                state.distributionChart?.resize();
                state.sizeChart?.resize();
            });
        },

        refresh: loadData
    };

    if (document.readyState === "loading") {
        document.addEventListener(
            "DOMContentLoaded",
            initialize
        );
    } else {
        initialize();
    }

})();
