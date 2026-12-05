/* ~/wwwroot/Index/JS/Sidebar.js: */
/* Bu Sidebar.js faylının istifadə olunduğu səhifə: HomeIndex.cshtml. */

const sidebarSearchInputs = document.querySelectorAll(`.sidebar-search-input`);

sidebarSearchInputs.forEach((input) => {
    input.addEventListener(`input`, () => {
        const searchText = input.value.trim().toLocaleLowerCase(`az`);
        const items = input.closest(`.sidebar`).querySelectorAll(`.sidebar-list-item`);

        items.forEach((item) => {
            const itemText = item.textContent.trim().toLocaleLowerCase(`az`);
            item.hidden = !itemText.includes(searchText);
        });
    });
});
