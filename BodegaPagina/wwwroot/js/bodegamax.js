document.addEventListener('DOMContentLoaded', () => {
    const searchInputs = document.querySelectorAll('[data-bmx-menu-filter]');
    searchInputs.forEach(input => {
        input.addEventListener('input', () => {
            const query = input.value.trim().toLowerCase();
            const container = input.closest('.bmx-sidebar-body');
            if (!container) return;

            const groups = container.querySelectorAll('.accordion-item[data-bmx-module]');
            groups.forEach(group => {
                const links = group.querySelectorAll('[data-bmx-table]');
                let visibleCount = 0;

                links.forEach(link => {
                    const text = (link.textContent || '').toLowerCase();
                    const table = (link.getAttribute('data-bmx-table') || '').toLowerCase();
                    const match = !query || text.includes(query) || table.includes(query);
                    link.classList.toggle('d-none', !match);
                    if (match) visibleCount++;
                });

                group.classList.toggle('d-none', visibleCount === 0);

                const collapseEl = group.querySelector('.accordion-collapse');
                if (collapseEl && query && visibleCount > 0) {
                    bootstrap.Collapse.getOrCreateInstance(collapseEl, { toggle: false }).show();
                } else if (collapseEl && !query) {
                    const hasActive = group.querySelector('.bmx-sub-link.active') !== null;
                    if (!hasActive) {
                        bootstrap.Collapse.getOrCreateInstance(collapseEl, { toggle: false }).hide();
                    }
                }
            });
        });
    });
});
