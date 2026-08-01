(function themeToggle() {
    document.addEventListener('click', function (e) {
        var btn = e.target.closest('[data-theme-toggle]');
        if (!btn) return;
        var isDark = document.documentElement.classList.toggle('dark');
        localStorage.setItem('theme', isDark ? 'dark' : 'light');
    });
})();

(function sidebarToggle() {
    var sidebar = document.getElementById('app-sidebar');
    var backdrop = document.getElementById('sidebar-backdrop');
    var toggleBtn = document.getElementById('sidebar-toggle-btn');
    if (!sidebar || !toggleBtn || !backdrop) return;

    var isOpen = window.matchMedia('(min-width: 768px)').matches;

    function render() {
        sidebar.classList.toggle('translate-x-0', isOpen);
        sidebar.classList.toggle('md:w-60', isOpen);
        sidebar.classList.toggle('-translate-x-full', !isOpen);
        sidebar.classList.toggle('md:w-0', !isOpen);
        sidebar.classList.toggle('md:translate-x-0', !isOpen);

        var showBackdrop = isOpen && window.innerWidth < 768;
        backdrop.classList.toggle('hidden', !showBackdrop);

        toggleBtn.setAttribute('aria-expanded', String(isOpen));
        toggleBtn.setAttribute('aria-label', isOpen ? 'Cerrar menú' : 'Abrir menú');
        var iconMenu = toggleBtn.querySelector('[data-icon="menu"]');
        var iconClose = toggleBtn.querySelector('[data-icon="close"]');
        if (iconMenu) iconMenu.classList.toggle('hidden', isOpen);
        if (iconClose) iconClose.classList.toggle('hidden', !isOpen);
    }

    toggleBtn.addEventListener('click', function () {
        isOpen = !isOpen;
        render();
    });

    backdrop.addEventListener('click', function () {
        isOpen = false;
        render();
    });

    render();
})();

(function passwordVisibility() {
    document.addEventListener('click', function (e) {
        var btn = e.target.closest('[data-toggle-password]');
        if (!btn) return;
        var input = document.getElementById(btn.getAttribute('data-toggle-password'));
        if (!input) return;

        var showing = input.type === 'text';
        input.type = showing ? 'password' : 'text';
        btn.setAttribute('aria-label', showing ? 'Mostrar contraseña' : 'Ocultar contraseña');
        var showIcon = btn.querySelector('[data-icon="show"]');
        var hideIcon = btn.querySelector('[data-icon="hide"]');
        if (showIcon) showIcon.classList.toggle('hidden', !showing);
        if (hideIcon) hideIcon.classList.toggle('hidden', showing);
    });
})();

(function htmxModal() {
    // Server closes the modal after a successful create/edit/activate/deactivate by
    // sending `HX-Trigger: modal:close` (see SpecialtiesController) — htmx re-dispatches
    // that as a DOM event we listen for here. The Cancel buttons close it locally too.
    function closeModal() {
        var modal = document.getElementById('modal');
        if (modal) modal.innerHTML = '';
    }

    document.body.addEventListener('modal:close', closeModal);

    document.addEventListener('click', function (e) {
        if (e.target.closest('[data-close-modal]')) closeModal();
    });
})();

(function searchClear() {
    // Pairs each [data-clear-search] button with the search input in its .relative
    // wrapper — works for every search box on the page (especialidades, buscador de
    // pacientes en enfermería, etc.), not just a single hardcoded id.
    document.querySelectorAll('[data-clear-search]').forEach(function (clearBtn) {
        var wrapper = clearBtn.closest('.relative');
        var input = wrapper ? wrapper.querySelector('input[type="search"]') : null;
        if (!input) return;

        input.addEventListener('input', function () {
            clearBtn.style.display = input.value ? 'flex' : 'none';
        });

        clearBtn.addEventListener('click', function () {
            input.value = '';
            clearBtn.style.display = 'none';
            window.htmx.trigger(input, 'search');
        });
    });
})();

(function moduleTabs() {
    var tabs = document.querySelectorAll('[data-module-tab]');
    if (!tabs.length) return;

    var activeClasses = ['bg-teal-50', 'text-teal-700', 'dark:bg-teal-900/40', 'dark:text-teal-300'];
    var inactiveClasses = [
        'text-stone-600', 'hover:bg-stone-100', 'hover:text-stone-900',
        'dark:text-stone-400', 'dark:hover:bg-stone-800', 'dark:hover:text-stone-50'
    ];

    tabs.forEach(function (tab) {
        tab.addEventListener('click', function () {
            var moduleCode = tab.getAttribute('data-module-code');

            tabs.forEach(function (t) {
                var isActive = t === tab;
                t.classList.remove.apply(t.classList, activeClasses.concat(inactiveClasses));
                t.classList.add.apply(t.classList, isActive ? activeClasses : inactiveClasses);
                t.setAttribute('aria-current', isActive ? 'true' : 'false');
            });

            document.querySelectorAll('[data-sidebar-module]').forEach(function (list) {
                list.classList.toggle('hidden', list.getAttribute('data-sidebar-module') !== moduleCode);
            });

            var label = document.getElementById('sidebar-module-label');
            if (label) label.textContent = tab.getAttribute('data-module-label') || '';
        });
    });
})();
