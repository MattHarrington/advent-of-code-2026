width => {
    const issues = [];
    const root = document.documentElement;
    const bounds = element => element.getBoundingClientRect();
    const label = element => element.getAttribute("aria-label") ||
        element.innerText.trim().slice(0, 40) || element.tagName;

    // Check both the mobile layout viewport and the actual page width. Hiding
    // horizontal overflow on the body must not hide off-screen controls.
    if (root.clientWidth !== width || root.scrollWidth > width)
        issues.push(`Expected ${width}px, layout ${root.clientWidth}px, content ${root.scrollWidth}px`);

    const controls = document.querySelectorAll(":is(header, main) :is(a, button, select, textarea, .file-button)");
    const content = document.querySelectorAll("h1, main h2, main p, .progress, .tile-label, output, .factor, .waypoint, th, td, .display-summary, meter, .display-groups dt, .display-groups dd span");
    for (const element of [...controls, ...content]) {
        const box = bounds(element);
        if (!box.width || !box.height || box.left < -1 || box.right > width + 1)
            issues.push(`Hidden or outside viewport: ${label(element)}`);

        // Visible font overhang (especially in large headings) isn't clipping.
        const style = getComputedStyle(element);
        if (!element.matches("textarea, .file-button") && element.clientWidth &&
            ((style.overflowX !== "visible" && element.scrollWidth > element.clientWidth + 1) ||
             (style.overflowY !== "visible" && element.scrollHeight > element.clientHeight + 1)))
            issues.push(`Clipped content: ${label(element)}`);
    }

    // Native select controls don't expose clipped option text via scrollWidth.
    // Measure the natural width needed for all options, including the arrow.
    for (const select of document.querySelectorAll("select")) {
        const probe = select.cloneNode(false);
        for (const option of select.options)
            probe.append(option.cloneNode(true));
        probe.style.cssText = "position:absolute; visibility:hidden; width:max-content; max-width:none";
        select.after(probe);
        if (bounds(probe).width > bounds(select).width + 1)
            issues.push(`Clipped selection: options need ${bounds(probe).width}px, have ${bounds(select).width}px`);
        probe.remove();
    }

    function checkOverlap(elements) {
        for (let i = 0; i < elements.length; i++) {
            const a = bounds(elements[i]);
            for (let j = i + 1; j < elements.length; j++) {
                const b = bounds(elements[j]);
                if (Math.min(a.right, b.right) - Math.max(a.left, b.left) > 1 &&
                    Math.min(a.bottom, b.bottom) - Math.max(a.top, b.top) > 1)
                    issues.push(`Overlap: ${label(elements[i])} and ${label(elements[j])}`);
            }
        }
    }
    checkOverlap(controls);
    checkOverlap(document.querySelectorAll(".panel"));
    for (const row of document.querySelectorAll(".bar, main .row, .route-preview, .factors, .display-groups, .display-groups dd"))
        checkOverlap(row.children);

    const tiles = [...document.querySelectorAll(".tile")];
    if (tiles.length) {
        const columns = tiles.filter(tile => bounds(tile).top === bounds(tiles[0]).top).length;
        if (columns !== (width <= 820 ? 2 : width <= 1050 ? 3 : 4))
            issues.push(`Unexpected calendar column count: ${columns}`);
    }
    const input = document.querySelector(".input-panel");
    if (input) {
        const editor = bounds(input);
        const answers = bounds(document.querySelector(".answers"));
        if (width <= 820 ? answers.top < editor.bottom : answers.left < editor.right)
            issues.push("Expected answers below the input on small screens and beside it on desktop");
    }
    return issues;
}
