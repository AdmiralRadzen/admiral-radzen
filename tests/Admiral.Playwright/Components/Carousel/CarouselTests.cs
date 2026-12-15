using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.Carousel;

[Category("Interactions")]
public sealed class CarouselTests : GalleryTest
{
    [TestCase("admiral", false)]
    [TestCase("admiral-dark", false)]
    [TestCase("admiral", true)]
    [TestCase("admiral-dark", true)]
    public async Task KeyboardPagingAndNavigationUpdateSelectionAsync(string theme, bool direct)
    {
        await StartPageAsync(theme, "en", width: 390, height: 900);
        await new GalleryPage(Page).NavigateAsync("/components/carousel");
        if (direct)
        {
            await Page.Locator("[data-doc-tab=theme]").ClickAsync();
            await Assertions.Expect(Page.Locator("[data-doc-tab=theme]")).ToHaveAttributeAsync("aria-pressed", "true");
        }

        var demo = Page.Locator(".admiral-component-playground").First;
        var preview = demo.Locator(".admiral-component-playground__preview");
        var pager = preview.GetByRole(AriaRole.Button, new() { Name = "Go to slide 2" });
        await pager.PressAsync("Space");
        await Assertions.Expect(preview.Locator(".admiral-component-page__result")).ToContainTextAsync("SelectedIndex: 1");
        await Assertions.Expect(pager).ToHaveClassAsync(new Regex("rz-state-active"));
        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "AllowPaging" }).UncheckAsync();
        await Assertions.Expect(pager).ToBeHiddenAsync();
        await preview.GetByRole(AriaRole.Button, new() { Name = direct ? "Previous" : "Previous slide", Exact = true }).PressAsync("Enter");
        await Assertions.Expect(preview.Locator(".admiral-component-page__result")).ToContainTextAsync("SelectedIndex: 0");
    }
}
