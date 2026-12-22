(function () {
    const lang = document.getElementById('lab').dataset.lang;
    const messages = {
        exception: ['შეცდომების დამჭერი ელოდება ქვემდგომ შეცდომებს', 'The exception handler watches everything after it'],
        logging: ['ლოგირება ჩაიწერა მოთხოვნის დაწყებაზე', 'Logging recorded the incoming request'],
        logged: ['ლოგირებამ ჩაიწერა პასუხის კოდი', 'Logging recorded the response status'],
        auth: ['მოწმდება Authorization header', 'Checking the Authorization header'],
        rejected: ['ტოკენი არ არის — pipeline წყდება (short-circuit)', 'No token: the pipeline short-circuits'],
        endpoint: ['მოთხოვნა მივიდა endpoint-ების ეტაპზე', 'The request reached the endpoint stage'],
        served: ['DI-მ მოგვცა ProductService და მონაცემები დაბრუნდა', 'DI supplied ProductService and the data was returned'],
        noService: ['ProductService არ არის რეგისტრირებული DI-ში (რეალური აპლიკაცია გაშვებისასვე შეცდომას აჩვენებს)', 'ProductService is not registered in DI (a real app would already fail at startup)'],
        threw: ['მონაცემთა წყარომ exception ამოაგდო', 'The data source threw an exception'],
        handled: ['UseExceptionHandler-მა დაიჭირა შეცდომა', 'UseExceptionHandler caught the error'],
        unhandled: ['შეცდომა არავინ დაიჭირა — კლიენტი იღებს ცარიელ 500-ს', 'Nothing caught the error: the client gets an empty 500'],
        notFound: ['არცერთი endpoint არ დაემთხვა', 'No endpoint matched']
    };
    const presets = [
        { name: ['მინიმალური API', 'Minimal API'], cards: ['service', 'endpoint'] },
        { name: ['სრული pipeline', 'Full pipeline'], cards: ['exception', 'logging', 'auth', 'service', 'endpoint'] },
        { name: ['შეცდომა რიგითობაში', 'Wrong order'], cards: ['service', 'endpoint', 'auth'] }
    ];
    const language = lang === 'en' ? 1 : 0;
    const flow = document.getElementById('flow');
    const result = document.getElementById('result');
    let pipeline = [];

    function button(text, onClick, label) {
        const element = document.createElement('button');
        element.type = 'button';
        element.className = 'button';
        element.textContent = text;
        if (label) element.setAttribute('aria-label', label);
        element.addEventListener('click', onClick);
        return element;
    }

    function update(next) {
        pipeline = next;
        result.hidden = true;
        render();
    }

    function swap(a, b) {
        const next = [...pipeline];
        [next[a], next[b]] = [next[b], next[a]];
        update(next);
    }

    function row(text, fixed) {
        const item = document.createElement('li');
        const name = document.createElement('span');
        name.textContent = text;
        item.append(name);
        if (fixed) item.className = 'fixed';
        return item;
    }

    function render() {
        flow.replaceChildren(row('Request', true));
        pipeline.forEach((key, i) => {
            const title = FlowlabEngine.cards[key].title;
            const item = row(title);
            item.dataset.index = i;
            const up = button('↑', () => swap(i, i - 1), `Move up ${title}`);
            const down = button('↓', () => swap(i, i + 1), `Move down ${title}`);
            up.disabled = i === 0;
            down.disabled = i === pipeline.length - 1;
            item.append(up, down, button('✕', () => update(pipeline.filter((_, j) => j !== i)), `Remove ${title}`));
            flow.append(item);
        });
        flow.append(row('Response', true));
        document.getElementById('code').textContent = FlowlabEngine.code(pipeline);
        document.querySelectorAll('#palette button').forEach(b => b.disabled = pipeline.includes(b.dataset.key));
    }

    function run() {
        const outcome = FlowlabEngine.run(pipeline, document.getElementById('scenario').value);
        flow.querySelectorAll('li[data-index]').forEach(item => {
            const index = Number(item.dataset.index);
            item.classList.toggle('passed', outcome.passed.includes(index));
            item.classList.toggle('failed', outcome.failedAt === index);
        });
        document.getElementById('trace').replaceChildren(...outcome.trace.map(step => {
            const item = document.createElement('li');
            item.textContent = messages[step.key][language] + (step.status ? ` (${step.status})` : '');
            return item;
        }));
        document.getElementById('response').textContent = `HTTP ${outcome.status}\n${outcome.body}`;
        result.hidden = false;
    }

    Object.entries(FlowlabEngine.cards).forEach(([key, card]) => {
        const add = button(`+ ${card.title}`, () => update([...pipeline, key]));
        add.dataset.key = key;
        document.getElementById('palette').append(add);
    });
    presets.forEach(preset => document.getElementById('presets')
        .append(button(preset.name[language], () => update([...preset.cards]))));
    document.getElementById('scenario').addEventListener('change', () => update(pipeline));
    document.getElementById('run').addEventListener('click', run);
    document.getElementById('clear').addEventListener('click', () => update([]));

    update([...presets[0].cards]);
})();
