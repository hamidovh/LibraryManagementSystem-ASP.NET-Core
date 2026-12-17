/* ~/wwwroot/Index/JS/Eye.js: */
/* Bu Eye.js faylının istifadə olunduğu səhifələr: UserCreate.cshtml, UserEdit.cshtml, SignIn.cshtml, SignUp.cshtml, AccountEdit.cshtml. */

document.addEventListener(`DOMContentLoaded`, () => {
    document.querySelectorAll(`.password-toggle`).forEach((button) => {
        const input = button.parentElement.querySelector(`input`);
        const icon = button.querySelector(`i`);

        button.addEventListener(`click`, () => {
            const isHidden = input.type === `password`;

            input.type = isHidden ? `text` : `password`;
            icon.classList.toggle(`fa-eye`, !isHidden);
            icon.classList.toggle(`fa-eye-slash`, isHidden);
            button.title = isHidden ? `Gizlət` : `Göstər`;
        });
    });
});
