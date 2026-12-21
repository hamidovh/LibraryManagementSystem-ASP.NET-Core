/* ~/wwwroot/Index/JS/Sidebar.js: */
/* Bu Sidebar.js faylının istifadə olunduğu səhifə: HomeIndex.cshtml. */

// Səhifədəki bütün axtarış xanaları (kateqoriya və müəllif sidebar-ları üçün ayrı-ayrı iki xana var) seçilir:
const sidebarSearchInputs = document.querySelectorAll(`.sidebar-search-input`);

// forEach() siyahıdakı hər xana üçün içindəki funksiyanı bir dəfə işlədir (input həmin anki xanadır), nəticədə hər iki xana eyni qaydada işləyir.
sidebarSearchInputs.forEach((input) => {
    // `input` hadisəsi xanaya hər hərf yazılanda və ya silinəndə baş verir:
    input.addEventListener(`input`, () => {
        // input.value xanaya yazılmış mətndir. trim() mətnin əvvəlindəki və sonundakı boşluqları silir. toLocaleLowerCase(`az`) bütün hərfləri Azərbaycan əlifbası ilə kiçik hərfə çevirir. Axtarış böyük və kiçik hərfə fərq qoymasın deyə həm yazılan mətn, həm də siyahıdakı mətnlər kiçik hərfə çevrilərək müqayisə olunurlar:
        const searchText = input.value.trim().toLocaleLowerCase(`az`);
        // closest(`.sidebar`) yazılan xananın aid olduğu ən yaxın sidebar blokunu tapır, ona görə kateqoriya xanasına yazanda yalnız kateqoriya siyahısı, müəllif xanasına yazanda yalnız müəllif siyahısı filtlənir. Sonra həmin blokun içindəki bütün siyahı sətirləri seçilir:
        const items = input.closest(`.sidebar`).querySelectorAll(`.sidebar-list-item`);

        items.forEach((item) => {
            // textContent elementin içindəki mətndir (məsələn kateqoriyanın adı):
            const itemText = item.textContent.trim().toLocaleLowerCase(`az`);
            // includes() sətir mətni axtarılan mətni ehtiva edirsə true qaytarır. hidden true olan element gizlədilir, ona görə axtarılan mətni ehtiva etməyən sətirlər gizlənir (! "deyilsə" deməkdir). Xana boşdursa includes() həmişə true qaytarır və bütün sətirlər görünür:
            item.hidden = !itemText.includes(searchText);
        });
    });
});
