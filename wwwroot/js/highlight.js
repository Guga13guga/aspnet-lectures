// Minimal C# coloring. Builds text nodes only, so slide content is never parsed as HTML.
const highlightCSharp = (function () {
    const keywords = 'abstract|async|await|base|bool|break|case|catch|class|const|continue|decimal|default|delegate|do|double|else|enum|false|finally|for|foreach|get|if|in|init|int|interface|internal|is|long|namespace|new|null|object|out|override|private|protected|public|readonly|record|required|return|sealed|set|static|string|switch|this|throw|true|try|using|var|virtual|void|where|while';
    const pattern = new RegExp(
        '(?<comment>//[^\\n]*|/\\*[\\s\\S]*?\\*/)' +
        '|(?<string>\\$?@?"(?:\\\\.|[^"\\\\\\n])*")' +
        `|(?<keyword>\\b(?:${keywords})\\b)` +
        '|(?<type>\\b[A-Z][A-Za-z0-9_]*(?=[\\s<>\\[\\]?]*[\\s>]+[a-z_]|<))' +
        '|(?<number>\\b\\d+(?:\\.\\d+)?\\b)', 'g');

    return function (element) {
        const source = element.textContent;
        const nodes = [];
        let end = 0;
        for (const match of source.matchAll(pattern)) {
            const kind = Object.keys(match.groups).find(key => match.groups[key] !== undefined);
            const span = document.createElement('span');
            span.className = `tok-${kind}`;
            span.textContent = match[0];
            nodes.push(source.slice(end, match.index), span);
            end = match.index + match[0].length;
        }
        nodes.push(source.slice(end));
        element.replaceChildren(...nodes);
    };
})();
