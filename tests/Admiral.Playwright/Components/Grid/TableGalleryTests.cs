using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.Grid;

[Category("Interactions")]
public sealed class TableGalleryTests : GalleryTest
{
    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task NarrowTablesKeepScrollingInsideThePreviewAsync(string theme)
    {
        await StartPageAsync(theme, "en", width: 390, height: 900);
        await new GalleryPage(Page).NavigateAsync("/tables");
        var demo = Page.Locator(".admiral-component-playground").First;
        var preview = demo.Locator(".admiral-component-playground__preview");
        await CheckScrollAsync(Page.GetByTestId("table-playground-scroll"));
        var tab = Page.Locator("[data-doc-tab=theme]");
        await tab.ClickAsync();
        await Assertions.Expect(tab).ToHaveAttributeAsync("aria-pressed", "true");
        await CheckScrollAsync(preview.Locator(".rz-data-grid-data"));
        var beneficiary = preview.GetByRole(AriaRole.Columnheader, new() { Name = "Beneficiary" });
        Assert.That((await beneficiary.GetBoundsAsync()).Width, Is.GreaterThanOrEqualTo(150));

        async Task CheckScrollAsync(ILocator scroller)
        {
            await scroller.WaitForAsync();
            Assert.That(await scroller.EvaluateAsync<double>("e => { e.scrollLeft = 100; return e.scrollLeft; }"), Is.Positive);
            Assert.That(await preview.EvaluateAsync<bool>("e => e.scrollWidth <= e.clientWidth + 1"), Is.True);
        }
    }
}
