// Touch-first drag and drop on pointer events (native HTML drag is unreliable on touch screens).
//
//   data-drag="id"        can be dragged
//   data-drop="id"        accepts a drop
//   data-tap-drop="id"    on a draggable: a plain tap drops it straight onto that target
//
// Tapping always works as an alternative: tap an item, then tap where it should go.

const DRAG_THRESHOLD = 8;  // px before a press counts as a drag
const FORGIVENESS = 45;    // px a drop may miss its target by

export function attach(root, dotnet) {
    let drag = null;
    let picked = null;
    let over = null;

    const drop = (item, target) => dotnet.invokeMethodAsync('HandleDrop', item, target);

    function setPicked(element) {
        picked?.removeAttribute('data-picked');
        picked = element;
        picked?.setAttribute('data-picked', '');
        root.toggleAttribute('data-picking', picked !== null);
    }

    function setOver(element) {
        if (over === element) return;
        over?.removeAttribute('data-over');
        over = element;
        over?.setAttribute('data-over', '');
    }

    function findTarget(x, y, dragged) {
        let best = null;
        let bestScore = Infinity;
        for (const target of root.querySelectorAll('[data-drop]')) {
            if (target === dragged) continue;
            const box = target.getBoundingClientRect();
            const dx = Math.max(box.left - x, 0, x - box.right);
            const dy = Math.max(box.top - y, 0, y - box.bottom);
            const miss = Math.hypot(dx, dy);
            if (miss > FORGIVENESS) continue;
            const toCentre = Math.hypot(x - (box.left + box.width / 2), y - (box.top + box.height / 2));
            const score = miss * 1000 + toCentre;
            if (score < bestScore) { bestScore = score; best = target; }
        }
        return best;
    }

    function onDown(e) {
        if (drag || !e.isPrimary || e.button !== 0) return;
        const element = e.target.closest('[data-drag]');
        if (!element || !root.contains(element)) return;
        drag = { element, id: element.dataset.drag, pointer: e.pointerId, x: e.clientX, y: e.clientY, moved: false };
    }

    function onMove(e) {
        if (!drag || e.pointerId !== drag.pointer) return;
        const dx = e.clientX - drag.x;
        const dy = e.clientY - drag.y;
        if (!drag.moved) {
            if (Math.hypot(dx, dy) < DRAG_THRESHOLD) return;
            drag.moved = true;
            setPicked(null);
            drag.element.setAttribute('data-dragging', '');
        }
        drag.element.style.translate = `${dx}px ${dy}px`;
        setOver(findTarget(e.clientX, e.clientY, drag.element));
    }

    function endDrag() {
        const ended = drag;
        drag = null;
        setOver(null);
        ended.element.removeAttribute('data-dragging');
        ended.element.style.removeProperty('translate');
        return ended;
    }

    function onUp(e) {
        if (!drag || e.pointerId !== drag.pointer) return;
        const ended = endDrag();
        if (!ended.moved) {
            handleTap(ended.element);
            return;
        }
        const target = findTarget(e.clientX, e.clientY, ended.element);
        if (target) drop(ended.id, target.dataset.drop);
    }

    function onCancel(e) {
        if (drag && e.pointerId === drag.pointer) endDrag();
    }

    // Without this Chrome reads a drag as a scroll fling and swallows the next tap anywhere on the
    // page, such as the "done" button. It also means touches on draggables never produce a click.
    function onTouchStart(e) {
        if (e.target.closest('[data-drag]')) e.preventDefault();
    }

    // Draggable items react when the finger lifts (onUp). Clicks cover the keyboard (detail 0)
    // and targets that cannot be dragged themselves.
    function onClick(e) {
        if (e.detail === 0 || !e.target.closest('[data-drag]')) handleTap(e.target);
    }

    function handleTap(element) {
        const item = element.closest('[data-drag]');
        const target = element.closest('[data-drop]');

        if (item?.dataset.tapDrop) {
            drop(item.dataset.drag, item.dataset.tapDrop);
            return;
        }
        if (picked && target && target !== picked) {
            const id = picked.dataset.drag;
            setPicked(null);
            drop(id, target.dataset.drop);
            return;
        }
        if (item) setPicked(item === picked ? null : item);
    }

    root.addEventListener('touchstart', onTouchStart, { passive: false });
    root.addEventListener('pointerdown', onDown);
    root.addEventListener('click', onClick);
    window.addEventListener('pointermove', onMove);
    window.addEventListener('pointerup', onUp);
    window.addEventListener('pointercancel', onCancel);

    return {
        detach() {
            root.removeEventListener('touchstart', onTouchStart);
            root.removeEventListener('pointerdown', onDown);
            root.removeEventListener('click', onClick);
            window.removeEventListener('pointermove', onMove);
            window.removeEventListener('pointerup', onUp);
            window.removeEventListener('pointercancel', onCancel);
        }
    };
}
