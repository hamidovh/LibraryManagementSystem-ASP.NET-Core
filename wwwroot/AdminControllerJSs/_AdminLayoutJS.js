/* ~/wwwroot/AdminControllerJSs/_AdminLayoutJS.js: */

const showhideBtn = document.getElementById(`showhide`);
const sidebar = document.querySelector(`.sidebar-left`);
const menuLinks = document.querySelectorAll('.sidebar-menu-item-link');

showhideBtn.addEventListener(`click`, () => {
    sidebar.classList.toggle(`sidebar-opened`);
});

menuLinks.forEach(link => {
    link.addEventListener('click', () => {
        menuLinks.forEach(item => item.classList.remove('active'));
        link.classList.add('active');
    });
});
