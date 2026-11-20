export function revealActiveStep(strip) {
    const active = strip?.querySelector(':scope > [aria-current="step"]');
    if (!active) return;

    const viewport = strip.getBoundingClientRect();
    const step = active.getBoundingClientRect();
    // Scroll the strip itself. scrollIntoView could also move the page.
    if (step.left < viewport.left) strip.scrollLeft += step.left - viewport.left;
    else if (step.right > viewport.right) strip.scrollLeft += step.right - viewport.right;
}
