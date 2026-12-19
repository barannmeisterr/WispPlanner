
/*
 * WispPlanner - Ana Uygulama Yönetimi
 *
 * Modüller:
 * - Adres Arama
 * - POP Keşfi
 * - POP Site Analizi
 * - Diğer modüller
 */

// ========================================
// 1. HTML ELEMENTLERİ
// ========================================

const navigationItems =
    document.querySelectorAll(".nav-item");

const workspace =
    document.querySelector(".workspace");

const adresPanel =
    document.getElementById("module-adres");

const placeholderPanel =
    document.getElementById("module-placeholder");

const placeholderTitle =
    document.getElementById("placeholder-title");

const activeModuleTitle =
    document.getElementById("active-module-title");

const resetMapBtn =
    document.getElementById("resetMapBtn");

const coordinatesElement =
    document.getElementById("coordinates");

// Mevcut Leaflet haritasının çalışma alanı
const defaultMapWorkspace =
    document.getElementById("defaultMapWorkspace");

// POP Keşfi çalışma alanı
const popWorkspace =
    document.getElementById("popWorkspace");

const internetPerformansiPanel =
    document.getElementById("module-internet-performansi");

const veriYonetimiWorkspace =
    document.getElementById("veriYonetimiWorkspace");

// ========================================
// YENİ: POP SITE ANALİZİ ÇALIŞMA ALANI
// ========================================

const popSiteWorkspace =
    document.getElementById("popSiteWorkspace");

const hakkindaWorkspace =
    document.getElementById("hakkindaWorkspace");



// ========================================
// 2. MODÜL GEÇİŞ FONKSİYONU
// ========================================

