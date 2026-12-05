/* ~/wwwroot/Index/JS/Search.js: */
/* Search.js-in istifadə olunduğu səhifələr: _Layout.cshtml, _AdminLayout.cshtml. */

const searchForm = document.querySelector(`.search-area`);
const searchInput = document.querySelector(`.searchInput`);
let searchTimer;

// Səhifə axtarışdan sonra yenilənəndə kursor yazının sonunda qalır:
if (new URLSearchParams(location.search).has(`search`)) {
    searchInput.focus();
    searchInput.setSelectionRange(searchInput.value.length, searchInput.value.length);
}

// Yazmağı dayandırandan 0.5 saniyə sonra axtarış göndərilir:
searchInput.addEventListener(`input`, () => {
    clearTimeout(searchTimer);
    searchTimer = setTimeout(() => searchForm.submit(), 500);
});
