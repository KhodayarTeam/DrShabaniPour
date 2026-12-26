(function () {
    const storageKey = 'aorc_theme_mode';
    const root = document.documentElement;
    const button = document.getElementById('aorcThemeToggleBtn');

    function applyTheme(mode) {
        const isDark = mode === 'dark';
        if (isDark) {
            root.setAttribute('data-theme', 'dark');
            document.body.classList.add('aorc-dark-mode');
        } else {
            root.removeAttribute('data-theme');
            document.body.classList.remove('aorc-dark-mode');
        }

        const icon = button && button.querySelector('i');
        if (icon) {
            icon.className = isDark ? 'bi bi-sun-fill text-warning' : 'bi bi-moon-stars-fill text-warning';
        }
    }

    let mode = 'light';
    try {
        mode = localStorage.getItem(storageKey) || (window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light');
    } catch (_) { }
    applyTheme(mode);

    if (button) {
        button.addEventListener('click', function () {
            mode = root.getAttribute('data-theme') === 'dark' ? 'light' : 'dark';
            applyTheme(mode);
            try { localStorage.setItem(storageKey, mode); } catch (_) { }
        });
    }
})();