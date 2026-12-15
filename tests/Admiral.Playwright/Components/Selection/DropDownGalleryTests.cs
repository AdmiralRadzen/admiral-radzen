using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.Selection;

[Category("Interactions")]
public sealed class DropDownGalleryTests : GalleryTest
{
    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task CityHasAStableNameAfterSelectionAsync(string theme)
    {
        await StartPageAsync(theme, "en", width: 390, height: 900);
        await new GalleryPage(Page).NavigateAsync("/components/drop-down");
        var demo = Page.Locator(".admiral-component-playground").First;
        var preview = demo.Locator(".admiral-component-playground__preview");
        var city = preview.GetByRole(AriaRole.Combobox, new() { Name = "City", Exact = true });
        await SelectCityAsync();
        var tab = Page.Locator("[data-doc-tab=theme]");
        await tab.ClickAsync();
        await Assertions.Expect(tab).ToHaveAttributeAsync("aria-pressed", "true");
        await SelectCityAsync();

        async Task SelectCityAsync()
        {
            await city.ClickAsync();
            await Page.GetByRole(AriaRole.Option, new() { Name = "Самара" }).ClickAsync();
            await Assertions.Expect(preview.GetByRole(AriaRole.Status)).ToContainTextAsync("Самара");
            await Assertions.Expect(city).ToHaveAttributeAsync("aria-expanded", "false");
            await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Disabled" }).CheckAsync();
            await Assertions.Expect(city).ToBeDisabledAsync();
            await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Disabled" }).UncheckAsync();
        }
    }
}
