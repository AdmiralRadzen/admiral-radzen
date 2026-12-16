using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.Select;

[Category("Interactions")]
public sealed class SelectGalleryTests : GalleryTest
{
    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task DirectSelectionRetainsMultipleValuesAndSizesAsync(string theme)
    {
        await StartPageAsync(theme, "en", width: 390, height: 900);
        await new GalleryPage(Page).NavigateAsync("/components/select");
        var demo = Page.Locator(".admiral-component-playground").First;
        var preview = demo.Locator(".admiral-component-playground__preview");
        var tab = Page.Locator("[data-doc-tab=theme]");
        await tab.ClickAsync();
        await Assertions.Expect(tab).ToHaveAttributeAsync("aria-pressed", "true");
        var size = demo.GetByRole(AriaRole.Combobox, new() { Name = "Theme size" });
        var field = preview.Locator(".rz-dropdown[role=combobox]");
        foreach (var (option, height) in new[] { ("s", 32), ("m", 40), ("xl", 56) })
        {
            await size.SelectOptionAsync(option);
            await Assertions.Expect(field).ToHaveCSSAsync("height", $"{height}px");
        }

        var multiple = demo.GetByRole(AriaRole.Checkbox, new() { Name = "Multiple" });
        await multiple.CheckAsync();
        await Assertions.Expect(field).ToHaveAccessibleNameAsync("Cities");
        await field.ClickAsync();
        var kazan = Page.GetByRole(AriaRole.Option, new() { Name = "Kazan" });
        await kazan.ClickAsync();
        await Assertions.Expect(kazan).ToHaveAttributeAsync("aria-selected", "true");
        await Page.GetByRole(AriaRole.Option, new() { Name = "Moscow" }).ClickAsync();
        await Assertions.Expect(kazan).ToHaveAttributeAsync("aria-selected", "true");
        await Page.Keyboard.PressAsync("Escape");
        await Assertions.Expect(kazan).ToBeHiddenAsync();
        await multiple.UncheckAsync();
        await Assertions.Expect(field).ToHaveAccessibleNameAsync("City");
        await Assertions.Expect(field).ToContainTextAsync("Moscow");
    }
}
