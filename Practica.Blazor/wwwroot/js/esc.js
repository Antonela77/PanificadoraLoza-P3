window.escStack = {
    _items: [],
    _bound: false,

    _onKey: function (e) {
        if (e.key !== 'Escape') return;
        var items = window.escStack._items;
        var top = items[items.length - 1];
        if (top) {
            e.preventDefault();
            top.ref.invokeMethodAsync('HandleEscape');
        }
    },

    push: function (id, ref) {
        window.escStack._items.push({ id: id, ref: ref });
        if (!window.escStack._bound) {
            document.addEventListener('keydown', window.escStack._onKey);
            window.escStack._bound = true;
        }
    },

    remove: function (id) {
        window.escStack._items = window.escStack._items.filter(function (x) { return x.id !== id; });
    }
};