(function () {
    const search = document.getElementById('search');
    const tabs = document.querySelectorAll('.tab');
    const modules = document.querySelectorAll('.module');
    const empty = document.getElementById('empty');
    let activeModule = '';

    function filter() {
        const query = search.value.trim().toLowerCase();
        let total = 0;

        modules.forEach(section => {
            const inTab = !activeModule || section.dataset.module === activeModule;
            let visible = 0;
            section.querySelectorAll('li').forEach(item => {
                const match = inTab && item.dataset.search.toLowerCase().includes(query);
                item.hidden = !match;
                if (match) visible++;
            });
            section.hidden = visible === 0;
            total += visible;
        });

        empty.hidden = total > 0;
    }

    search.addEventListener('input', filter);

    tabs.forEach(tab => tab.addEventListener('click', () => {
        activeModule = tab.dataset.module;
        tabs.forEach(t => t.classList.toggle('active', t === tab));
        filter();
    }));

    // "/" focuses the search box.
    document.addEventListener('keydown', event => {
        if (event.key === '/' && document.activeElement !== search) {
            event.preventDefault();
            search.focus();
        }
    });

    const resume = document.getElementById('resume');
    const last = Number(localStorage.getItem('lastLecture'));
    const link = document.querySelector(`a[href="/${resume.dataset.lang}/lectures/${last}"]`);
    if (link) {
        resume.href = link.getAttribute('href');
        document.getElementById('resume-title').textContent =
            `${last} — ${link.querySelector('.title').textContent}`;
        resume.hidden = false;
    }
})();
