using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.Breadcrumbs;

[Category("Interactions")]
public sealed class BreadcrumbsTests : GalleryTest
{
    [TestCase("admiral", "l", "16px", "20px", "20px")]
    [TestCase("admiral", "m", "14px", "16px", "16px")]
    [TestCase("admiral", "s", "12px", "16px", "16px")]
    [TestCase("admiral-dark", "l", "16px", "20px", "20px")]
    [TestCase("admiral-dark", "m", "14px", "16px", "16px")]
    [TestCase("admiral-dark", "s", "12px", "16px", "16px")]
    public async Task SizeAppliesToLinksCurrentLabelAndIconsAsync(
        string theme, string size, string fontSize, string lineHeight, string iconSize)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/components/breadcrumbs");
        var demo = Page.GetByTestId("breadcrumb-demo");
        var trail = demo.GetByRole(AriaRole.Navigation, new() { Name = "Page path" });
        await demo.GetByRole(AriaRole.Combobox, new() { Name = "Size" }).SelectOptionAsync(size);

        var home = trail.GetByRole(AriaRole.Link, new() { Name = "Home" });
        var current = trail.Locator("[aria-current=page]");
        await Assertions.Expect(current).ToHaveCountAsync(1);
        await Assertions.Expect(trail.GetByRole(AriaRole.Link)).ToHaveCountAsync(2);
        await Assertions.Expect(home).ToHaveCSSAsync("font-size", fontSize);
        await Assertions.Expect(home).ToHaveCSSAsync("line-height", lineHeight);
        await Assertions.Expect(home.Locator("svg")).ToHaveCSSAsync("width", iconSize);
        await Assertions.Expect(current).ToHaveCSSAsync("font-size", fontSize);
        await Assertions.Expect(current).ToHaveCSSAsync("line-height", lineHeight);
        var currentColor = theme == "admiral" ? "rgb(37, 38, 41)" : "rgb(227, 229, 231)";
        await Assertions.Expect(current).ToHaveCSSAsync("color", currentColor);
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task LongCurrentItemWrapsWithoutOverflowOrShrinkingTheSeparatorAsync(string theme)
    {
        await StartPageAsync(theme, "en", width: 320, height: 850);
        await new GalleryPage(Page).NavigateAsync("/components/breadcrumbs");
        var demo = Page.GetByTestId("breadcrumb-demo");
        var trail = demo.GetByRole(AriaRole.Navigation, new() { Name = "Page path" });
        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Long name" }).CheckAsync();
        var current = trail.Locator("[aria-current=page]");
        await Assertions.Expect(current).ToHaveTextAsync(
            "ADM-1042-InternationalTransactionArchiveDocumentationAndAccessSettings");

        Assert.That(await trail.EvaluateAsync<bool>("""
            nav => {
              const list = nav.querySelector('ol');
              const last = list.lastElementChild;
              const label = last.lastElementChild;
              const firstBounds = list.firstElementChild.getBoundingClientRect();
              const lastBounds = last.getBoundingClientRect();
              return nav.scrollWidth <= nav.clientWidth + 1
                && list.scrollWidth <= list.clientWidth + 1
                && document.documentElement.scrollWidth <= window.innerWidth + 1
                && lastBounds.top > firstBounds.top
                && label.clientHeight > parseFloat(getComputedStyle(label).lineHeight)
                && getComputedStyle(last, '::before').width === '20px';
            }
            """), Is.True, "The current item fits a new row with its full-size divider and wraps its label");
    }

    [TestCase("admiral", "rgb(0, 70, 226)", "rgb(1, 50, 176)")]
    [TestCase("admiral-dark", "rgb(82, 144, 255)", "rgb(104, 159, 255)")]
    public async Task LinkedCurrentItemHasHoverPressedAndKeyboardNavigationAsync(string theme, string hover, string pressed)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/components/breadcrumbs");
        var demo = Page.GetByTestId("breadcrumb-demo");
        var trail = demo.GetByRole(AriaRole.Navigation, new() { Name = "Page path" });
        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Link the current page" }).CheckAsync();
        var current = trail.GetByRole(AriaRole.Link, new() { Name = "Tabs" });

        await current.HoverAsync();
        await Assertions.Expect(current).ToHaveCSSAsync("color", hover);
        await Page.Mouse.DownAsync();
        await Assertions.Expect(current).ToHaveCSSAsync("color", pressed);
        await Page.Mouse.MoveAsync(0, 0);
        await Page.Mouse.UpAsync();

        await trail.GetByRole(AriaRole.Link, new() { Name = "Home" }).PressAsync("Tab");
        await Assertions.Expect(trail.GetByRole(AriaRole.Link, new() { Name = "Components" })).ToBeFocusedAsync();
        await Page.Keyboard.PressAsync("Tab");
        await Assertions.Expect(current).ToBeFocusedAsync();
        await Assertions.Expect(current).ToHaveCSSAsync("outline-style", "solid");
        await Assertions.Expect(current).ToHaveCSSAsync("outline-offset", "-2px");
        await Page.Keyboard.PressAsync("Enter");
        await Assertions.Expect(Page).ToHaveURLAsync(BaseUrl.TrimEnd('/') + "/components/tabs");
    }
}
