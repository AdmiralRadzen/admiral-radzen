const connectedMenus = new WeakSet();

// Radzen's first input is aria-hidden; focus the exposed checkbox instead.
export function focusFirstCheckbox(menu, trigger) {
    if (menu && !connectedMenus.has(menu)) {
        connectedMenus.add(menu);
        menu.addEventListener('keydown', event => {
            if (event.key !== 'Escape') return;
            // In WASM Radzen can unmount lazy content before Blazor receives
            // the bubbling key event. Restore focus after that close completes.
            requestAnimationFrame(() => {
                const active = document.activeElement;
                if (trigger?.isConnected && !trigger.disabled &&
                    (active === document.body || menu.contains(active))) {
                    trigger.focus({ preventScroll: true });
                }
            });
        }, true);
    }
    menu?.querySelector('[role="checkbox"]:not([aria-disabled="true"])')?.focus({ preventScroll: true });
}
