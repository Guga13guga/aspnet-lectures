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

    // A short burst of confetti when the last slide is reached.
    function celebrate() {
        if (matchMedia('(prefers-reduced-motion: reduce)').matches) return;
        const host = document.fullscreenElement || document.body;
        for (let i = 0; i < 60; i++) {
            const piece = document.createElement('i');
            piece.className = 'confetti';
            piece.style.left = `${Math.random() * 100}vw`;
            piece.style.background = `hsl(${Math.random() * 360} 80% 60%)`;
            piece.style.animationDelay = `${Math.random() * 0.6}s`;
            piece.addEventListener('animationend', () => piece.remove());
            host.append(piece);
        }
    }

    function move(step) {
        if (showAll) return;
        const target = Math.min(Math.max(index + step, 0), slides.length - 1);
        if (target === index) return;
        deck.dataset.direction = step > 0 ? 'forward' : 'back';
        index = target;
        render();
        if (index === slides.length - 1) celebrate();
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
        const space = event.key === ' ' && !['BUTTON', 'SUMMARY'].includes(event.target.tagName);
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
