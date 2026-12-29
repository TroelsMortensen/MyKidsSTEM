// Reports a finger or mouse moving over an SVG, in the SVG's own viewBox units.

export function attach(svg, dotnet) {
    let pointer = null;
    let waiting = null; // latest position not yet sent; at most one is sent per frame

    const toViewBox = e => new DOMPoint(e.clientX, e.clientY).matrixTransform(svg.getScreenCTM().inverse());
    const send = (point, phase) => dotnet.invokeMethodAsync('HandlePoint', point.x, point.y, phase);

    function flush() {
        if (!waiting) return;
        const point = waiting;
        waiting = null;
        send(point, 'move');
    }

    function onDown(e) {
        if (pointer !== null || e.button !== 0) return;
        pointer = e.pointerId;
        send(toViewBox(e), 'start');
    }

    function onMove(e) {
        if (e.pointerId !== pointer) return;
        if (!waiting) requestAnimationFrame(flush);
        waiting = toViewBox(e);
    }

    function onEnd(e) {
        if (e.pointerId !== pointer) return;
        pointer = null;
        flush();
        send(toViewBox(e), 'end');
    }

    // Keeps the page from scrolling, and Chrome from swallowing the next tap (see drag.js).
    const onTouchStart = e => e.preventDefault();

    svg.addEventListener('touchstart', onTouchStart, { passive: false });
    svg.addEventListener('pointerdown', onDown);
    window.addEventListener('pointermove', onMove);
    window.addEventListener('pointerup', onEnd);
    window.addEventListener('pointercancel', onEnd);

    return {
        detach() {
            waiting = null;
            svg.removeEventListener('touchstart', onTouchStart);
            svg.removeEventListener('pointerdown', onDown);
            window.removeEventListener('pointermove', onMove);
            window.removeEventListener('pointerup', onEnd);
            window.removeEventListener('pointercancel', onEnd);
        }
    };
}
