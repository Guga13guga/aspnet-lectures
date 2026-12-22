(function () {
    const deck = document.getElementById('deck');
    const slides = deck.querySelectorAll('.slide');
    const counter = document.getElementById('counter');
    const prev = document.getElementById('prev');
    const next = document.getElementById('next');
    let index = 0;
    let showAll = false;

    function render() {
        slides.forEach((slide, i) => slide.hidden = !showAll && i !== index);
        counter.textContent = `${index + 1} / ${slides.length}`;
        prev.disabled = showAll || index === 0;
        next.disabled = showAll || index === slides.length - 1;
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
    document.addEventListener('keydown', event => {
        if (event.key === 'ArrowLeft') move(-1);
        if (event.key === 'ArrowRight') move(1);
    });

    localStorage.setItem('lastLecture', deck.dataset.number);
    render();
})();
