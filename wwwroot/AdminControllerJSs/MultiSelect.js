/* ~/wwwroot/AdminControllerJSs/MultiSelect.js: */
/* Bu MultiSelect.js faylının istifadə olunduğu səhifələr: BookIndex.cshtml, BookCreate.cshtml, BookEdit.cshtml, BorrowCreate.cshtml, FineCreate.cshtml. */
/* Bu MultiSelect.js faylındakı classlara Filter.css faylında CSS verilib. */
/* Rejimlər: <select multiple> - çoxlu seçim; <select> (multiple YOXDUR) - tək seçim (seçiləndə dropdown bağlanır, value-su "" və ya "0" olan option placeholder sayılır və siyahıda göstərilmir). */

document.addEventListener(`DOMContentLoaded`, () => {
    const selects = document.querySelectorAll(`.multiselect`);

    selects.forEach((select) => {
        const isSingle = !select.multiple;

        // Select-ə çoxlu seçim üçün button, axtarış sahəsi və siyahı olan multiselect-container qurulur:
        const msContainer = document.createElement(`div`);
        msContainer.className = `multiselect-container`;
        msContainer.innerHTML = `
            <button type="button" class="multiselect-btn">
                <span class="multiselect-value"></span>
                <i class="fa-solid fa-chevron-down multiselect-arrow"></i>
            </button>
            <div class="multiselect-dropdown">
                <div class="multiselect-search">
                    <i class="fa-solid fa-magnifying-glass"></i>
                    <input type="text" class="multiselect-search-input" placeholder="Axtar..." autocomplete="off" />
                </div>
                <div class="multiselect-options"></div>
            </div>`;

        select.parentNode.insertBefore(msContainer, select);
        msContainer.prepend(select);
        select.classList.add(`multiselect-source`);

        const msBtn = msContainer.querySelector(`.multiselect-btn`);
        const selectedText = msContainer.querySelector(`.multiselect-value`);
        const searchInput = msContainer.querySelector(`.multiselect-search-input`);
        const optionsList = msContainer.querySelector(`.multiselect-options`);

        // Tək seçimdə value-su boş və ya 0 olan option placeholder sayılır (məsələn, <option value="0">İstifadəçi seçin...</option>):
        function isPlaceholder(option) {
            return isSingle && (option.value === `` || option.value === `0`);
        }

        function updateSelectedText() {
            const selectedOptions = Array.from(select.selectedOptions).filter(option => !isPlaceholder(option));

            if (selectedOptions.length === 0) {
                selectedText.textContent = select.dataset.placeholder || `Seçim edin...`;
                selectedText.classList.add(`multiselect-placeholder`);
            }
            else {
                selectedText.textContent = selectedOptions.map(option => option.textContent.trim()).join(`, `);
                selectedText.classList.remove(`multiselect-placeholder`);
            }
        }

        function renderOptions() {
            optionsList.replaceChildren();

            const searchText = searchInput.value.trim().toLocaleLowerCase(`az`);
            let foundCount = 0;

            Array.from(select.options).forEach((option) => {
                const optionText = option.textContent.trim();

                // Placeholder və axtarışa uyğun gəlməyən elementlər göstərilmir:
                if (isPlaceholder(option) || !optionText.toLocaleLowerCase(`az`).includes(searchText)) {
                    return;
                }

                foundCount++;

                const item = document.createElement(`button`);
                item.type = `button`;
                item.className = `multiselect-option`;

                const check = document.createElement(`span`);
                check.className = `multiselect-check`;

                const name = document.createElement(`span`);
                name.textContent = optionText;

                if (option.selected) {
                    item.classList.add(`is-selected`);
                    check.textContent = `✓`;
                }

                item.append(check, name);
                optionsList.appendChild(item);

                item.addEventListener(`click`, () => {
                    if (isSingle) {
                        option.selected = true; // Tək seçimdə əvvəlki seçim özü silinir.
                        closeDropdown();

                        // Seçimdən sonra xəta mesajı (varsa) yox olsun deyə jQuery Validation yenidən yoxlayır:
                        if (window.jQuery && window.jQuery.fn.valid) {
                            window.jQuery(select).valid();
                        }
                    }
                    else {
                        option.selected = !option.selected;
                        item.classList.toggle(`is-selected`);
                        check.textContent = option.selected ? `✓` : ``;
                    }

                    updateSelectedText();

                    // Filtr selectlərində klik edən kimi form göndərilir, səhifə yenilənəndən sonra dropdown açıq qalır:
                    if (select.hasAttribute(`data-autosubmit`)) {
                        sessionStorage.setItem(`multiselect-open`, select.name);
                        select.form.submit();
                    }
                });
            });

            if (foundCount === 0) {
                const empty = document.createElement(`div`);
                empty.className = `multiselect-empty`;
                empty.textContent = `Nəticə tapılmadı`;
                optionsList.appendChild(empty);
            }
        }

        function closeDropdown() {
            msContainer.classList.remove(`is-open`);

            // Axtarış təmizlənir ki, növbəti açılışda bütün siyahı görünsün:
            searchInput.value = ``;
            renderOptions();
        }

        msBtn.addEventListener(`click`, () => {
            if (msContainer.classList.contains(`is-open`)) {
                closeDropdown();
            }
            else {
                msContainer.classList.add(`is-open`);
                renderOptions();
                searchInput.focus();
            }
        });

        // Axtarış yazdıqca siyahı yenilənir:
        searchInput.addEventListener(`input`, renderOptions);

        // Axtarış sahəsində Enter basanda form göndərilmir:
        searchInput.addEventListener(`keydown`, (event) => {
            if (event.key === `Enter`) {
                event.preventDefault();
            }
        });

        // Kənara klikləyəndə dropdown bağlanır (başqa dropdown-un düyməsinə klik də kənar kliksayılır, ona görə eyni anda yalnız biri açıq qalır):
        document.addEventListener(`click`, (event) => {
            if (!msContainer.contains(event.target)) {
                closeDropdown();
            }
        });

        updateSelectedText();
        renderOptions();

        // Filtrasiyadan sonra səhifə yenilənəndə həmin dropdown açıq qalır:
        if (sessionStorage.getItem(`multiselect-open`) === select.name) {
            msContainer.classList.add(`is-open`);
            sessionStorage.removeItem(`multiselect-open`);
        }
    });
});
