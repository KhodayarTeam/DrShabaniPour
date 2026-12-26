
document.addEventListener('DOMContentLoaded', function () {
  const wrapper = document.querySelector('.aorc-app-wrapper');
  const isMobile = () => window.innerWidth < 992;
  if (!isMobile()) {
    const savedState = localStorage.getItem('aorc_sidebar_collapsed');
    if (savedState === 'true' && wrapper) {
      wrapper.classList.add('sidebar-collapsed');
    }
  }
  function closeMobileSidebar() {
    const appWrapper = document.querySelector('.aorc-app-wrapper');
    if (appWrapper && appWrapper.classList.contains('sidebar-mobile-open')) {
      appWrapper.classList.remove('sidebar-mobile-open');
    }
  }
  function closeHeaderDropdowns() {
    document.querySelectorAll('#aorc-header-host [data-bs-toggle="dropdown"][aria-expanded="true"], #aorc-header-host .dropdown-toggle.show').forEach(btn => {
      if (typeof bootstrap !== 'undefined' && bootstrap.Dropdown) {
        const inst = bootstrap.Dropdown.getInstance(btn);
        if (inst) {
          inst.hide();
          return;
        }
      }
      btn.classList.remove('show');
      btn.setAttribute('aria-expanded', 'false');
      const menu = btn.parentElement ? btn.parentElement.querySelector('.dropdown-menu') : null;
      if (menu) menu.classList.remove('show');
    });
  }
  document.addEventListener('show.bs.dropdown', function (e) {
    if (e.target && e.target.closest('#aorc-header-host')) {
      closeMobileSidebar();
    }
  });
  document.addEventListener('click', function (e) {
    const appWrapper = document.querySelector('.aorc-app-wrapper');
    if (!appWrapper || !appWrapper.classList.contains('sidebar-mobile-open')) return;

    const insideSidebar = e.target.closest('.aorc-sidebar');
    const isToggleBtn = e.target.closest('#sidebarToggleBtn');
    if (!insideSidebar && !isToggleBtn) {
      closeMobileSidebar();
    }
  }, true);
  document.addEventListener('click', function (e) {
    const toggleBtn = e.target.closest('#sidebarToggleBtn');
    if (toggleBtn) {
      const appWrapper = document.querySelector('.aorc-app-wrapper');
      if (appWrapper) {
        if (isMobile()) {
          const willOpen = !appWrapper.classList.contains('sidebar-mobile-open');
          if (willOpen) {
            closeHeaderDropdowns();
          }
          appWrapper.classList.toggle('sidebar-mobile-open');
        } else {
          appWrapper.classList.toggle('sidebar-collapsed');
          const isCollapsed = appWrapper.classList.contains('sidebar-collapsed');
          localStorage.setItem('aorc_sidebar_collapsed', isCollapsed ? 'true' : 'false');
        }
      }
      return;
    }

    if (e.target.closest('#aorc-sidebar-backdrop')) {
      closeMobileSidebar();
      return;
    }

    const menuItem = e.target.closest('.aorc-menu-item');
    if (menuItem) {
      document.querySelectorAll('.aorc-menu-item').forEach(i => i.classList.remove('active'));
      menuItem.classList.add('active');
      if (isMobile()) {
        closeMobileSidebar();
      }
    }
  });
  window.addEventListener('resize', function () {
    if (!isMobile()) {
      closeMobileSidebar();
    }
  });
});
