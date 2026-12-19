
const map = L.map("map").setView(
    [36.8969, 30.7133],
    10
);

/* ==========================================
   WISPPLANNER - HARİTA KATMANLARI
   OpenStreetMap + Esri World Imagery
========================================== */

// 1. OpenStreetMap standart katmanı
const osmLayer = L.tileLayer(
    "https://tile.openstreetmap.org/{z}/{x}/{y}.png",
    {
        attribution:
            '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors',

        maxZoom: 19
    }
);

// 2. Esri World Imagery uydu katmanı
const esriLayer = L.tileLayer(
    "https://server.arcgisonline.com/ArcGIS/rest/services/World_Imagery/MapServer/tile/{z}/{y}/{x}",
    {
        attribution:
            "Tiles &copy; Esri — Source: Esri, Maxar, Earthstar Geographics, and the GIS User Community",

        maxZoom: 19
    }
);

/* ==========================================
   VARSAYILAN HARİTA: ESRI UYDU
========================================== */

// Her sayfa açılışında Esri Uydu gösterilir.
// Önceki harita seçimleri hatırlanmaz.
esriLayer.addTo(map);

/* ==========================================
   HARİTA KATMAN SEÇİCİ
========================================== */

const baseMaps = {
    "Esri Uydu": esriLayer,
    "OpenStreetMap": osmLayer
};

L.control.layers(
    baseMaps,
    null,
    {
        position: "topright",
        collapsed: false
    }
).addTo(map);

/* ==========================================
   GEOMETRİ KATMANI
========================================== */

const geometryLayer = L.featureGroup().addTo(map);

/* ==========================================
   GEOMETRİ GÖSTERME FONKSİYONU
========================================== */

function showGeometry(geometry) {

    // Önceki geometrileri temizle
    geometryLayer.clearLayers();

    if (!geometry) return;

    // GeoJSON geometrisini oluştur
    const layer = L.geoJSON(geometry, {
        style: {
            color: "#2563eb",
            weight: 3,
            fillColor: "#60a5fa",
            fillOpacity: 0.2
        },


        pointToLayer: (feature, latlng) => {
            return L.marker(latlng, {
                icon: L.icon({
                    iconUrl: "https://unpkg.com/leaflet@1.9.4/dist/images/marker-icon.png",
                    iconRetinaUrl: "https://unpkg.com/leaflet@1.9.4/dist/images/marker-icon-2x.png",
                    shadowUrl: "https://unpkg.com/leaflet@1.9.4/dist/images/marker-shadow.png",

                    iconSize: [25, 41],
                    iconAnchor: [12, 41],
                    popupAnchor: [1, -34],
                    shadowSize: [41, 41]
                })
            });
        }

    });

    // Geometriyi haritaya ekle
    geometryLayer.addLayer(layer);

    // Geometrinin sınırlarını hesapla
    const bounds = geometryLayer.getBounds();

    if (bounds.isValid()) {
        map.fitBounds(bounds, {
            padding: [30, 30],
            maxZoom: 17
        });
    }
}
