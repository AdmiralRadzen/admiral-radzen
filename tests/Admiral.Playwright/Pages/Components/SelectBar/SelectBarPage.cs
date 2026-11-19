namespace Admiral.Playwright.Pages.Components.SelectBar;

internal sealed class SelectBarPage(IPage page) : GalleryPage(page)
{
    public ILocator Playground => Page.GetByTestId("select-bar-playground");
    public ILocator Control => Playground.Locator(".rz-selectbar");
    public ILocator Items => Control.Locator(":scope > button");
    public ILocator First => Items.Nth(0);
    public ILocator Second => Items.Nth(1);
    public ILocator Blocked => Items.Nth(2);
    public ILocator Result => Playground.Locator("output");
    public ILocator Dimension => Playground.GetByLabel("Dimension", new() { Exact = true });
    public ILocator Appearance => Playground.GetByLabel("Appearance", new() { Exact = true });

    public async Task InitializeAsync(string route, bool native = false)
    {
        await NavigateAsync("/components/" + route);
        if (native)
        {
            await Page.Locator("[data-doc-tab=theme]").ClickAsync();
            await Playground.Locator(".rz-selectbar:not(.admiral-segmented-control):not(.admiral-content-switcher)").WaitForAsync();
        }
        await Control.WaitForAsync();
    }

    public async Task SetAppearanceAsync(string appearance)
    {
        await Appearance.SelectOptionAsync(appearance);
        var modifier = appearance.ToLowerInvariant();
        await Playground.Locator(appearance == "Default"
            ? ".rz-selectbar:not(.admiral-content-switcher--primary):not(.admiral-segmented-control--outlined):not(.admiral-segmented-control--filled)"
            : $".rz-selectbar[class*='--{modifier}']").WaitForAsync();
    }

    public async Task ToggleAsync(string name, bool value = true)
    {
        await Playground.GetByLabel(name, new() { Exact = true }).SetCheckedAsync(value);
        if (name == "Multiple")
        {
            await Playground.Locator(value ? "[role=toolbar]" : "[role=radiogroup]").WaitForAsync();
        }
        else if (name == "Icon only")
        {
            await First.Locator(value ? ":scope.rz-button-icon-only" : ":scope.rz-button-text-only").WaitForAsync();
        }
    }

    public async Task FocusWithKeyboardAsync()
    {
        await Page.Keyboard.PressAsync("Tab");
        await Control.FocusAsync();
    }

    public static Task<SelectBarStyle> StyleAsync(ILocator item) => item.ReadSnapshotAsync<SelectBarStyle>("""
        e => {
            const s = getComputedStyle(e), r = e.getBoundingClientRect(), p = e.parentElement;
            const pr = p.getBoundingClientRect(), ps = getComputedStyle(p), next = e.nextElementSibling?.getBoundingClientRect();
            const icon = e.querySelector('.rzi');
            return { background: s.backgroundColor, color: s.color, border: s.borderColor,
                outlineStyle: s.outlineStyle, outlineWidth: parseFloat(s.outlineWidth), outlineOffset: parseFloat(s.outlineOffset),
                shadow: s.boxShadow, height: r.height, width: r.width, fontSize: parseFloat(s.fontSize),
                iconSize: icon?.getBoundingClientRect().width ?? 0, gap: next ? next.left - r.right : 0,
                focusClearance: ps.overflow === 'hidden' ? Math.min(r.left - pr.left - parseFloat(ps.borderLeftWidth),
                    r.top - pr.top - parseFloat(ps.borderTopWidth), pr.bottom - r.bottom - parseFloat(ps.borderBottomWidth)) : 1000 };
        }
        """);
}
