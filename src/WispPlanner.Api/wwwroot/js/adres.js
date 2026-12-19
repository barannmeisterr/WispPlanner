
const ilSelect = document.getElementById("ilSelect");
const ilceSelect = document.getElementById("ilceSelect");
const mahalleSelect = document.getElementById("mahalleSelect");
const yolSelect = document.getElementById("yolSelect");
const binaSelect = document.getElementById("binaSelect");
const statusElement = document.getElementById("status");

const selects = [
    ilSelect,
    ilceSelect,
    mahalleSelect,
    yolSelect,
    binaSelect
];

const records = new Map();
let requestVersion = 0;

function setStatus(message) {
    statusElement.textContent = message;
}

function resetSelect(select, placeholder) {
    select.replaceChildren(new Option(placeholder, ""));
    select.disabled = true;
    records.delete(select.id);
}

function resetAfter(index) {
    const placeholders = [
        "İl seçiniz",
        "İlçe seçiniz",
        "Mahalle seçiniz",
        "Yol seçiniz",
        "Bina seçiniz"
    ];

    for (let i = index + 1; i < selects.length; i++) {
        resetSelect(selects[i], placeholders[i]);
    }
}

async function getData(url) {
    const response = await fetch(url);

    if (!response.ok) {
        throw new Error(
            `API hatası: ${response.status}`
        );
    }

    return await response.json();
}

function populateSelect(select, data) {
    const recordMap = new Map();

    for (const item of data) {
        const option = new Option(
            item.name || item.id,
            item.id
        );

        select.add(option);
        recordMap.set(item.id, item);
    }

    records.set(select.id, recordMap);
    select.disabled = false;
}

function getSelectedRecord(select) {
    return records.get(select.id)?.get(select.value);
}

/* ==========================================
   BİNA KOORDİNATLARINI HESAPLA
========================================== */

function getCoordinates(geometry) {

    if (!geometry) {
        return null;
    }

    try {

        // GeoJSON Feature gelirse geometry kısmını al.
        const geo = geometry.type === "Feature"
            ? geometry.geometry
            : geometry;

        if (!geo) {
            return null;
        }

        // Point geometrisi:
        // GeoJSON sırası [boylam, enlem]
        if (geo.type === "Point") {

            const [longitude, latitude] =
                geo.coordinates;

            if (
                Number.isFinite(longitude) &&
                Number.isFinite(latitude)
            ) {
                return {
                    latitude,
                    longitude
                };
            }
        }

        // Polygon veya MultiPolygon gibi geometrilerde
        // temsili merkez noktası hesapla.
        const layer = L.geoJSON(geo);

        const bounds = layer.getBounds();

        if (bounds.isValid()) {

            const center = bounds.getCenter();

            return {
                latitude: center.lat,
                longitude: center.lng
            };
        }

        return null;

    } catch (error) {

        console.error(
            "Koordinat hesaplama hatası:",
            error
        );

        return null;
    }
}


/* ==========================================
   SAYISAL DEĞER BİÇİMLENDİRME
========================================== */

function formatHeight(value) {

    if (
        value === null ||
        value === undefined ||
        !Number.isFinite(Number(value))
    ) {
        return "-";
    }

    return Number(value).toFixed(2);
}

async function loadChildren(
    url,
    select,
    placeholder,
    version
) {
    try {
        setStatus("Veriler yükleniyor...");

        const data = await getData(url);

        if (version !== requestVersion) return;

        resetSelect(select, placeholder);
        populateSelect(select, data);

        setStatus(`${data.length} kayıt getirildi.`);
    } catch (error) {
        if (version !== requestVersion) return;

        console.error(error);
        setStatus(`Hata: ${error.message}`);
    }
}

async function loadPaginatedChildren(
    baseUrl,
    select,
    placeholder,
    version,
    pageSize = 500
) {
    try {

        const allData = [];
        let page = 1;

        setStatus("Binalar yükleniyor...");

        while (true) {

            // Kullanıcı başka bir yol veya mahalle seçtiyse dur.
            if (version !== requestVersion) return;

            const url =
                `${baseUrl}?page=${page}&pageSize=${pageSize}`;

            const data = await getData(url);

            // API isteği sırasında seçim değişmiş olabilir.
            if (version !== requestVersion) return;

            // API yanıtının geçerliliğini kontrol et.
            if (!Array.isArray(data)) {
                throw new Error("Geçersiz API yanıtı.");
            }

            // Gelen kayıtları ana diziye ekle.
            for (const item of data) {
                allData.push(item);
            }

            setStatus(
                `${allData.length} bina yükleniyor...`
            );

            // Son sayfaya ulaşıldı mı?
            if (data.length < pageSize) {
                break;
            }

            page++;
        }

        if (version !== requestVersion) return;

        resetSelect(select, placeholder);

        populateSelect(select, allData);

        setStatus(
            `${allData.length} bina getirildi.`
        );

    } catch (error) {

        if (version !== requestVersion) return;

        console.error(error);

        setStatus(`Hata: ${error.message}`);
    }
}

