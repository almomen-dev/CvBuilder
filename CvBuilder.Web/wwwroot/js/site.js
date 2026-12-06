// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

(() => {
    const key = 'cvbuilder-sidebar-collapsed';

    function initializeSidebar() {
        const layout = document.querySelector('.workspace-layout');
        const toggle = document.querySelector('[data-sidebar-toggle]');
        if (!layout || !toggle) return;

        let collapsed = false;
        try { collapsed = localStorage.getItem(key) === 'true'; } catch { /* Storage may be unavailable in private browsing. */ }

        const applyState = () => {
            layout.classList.toggle('sidebar-collapsed', collapsed);
            toggle.setAttribute('aria-expanded', String(!collapsed));
            const label = collapsed ? 'Expand sidebar' : 'Collapse sidebar';
            toggle.setAttribute('aria-label', label);
            toggle.setAttribute('title', label);
            toggle.innerHTML = `<i class="bi ${collapsed ? 'bi-layout-sidebar' : 'bi-layout-sidebar-inset'}" aria-hidden="true"></i><span class="visually-hidden">${label}</span>`;
        };

        toggle.addEventListener('click', () => {
            collapsed = !collapsed;
            try { localStorage.setItem(key, String(collapsed)); } catch { /* Keep this page's state even without storage. */ }
            applyState();
        });

        applyState();
    }

    if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', initializeSidebar);
    else initializeSidebar();
})();
