using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.Icon;

[Category("Interactions")]
public sealed class IconGalleryTests : GalleryTest
{
    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task BothAdaptersRenderTheSizedSearchSvgAsync(string theme)
    {
        await StartPageAsync(theme, "en", width: 390, height: 900);
        await new GalleryPage(Page).NavigateAsync("/icons");
        var demo = Page.Locator(".admiral-component-playground").First;
        var preview = demo.Locator(".admiral-component-playground__preview");
        var svg = preview.Locator("[data-admiral-icon-loaded='system/search-outline'] svg");
        var size = demo.GetByRole(AriaRole.Combobox, new() { Name = "Size" });
        foreach (var (option, pixels) in new[] { ("Small", 16), ("Medium", 20), ("Large", 24), ("ExtraLarge", 32) })
        {
            await size.SelectOptionAsync(option);
            await CheckIconAsync(pixels);
        }
        var tab = Page.Locator("[data-doc-tab=theme]");
        await tab.ClickAsync();
        await Assertions.Expect(tab).ToHaveAttributeAsync("aria-pressed", "true");
        await CheckIconAsync(32);

        async Task CheckIconAsync(int pixels)
        {
            await Assertions.Expect(svg).ToHaveCSSAsync("width", $"{pixels}px");
            await Assertions.Expect(svg).ToHaveCSSAsync("height", $"{pixels}px");
            await Assertions.Expect(svg.Locator("path").First).ToBeVisibleAsync();
        }
    }
}
