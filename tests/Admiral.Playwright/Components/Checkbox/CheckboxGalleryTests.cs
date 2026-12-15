using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.Checkbox;

[Category("Interactions")]
public sealed class CheckboxGalleryTests : GalleryTest
{
    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task SpaceChangesValueOnceInEachExampleAsync(string theme)
    {
        await StartPageAsync(theme, "en", width: 390, height: 900);
        await new GalleryPage(Page).NavigateAsync("/components/checkbox");
        var demo = Page.Locator(".admiral-component-playground").First;
        var preview = demo.Locator(".admiral-component-playground__preview");
        var control = preview.GetByRole(AriaRole.Checkbox);
        await ToggleAsync();
        var tab = Page.Locator("[data-doc-tab=theme]");
        await tab.ClickAsync();
        await Assertions.Expect(tab).ToHaveAttributeAsync("aria-pressed", "true");
        await ToggleAsync();

        async Task ToggleAsync()
        {
            await Assertions.Expect(control).ToHaveAttributeAsync("aria-checked", "false");
            await control.PressAsync("Space");
            await Assertions.Expect(control).ToHaveAttributeAsync("aria-checked", "true");
            await Assertions.Expect(preview.GetByRole(AriaRole.Status)).ToContainTextAsync("Changes: 1");
        }
    }
}
