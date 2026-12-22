(function () {
    const deck = document.getElementById('deck');
    const slides = deck.querySelectorAll('.slide');
    const counter = document.getElementById('counter');
    const prev = document.getElementById('prev');
    const next = document.getElementById('next');
    const stage = document.getElementById('stage');
    const progress = document.getElementById('progress');
    let index = 0;
    let showAll = false;

    function render() {
        slides.forEach((slide, i) => slide.hidden = !showAll && i !== index);
        counter.textContent = `${index + 1} / ${slides.length}`;
        prev.disabled = showAll || index === 0;
        next.disabled = showAll || index === slides.length - 1;
        progress.style.width = `${(index + 1) / slides.length * 100}%`;
    }

    function move(step) {
        if (showAll) return;
        index = Math.min(Math.max(index + step, 0), slides.length - 1);
        render();
    }

    prev.addEventListener('click', () => move(-1));
    next.addEventListener('click', () => move(1));
    document.getElementById('all').addEventListener('click', () => {
        showAll = !showAll;
        render();
    });
    function togglePresentation() {
        if (document.fullscreenElement) {
            document.exitFullscreen();
            return;
        }
        showAll = false;
        render();
        stage.requestFullscreen();
    }

    document.getElementById('present').addEventListener('click', togglePresentation);
    document.addEventListener('keydown', event => {
        if (event.ctrlKey || event.altKey || event.metaKey) return;
        // Space on a focused button must keep activating that button.
        const space = event.key === ' ' && event.target.tagName !== 'BUTTON';
        // PageUp / PageDown are what presentation clickers send.
        if (event.key === 'ArrowLeft' || event.key === 'PageUp') move(-1);
        else if (event.key === 'ArrowRight' || event.key === 'PageDown' || space) move(1);
        else if (event.key.toLowerCase() === 'f') togglePresentation();
        else return;
        if (!showAll) event.preventDefault();
    });
    deck.querySelectorAll('pre code').forEach(highlightCSharp);

    localStorage.setItem('lastLecture', deck.dataset.number);
    render();
})();
