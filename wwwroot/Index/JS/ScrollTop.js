/* ~/wwwroot/Index/JS/ScrollTop.js: */
/* Bu ScrollTop.js faylının istifadə olunduğu səhifələr: _Layout.cshtml. */

const scrollTopBtn = document.getElementById(`scrollTopBtn`);

// Səhifə 30 pikseldən çox aşağı düşəndə düyməni göstərir, ən yuxarıda olanda gizlədir:
const toggleScrollTopBtn = () => {
    const scrolled = document.body.scrollTop > 30 || document.documentElement.scrollTop > 30;
    scrollTopBtn.classList.toggle(`visible`, scrolled);
};

window.addEventListener(`scroll`, toggleScrollTopBtn);

// Səhifə yenilənəndə brauzer əvvəlki scroll mövqeyini bərpa edə bilər, ona görə ilk yüklənmədə də yoxlanılır:
toggleScrollTopBtn();

// Klik zamanı səhifənin başına səlis şəkildə qayıdır:
scrollTopBtn.addEventListener(`click`, () => {
    window.scrollTo({
        top: 0,
        behavior: `smooth`
    });
});
