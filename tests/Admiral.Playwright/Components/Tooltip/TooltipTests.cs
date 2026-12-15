using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.Tooltip;

[Category("Interactions")]
public sealed class TooltipTests : GalleryTest
{
    [TestCase("admiral", false)]
    [TestCase("admiral-dark", false)]
    [TestCase("admiral", true)]
    [TestCase("admiral-dark", true)]
    public async Task KeyboardFocusOpensAndEscapeDismissesAsync(string theme, bool direct)
    {
        await StartPageAsync(theme, "en", width: 390, height: 900);
        await new GalleryPage(Page).NavigateAsync("/components/tooltip");
        if (direct)
        {
            await Page.Locator("[data-doc-tab=theme]").ClickAsync();
            await Assertions.Expect(Page.Locator("[data-doc-tab=theme]")).ToHaveAttributeAsync("aria-pressed", "true");
        }

        var demo = Page.Locator(".admiral-component-playground").First;
        var preview = demo.Locator(".admiral-component-playground__preview");
        var target = preview.GetByRole(AriaRole.Button);
        await target.FocusAsync();
        var tooltip = Page.Locator(".rz-tooltip:visible");
        await Assertions.Expect(tooltip).ToContainTextAsync("Helpful details");
        if (!direct)
        {
            await Assertions.Expect(target).ToHaveAttributeAsync("aria-describedby", new Regex(".+"));
        }
        await target.PressAsync("Escape");
        await Assertions.Expect(tooltip).ToHaveCountAsync(0);
        await Assertions.Expect(target).ToBeFocusedAsync();
    }
}
