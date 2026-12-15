using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.Divider;

[Category("Interactions")]
public sealed class DividerTests : GalleryTest
{
    [TestCase("admiral", false)]
    [TestCase("admiral-dark", false)]
    [TestCase("admiral", true)]
    [TestCase("admiral-dark", true)]
    public async Task OrientationAndThicknessFollowControlsAsync(string theme, bool direct)
    {
        await StartPageAsync(theme, "en", width: 390, height: 900);
        await new GalleryPage(Page).NavigateAsync("/components/divider");
        if (direct)
        {
            await Page.Locator("[data-doc-tab=theme]").ClickAsync();
            await Assertions.Expect(Page.Locator("[data-doc-tab=theme]")).ToHaveAttributeAsync("aria-pressed", "true");
        }

        var demo = Page.Locator(".admiral-component-playground").First;
        var preview = demo.Locator(".admiral-component-playground__preview");
        var separator = preview.GetByRole(AriaRole.Separator);
        await Assertions.Expect(separator).ToHaveAttributeAsync("aria-orientation", "horizontal");
        await demo.GetByRole(AriaRole.Combobox, new() { Name = "Size" }).SelectOptionAsync("Small");
        await Assertions.Expect(separator).ToHaveCSSAsync("height", "1px");
        if (direct)
        {
            await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Vertical" }).CheckAsync();
        }
        else
        {
            await demo.GetByRole(AriaRole.Combobox, new() { Name = "Orientation" }).SelectOptionAsync("Vertical");
        }
        await Assertions.Expect(separator).ToHaveAttributeAsync("aria-orientation", "vertical");
        await Assertions.Expect(separator).ToHaveCSSAsync("width", "1px");
        await demo.GetByRole(AriaRole.Combobox, new() { Name = "Size" }).SelectOptionAsync("Medium");
        await Assertions.Expect(separator).ToHaveCSSAsync("width", "2px");
    }
}
