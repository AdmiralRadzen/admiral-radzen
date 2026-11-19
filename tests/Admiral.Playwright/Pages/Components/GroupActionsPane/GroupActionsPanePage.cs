namespace Admiral.Playwright.Pages.Components.GroupActionsPane;

internal sealed class GroupActionsPanePage(IPage page, bool themeOnly = false) : GalleryPage(page)
{
    public ILocator Demo => Page.GetByTestId(themeOnly ? "group-actions-native-playground" : "group-actions-playground");
    public ILocator Pane => Demo.Locator(".admiral-group-actions-pane");
    public ILocator Actions => Pane.Locator(".admiral-group-actions-pane__actions > button");
    public ILocator Result => Demo.Locator("output");
    public ILocator Size => Page.GetByTestId(themeOnly ? "native-pane-size" : "group-pane-size");
    public ILocator SearchButton => Pane.GetByRole(AriaRole.Button, new() { NameRegex = new("^(Open search|Открыть поиск)$") });
    public ILocator SettingsButton => Pane.GetByRole(AriaRole.Button, new() { NameRegex = new("^(Settings|Настройки)$") });
    public ILocator SearchInput => Pane.Locator(".admiral-group-actions-pane__search input");
    public ILocator ColumnsButton => Pane.Locator("[aria-haspopup=dialog]");
    public ILocator Popup => Page.Locator(".admiral-group-actions-pane__popup:visible");
    public ILocator ColumnRow(string text) => Popup.Locator("label").Filter(new() { HasText = text });
    public Task SetAsync(string label, bool value) => Demo.GetByLabel(label, new() { Exact = true }).SetCheckedAsync(value);

    public async Task InitializeAsync()
    {
        await NavigateAsync("/components/action-bar");
        if (themeOnly)
        {
            await Page.Locator("[data-doc-tab=theme]").ClickAsync();
        }
        await Pane.WaitForAsync();
    }
}
