using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.Typography;

[Category("Interactions")]
public sealed class TypographyTests : GalleryTest
{
    [TestCase("admiral", false)]
    [TestCase("admiral-dark", false)]
    [TestCase("admiral", true)]
    [TestCase("admiral-dark", true)]
    public async Task LongWordsStayInsideThePreviewAsync(string theme, bool direct)
    {
        await StartPageAsync(theme, "en", width: 390, height: 900);
        await new GalleryPage(Page).NavigateAsync("/components/typography");
        if (direct)
        {
            await Page.Locator("[data-doc-tab=theme]").ClickAsync();
            await Assertions.Expect(Page.Locator("[data-doc-tab=theme]")).ToHaveAttributeAsync("aria-pressed", "true");
        }

        var demo = Page.Locator(".admiral-component-playground").First;
        var preview = demo.Locator(".admiral-component-playground__preview");
        var text = preview.Locator(direct ? "h3" : "p");
        var input = demo.GetByRole(AriaRole.Textbox);
        var word = new string('W', 90);
        await input.FillAsync(word);
        await input.PressAsync("Tab");
        await Assertions.Expect(text).ToHaveTextAsync(word);
        await Assertions.Expect(text).ToHaveCSSAsync("overflow-wrap", "anywhere");
        Assert.That((await text.GetBoundsAsync()).Width, Is.LessThanOrEqualTo((await preview.GetBoundsAsync()).Width));
        var bodyFont = await Page.Locator("body").GetCssAsync("font-family");
        Assert.That(bodyFont, Does.Contain("sans-serif"));
        await Assertions.Expect(text).ToHaveCSSAsync("font-family", bodyFont);
        if (!direct)
        {
            await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Skeleton" }).CheckAsync();
            await Assertions.Expect(text).ToHaveCSSAsync("color", "rgba(0, 0, 0, 0)");
        }
    }
}
