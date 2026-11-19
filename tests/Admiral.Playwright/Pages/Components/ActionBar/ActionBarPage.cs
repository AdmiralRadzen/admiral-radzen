namespace Admiral.Playwright.Pages.Components.ActionBar;

internal sealed class ActionBarPage(IPage page) : GalleryPage(page)
{
    public ILocator NativeToolbar => Page.GetByTestId("action-bar-native");
    public ILocator NativeAction => NativeToolbar.Locator(":scope > button");
    public ILocator NativeToggle => NativeToolbar.Locator(".rz-splitbutton-menubutton");
    public ILocator NativePopup => Page.Locator(".rz-splitbutton-menu:visible");
    public ILocator NativeResult => NativeToolbar.Locator("..").Locator("output");
    public ILocator NativeControls => NativeToolbar.Locator("..").Locator("..").Locator(".admiral-component-controls");

    public async Task InitializeDirectAsync()
    {
        await NavigateAsync("/components/action-bar");
        await Page.Locator("[data-doc-tab=theme]").ClickAsync();
        await NativeAction.Locator("svg").WaitForAsync();
    }

    public ILocator Toolbar =>
        Page.GetByRole(
            AriaRole.Toolbar,
            new PageGetByRoleOptions { Name = "Действия с документом", Exact = true });
    public ILocator Actions => Toolbar.Locator(":scope > button");
    public ILocator OverflowButton =>
        Toolbar.GetByRole(
            AriaRole.Button,
            new LocatorGetByRoleOptions { Name = "Ещё действия", Exact = true });

    public Task<IReadOnlyList<string>> GetMenuTextsAsync() =>
        Page.Locator("[role=\"menuitem\"] .admiral-menu-item__text").AllTextContentsAsync();

    public async Task WaitForMenuFocusAsync()
    {
        await Page.GetByRole(AriaRole.Menu).WaitForAsync();
        await Page.WaitForFunctionAsync("() => document.activeElement?.closest('[role=\"menu\"]')");
    }

    public async Task InitializeAsync()
    {
        await Page.SetViewportSizeAsync(1440, 1000);
        await NavigateAsync("/components/action-bar");
        await Toolbar.WaitForAsync();
    }

    public async Task SetWidthAsync(int value)
    {
        await Page.Locator(".action-bar-demo-host").EvaluateAsync("(element, value) => element.style.width = value + 'px'", value);
    }

    public Task SetToolbarStyleAsync(string style) =>
        Toolbar.EvaluateAsync("(element, style) => element.style.cssText = style", style);

    public async Task ExpectVisibleActionCountAsync(int value)
    {
        await Assertions.Expect(Page.Locator(".admiral-action-bar--adaptive > button")).ToHaveCountAsync(value);
    }
}
