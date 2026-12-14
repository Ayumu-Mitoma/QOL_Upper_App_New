window.memoEditor = {
    insertMarkdown: function (elementId, prefix, suffix, placeholder) {
        const el = document.getElementById(elementId);
        if (!el) return null;

        const start = el.selectionStart;
        const end = el.selectionEnd;
        const text = el.value;
        const selected = text.substring(start, end) || placeholder || "";
        const replacement = prefix + selected + suffix;

        el.value = text.substring(0, start) + replacement + text.substring(end);
        el.focus();

        const newCursorStart = start + prefix.length;
        const newCursorEnd = newCursorStart + selected.length;
        el.setSelectionRange(newCursorStart, newCursorEnd);

        return el.value;
    }
};