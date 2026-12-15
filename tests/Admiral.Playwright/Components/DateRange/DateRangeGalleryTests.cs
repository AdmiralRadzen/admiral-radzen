using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.DateRange;

[Category("Interactions")]
public sealed class DateRangeGalleryTests : GalleryTest
{
    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task CalendarActionsClearBothEndpointsAndRespectVisibilityAsync(string theme)
    {
        await StartPageAsync(theme, "en", width: 390, height: 900);
        await new GalleryPage(Page).NavigateAsync("/components/date-range-picker");
        var demo = Page.Locator(".admiral-component-playground").First;
        var preview = demo.Locator(".admiral-component-playground__preview");
        var toggle = preview.GetByRole(AriaRole.Button, new() { Name = "Toggle date range calendar" });
        await toggle.ClickAsync();
        var clear = Page.GetByRole(AriaRole.Button, new() { Name = "Clear", Exact = true });
        await clear.ClickAsync();
        await Assertions.Expect(preview.GetByRole(AriaRole.Textbox)).ToHaveValueAsync("");
        await Assertions.Expect(preview.GetByRole(AriaRole.Status)).ToContainTextAsync("Start: — · End: — · Changes: 2");
        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Button bar" }).UncheckAsync();
        await toggle.ClickAsync();
        await Assertions.Expect(Page.GetByRole(AriaRole.Dialog)).ToBeVisibleAsync();
        await Assertions.Expect(clear).ToHaveCountAsync(0);
        await Page.Keyboard.PressAsync("Escape");
        var tab = Page.Locator("[data-doc-tab=theme]");
        await tab.ClickAsync();
        await Assertions.Expect(tab).ToHaveAttributeAsync("aria-pressed", "true");
        await Assertions.Expect(preview.GetByRole(AriaRole.Textbox)).ToHaveAccessibleNameAsync("Dates");
    }
}