ilSelect.addEventListener("change", async () => {
    const version = ++requestVersion;
    resetAfter(0);

    const selected = getSelectedRecord(ilSelect);
    showGeometry(selected?.geometry);

    if (!selected) return;

    await loadChildren(
        `/api/iller/${selected.id}/ilceler`,
        ilceSelect,
        "İlçe seçiniz",
        version
    );
});

ilceSelect.addEventListener("change", async () => {
    const version = ++requestVersion;
    resetAfter(1);

    const selected = getSelectedRecord(ilceSelect);
    showGeometry(selected?.geometry);

    if (!selected) return;

    await loadChildren(
        `/api/ilceler/${selected.id}/mahalleler`,
        mahalleSelect,
        "Mahalle seçiniz",
        version
    );
});

mahalleSelect.addEventListener("change", async () => {
    const version = ++requestVersion;
    resetAfter(2);

    const selected = getSelectedRecord(mahalleSelect);
    showGeometry(selected?.geometry);

    if (!selected) return;

    await loadChildren(
        `/api/mahalleler/${selected.id}/yollar`,
        yolSelect,
        "Yol seçiniz",
        version
    );
});

yolSelect.addEventListener("change", async () => {

    const version = ++requestVersion;

    resetAfter(3);

    const selected = getSelectedRecord(yolSelect);

    showGeometry(selected?.geometry);

    if (!selected) {
        setStatus("Yol seçiniz.");
        return;
    }

    await loadPaginatedChildren(
        `/api/mahalleler/${selected.mahalleId}/yollar/${selected.id}/binalar`,
        binaSelect,
        "Bina seçiniz",
        version,
        500
    );
});


/* ==========================================
   BİNA SEÇİMİ
========================================== */

binaSelect.addEventListener("change", () => {

    const selected = getSelectedRecord(binaSelect);

    // Seçilen binayı haritada göster.
    showGeometry(selected?.geometry);

    if (!selected) {

        setStatus("Bina seçiniz.");
        return;
    }

    // Binanın koordinatlarını hesapla.
    const coordinates =
        getCoordinates(selected.geometry);

    const latitude = coordinates
        ? coordinates.latitude.toFixed(6)
        : "-";

    const longitude = coordinates
        ? coordinates.longitude.toFixed(6)
        : "-";

    // Yükseklik bilgileri
    const dsm =
        formatHeight(selected.dsmYukseklikGem15Dsmp95);

    const dtm =
        formatHeight(selected.dtmYukseklikGem15Dtm);

    const buildingHeight =
        formatHeight(
            selected.tahminiBinaYuksekligi
        );

    // Adres Bilgileri kartını oluştur.
    statusElement.replaceChildren();


    const information = [

        ["Enlem", `${latitude}°`],

        ["Boylam", `${longitude}°`],

        ["DSM yüksekliği", `${dsm} m`],

        ["DTM yüksekliği", `${dtm} m`],

        [
            "Tahmini bina yüksekliği",
            `${buildingHeight} m`
        ],

        [
            "Koordinat",
            `${latitude}, ${longitude}`
        ]

    ];



    for (const [label, value] of information) {

        const row = document.createElement("div");
        row.className = "adres-info-row";

        const labelElement = document.createElement("span");
        labelElement.textContent = label;

        const valueElement = document.createElement("strong");
        valueElement.textContent = value;

        row.append(labelElement, valueElement);

        // Yalnızca Koordinat satırına kopyalama butonu ekle.
        if (label === "Koordinat") {

            const copyButton = document.createElement("button");

            copyButton.type = "button";
            copyButton.className = "adres-copy-btn";
            copyButton.textContent = "Kopyala";
            copyButton.title = "Koordinatları panoya kopyala";

            copyButton.addEventListener("click", async () => {

                try {

                    await navigator.clipboard.writeText(value);

                    copyButton.textContent = "Kopyalandı ✓";

                } catch (error) {

                    console.error(
                        "Koordinatlar kopyalanamadı:",
                        error
                    );

                    copyButton.textContent = "Kopyalanamadı";
                }
            });

            row.appendChild(copyButton);
        }

        statusElement.appendChild(row);
    }

});


async function initialize() {
    const version = ++requestVersion;

    await loadChildren(
        "/api/iller",
        ilSelect,
        "İl seçiniz",
        version
    );
}

initialize();
