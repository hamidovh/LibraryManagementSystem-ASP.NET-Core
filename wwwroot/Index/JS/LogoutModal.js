/* ~/wwwroot/Index/JS/LogoutModal.js: */
/* Bu LogoutModal.js faylının istifadə olunduğu səhifə: Account.cshtml. */

const logoutModal = document.getElementById(`logoutModal`);
const logoutOpen = document.getElementById(`logoutOpen`);
const logoutCancel = document.getElementById(`logoutCancel`);
const logoutContainer = document.getElementById(`logoutContainer`);

const openLogoutModal = () => logoutModal.classList.add(`active`);
const closeLogoutModal = () => logoutModal.classList.remove(`active`);

logoutOpen.addEventListener(`click`, openLogoutModal); // "Çıx" buttonu popupı açır.
logoutCancel.addEventListener(`click`, closeLogoutModal); // "Ləğv Et" popupı bağlayır.
logoutContainer.addEventListener(`click`, closeLogoutModal); // Popupdan kənara klik də popupı bağlayır.

document.addEventListener(`keydown`, (e) => {
    if (e.key === `Escape`) {
        closeLogoutModal(); // Esc düyməsi də popupı bağlayır.
    }
});
