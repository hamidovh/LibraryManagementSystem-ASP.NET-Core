/* ~/wwwroot/Index/JS/Theme.js */
/* Bu Theme.js faylının istifadə olunduğu səhifələr: _Layout.cshtml, _AdminLayout.cshtml. */

const darklightBtn = document.querySelector(`.dark-light`);

// Yadda saxlanılmış temanı səhifəyə və button ikonuna tətbiq edir (heç nə saxlanılmayıbsa default qara temadır):
const applyTheme = () => {
    const isLight = localStorage.getItem(`theme`) === `light`;

    document.documentElement.classList.toggle(`light-theme`, isLight);
    darklightBtn.innerHTML = isLight
        ? `<i class="fa-solid fa-moon"></i>`
        : `<i class="fa-solid fa-sun"></i>`;
};

darklightBtn.addEventListener(`click`, () => {
    const isLight = document.documentElement.classList.contains(`light-theme`);

    localStorage.setItem(`theme`, isLight ? `dark` : `light`);
    applyTheme();
});

// pageshow səhifə ilk açılanda və brauzerin "geri" düyməsi ilə qayıdanda işləyir:
window.addEventListener(`pageshow`, applyTheme);
