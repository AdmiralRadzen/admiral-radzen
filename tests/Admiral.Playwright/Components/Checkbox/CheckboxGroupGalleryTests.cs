using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.Checkbox;

[Category("Interactions")]
public sealed class CheckboxGroupGalleryTests : GalleryTest
{
    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task PartialSelectionIsMixedBeforeSelectAllAsync(string theme)
    {
        await StartPageAsync(theme, "en", width: 390, height: 900);
        await new GalleryPage(Page).NavigateAsync("/components/checkbox-group");
        var demo = Page.Locator(".admiral-component-playground").First;
        var preview = demo.Locator(".admiral-component-playground__preview");
        var parent = preview.GetByRole(AriaRole.Checkbox, new() { Name = "Cities" });
        var child = preview.GetByRole(AriaRole.Checkbox, new() { Name = "Moscow" });
        await CheckSelectionAsync();
        var tab = Page.Locator("[data-doc-tab=theme]");
        await tab.ClickAsync();
        await Assertions.Expect(tab).ToHaveAttributeAsync("aria-pressed", "true");
        await CheckSelectionAsync();

        async Task CheckSelectionAsync()
        {
            await child.PressAsync("Space");
            await Assertions.Expect(parent).ToHaveAttributeAsync("aria-checked", "mixed");
            await parent.PressAsync("Space");
            await Assertions.Expect(preview).ToContainTextAsync("4 of 4");
            await parent.PressAsync("Space");
            await Assertions.Expect(preview).ToContainTextAsync("0 of 4");
        }
    }
}