function openModule(module, title) {


    // ========================================
    // HAKKINDA
    // ========================================

    if (module === "hakkinda") {

        workspace.classList.add("pop-mode");

        // Harita ve diğer modülleri gizle
        defaultMapWorkspace.hidden = true;
        popWorkspace.hidden = true;

        if (popSiteWorkspace) {
            popSiteWorkspace.hidden = true;
        }

        if (veriYonetimiWorkspace) {
            veriYonetimiWorkspace.hidden = true;
        }

        // Hakkında sayfasını aç
        hakkindaWorkspace.hidden = false;

        return;
    }

    // Başka modüle geçildiğinde Hakkında'yı gizle
    if (hakkindaWorkspace) {
        hakkindaWorkspace.hidden = true;
    }





    // ========================================
    // VERİ YÖNETİMİ
    // ========================================

    if (module === "veri-yonetimi") {

        workspace.classList.add("pop-mode");

        // Diğer çalışma alanlarını gizle
        defaultMapWorkspace.hidden = true;
        popWorkspace.hidden = true;

        if (popSiteWorkspace) {
            popSiteWorkspace.hidden = true;
        }

        // Veri Yönetimi dashboard'unu aç
        veriYonetimiWorkspace.hidden = false;

        // PostgreSQL verilerini yükle
        if (
            window.WispVeriYonetimi &&
            typeof window.WispVeriYonetimi.show === "function"
        ) {
            window.WispVeriYonetimi.show();
        }

        return;
    }

    // Diğer modüllere geçerken dashboard'u gizle
    if (veriYonetimiWorkspace) {
        veriYonetimiWorkspace.hidden = true;
    }



    if (module !== "internet-performansi") {
        window.WispInternetPerformansi?.hide();
        internetPerformansiPanel?.classList.remove("active");
    }


    // ------------------------------------
    // POP KEŞFİ
    // ------------------------------------

    if (module === "pop") {

        // POP ekranına özel CSS düzeni
        workspace.classList.add("pop-mode");

        // Mevcut adres haritasını gizle
        defaultMapWorkspace.hidden = true;

        // YENİ: POP Site Analizi ekranını gizle
        if (popSiteWorkspace) {
            popSiteWorkspace.hidden = true;
        }

        // POP analiz ekranını göster
        popWorkspace.hidden = false;

        // POP modülünü başlat
        if (window.WispPop &&
            typeof window.WispPop.show === "function") {

            window.WispPop.show();

        } else {

            console.error(
                "POP modülü yüklenemedi. " +
                "wwwroot/js/pop.js dosyasını kontrol et."
            );
        }

        return;
    }

    // ====================================
    // YENİ: POP SITE ANALİZİ
    // ====================================

    if (module === "kapsama") {

        // POP ekranına benzer geniş çalışma alanı
        workspace.classList.add("pop-mode");

        // Adres arama haritasını gizle
        defaultMapWorkspace.hidden = true;

        // POP Keşfi ekranını gizle
        popWorkspace.hidden = true;

        // POP Site Analizi ekranını göster
        if (popSiteWorkspace) {

            popSiteWorkspace.hidden = false;

            // POP Site Analizi modülünü başlat
            if (window.WispPopSite &&
                typeof window.WispPopSite.show === "function") {

                window.WispPopSite.show();

            } else {

                console.error(
                    "POP Site Analizi modülü yüklenemedi. " +
                    "wwwroot/js/pop-site-analysis.js " +
                    "dosyasını kontrol et."
                );
            }

        } else {

            console.error(
                "popSiteWorkspace HTML elementi bulunamadı."
            );
        }

        return;
    }

    // ------------------------------------
    // NORMAL MODÜLLER
    // ------------------------------------

    // POP modundan çık
    workspace.classList.remove("pop-mode");

    // POP ekranını gizle
    popWorkspace.hidden = true;

    // YENİ: POP Site Analizi ekranını gizle
    if (popSiteWorkspace) {
        popSiteWorkspace.hidden = true;
    }

    // Mevcut Leaflet haritasını göster
    defaultMapWorkspace.hidden = false;

    // Harita üzerindeki modül başlığını değiştir
    activeModuleTitle.textContent = title;

    // ------------------------------------
    // ADRES ARAMA
    // ------------------------------------


    if (module === "adres") {

        adresPanel.classList.add("active");
        placeholderPanel.classList.remove("active");

        internetPerformansiPanel?.classList.remove("active");

        // İnternet performansı katmanını gizle
        window.WispInternetPerformansi?.hide();

    }
    else if (module === "internet-performansi") {

        adresPanel.classList.remove("active");
        placeholderPanel.classList.remove("active");

        internetPerformansiPanel?.classList.add("active");

        // İnternet performansı modülünü başlat
        if (window.WispInternetPerformansi) {

            window.WispInternetPerformansi.show();

        } else {

            console.error(
                "İnternet Performansı modülü yüklenemedi."
            );
        }
    }
    else {

        adresPanel.classList.remove("active");
        placeholderPanel.classList.add("active");

        internetPerformansiPanel?.classList.remove("active");

        placeholderTitle.textContent = title;

        window.WispInternetPerformansi?.hide();
    }


    // Leaflet harita boyutunu yeniden hesapla
    requestAnimationFrame(() => {

        if (typeof map !== "undefined") {

            map.invalidateSize();
        }
    });
}


// ========================================
// 3. SOL MENÜ OLAYLARI
// ========================================

navigationItems.forEach(item => {

    item.addEventListener("click", () => {

        // Önceki aktif menüyü kaldır
        navigationItems.forEach(nav => {

            nav.classList.remove("active");
        });

        // Yeni menüyü aktif yap
        item.classList.add("active");

        const module = item.dataset.module;

        const title = item.textContent.trim();

        // İlgili modülü aç
        openModule(module, title);
    });
});


// ========================================
// 4. HARİTAYI SIFIRLA
// ========================================

resetMapBtn.addEventListener("click", () => {

    // Önceki geometrileri temizle
    geometryLayer.clearLayers();

    // Antalya başlangıç konumu
    map.setView(
        [36.8969, 30.7133],
        10
    );
});


// ========================================
// 5. FARE KOORDİNATLARI
// ========================================

map.on("mousemove", event => {

    const lat =
        event.latlng.lat.toFixed(6);

    const lng =
        event.latlng.lng.toFixed(6);

    coordinatesElement.textContent =
        `Enlem: ${lat} | Boylam: ${lng}`;
});
