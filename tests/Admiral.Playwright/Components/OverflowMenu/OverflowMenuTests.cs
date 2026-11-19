using Admiral.Playwright.Components.MultiButton;
using Admiral.Playwright.Pages;
using Admiral.Playwright.Pages.Components.MenuAction;

namespace Admiral.Playwright.Components.OverflowMenu;

[Category("Button")]
public sealed class OverflowMenuTests : MenuActionTestBase
{
    [TestCase("admiral", false)]
    [TestCase("admiral", true)]
    [TestCase("admiral-dark", false)]
    [TestCase("admiral-dark", true)]
    public Task KeyboardSelectionAndDisabledAsync(string theme, bool themeOnly) =>
        VerifyKeyboardSelectionDisabledAsync(theme, "/components/overflow-menu", themeOnly);

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public Task DisablingAnOpenMenuClosesItAsync(string theme) =>
        VerifyDisableFromOpenMenuAsync(theme, "/components/overflow-menu");

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task CompactDimensionsMatchIconPlacementAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/components/menu");
        await Page.GetByLabel(new Regex("^Trigger")).SelectOptionAsync("Overflow");
        var trigger = Page.Locator(".admiral-component-playground__preview .admiral-menu__trigger button").First;
        foreach (var (dimension, icon, margin) in new[] { ("S", 16, 4), ("M", 20, 6), ("L", 24, 6), ("Xl", 24, 6) })
        {
            await Page.GetByLabel(new Regex("^Dimension")).SelectOptionAsync(dimension);
            await Assertions.Expect(trigger).ToHaveCSSAsync("width", $"{icon}px");
            await Assertions.Expect(trigger).ToHaveCSSAsync("height", $"{icon}px");
            await Assertions.Expect(trigger).ToHaveCSSAsync("margin-left", $"{margin}px");
            await Assertions.Expect(trigger.Locator("svg")).ToHaveCSSAsync("width", $"{icon}px");
            var slot = await trigger.Locator("..").GetBoundsAsync();
            Assert.That(slot.Width, Is.EqualTo(icon + 2 * margin).Within(1));
            Assert.That(slot.Height, Is.EqualTo(icon + 2 * margin).Within(1));
        }
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task CircularHoverPressExpandedAndKeyboardFocusAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        var gallery = new MenuActionPage(Page, "/components/overflow-menu");
        await gallery.InitializeAsync();
        var highlight = gallery.Toggle.Locator(".admiral-overflow-menu__highlight");
        await Page.Mouse.MoveAsync(0, 0);
        await Assertions.Expect(highlight).ToHaveCSSAsync("border-radius", "50%");
        await Assertions.Expect(highlight).ToHaveCSSAsync("background-color", "rgba(0, 0, 0, 0)");
        await gallery.Toggle.HoverAsync();
        var hover = await highlight.GetCssAsync("background-color");
        Assert.That(hover, Is.Not.EqualTo("rgba(0, 0, 0, 0)"));
        await Page.Mouse.DownAsync();
        Assert.That(await highlight.GetCssAsync("background-color"), Is.Not.EqualTo(hover));
        await Page.Mouse.MoveAsync(0, 0);
        await Page.Mouse.UpAsync();
        await gallery.Toggle.ClickAsync();
        await Assertions.Expect(gallery.Popup).ToBeVisibleAsync();
        await Page.Mouse.MoveAsync(0, 0);
        await Assertions.Expect(highlight).Not.ToHaveCSSAsync("background-color", "rgba(0, 0, 0, 0)");
        await Page.Keyboard.PressAsync("Escape");
        await Assertions.Expect(gallery.Toggle).ToBeFocusedAsync();
        await Assertions.Expect(gallery.Toggle).ToHaveCSSAsync("outline-width", "2px");
        await Assertions.Expect(highlight).ToHaveCSSAsync("background-color", "rgba(0, 0, 0, 0)");
        await gallery.SetAsync("Disabled", true);
        await gallery.Toggle.HoverAsync(new() { Force = true });
        await Assertions.Expect(highlight).ToHaveCSSAsync("background-color", "rgba(0, 0, 0, 0)");
    }

    [TestCase("admiral", false)]
    [TestCase("admiral", true)]
    [TestCase("admiral-dark", false)]
    [TestCase("admiral-dark", true)]
    public async Task ChangingOrientationUpdatesRenderedSvgAsync(string theme, bool themeOnly)
    {
        await StartPageAsync(theme, "en");
        var gallery = new MenuActionPage(Page, "/components/overflow-menu", themeOnly);
        await gallery.InitializeAsync();
        var icon = gallery.Main.Locator("[data-admiral-icon-loaded]").First;
        await Assertions.Expect(icon).ToHaveAttributeAsync("data-admiral-icon-loaded", "system/more-horizontal-outline");
        var horizontal = await gallery.Main.ScreenshotAsync();
        await gallery.SetAsync("Vertical icon", true);
        await Assertions.Expect(icon).ToHaveAttributeAsync("data-admiral-icon-loaded", "system/more-vertical-outline");
        var vertical = await gallery.Main.ScreenshotAsync(new() { Path = $"{Output}/{theme}-{themeOnly}-vertical.png" });
        Assert.That((await ScreenshotComparer.CompareAsync(Page, horizontal, vertical))?.Changed, Is.GreaterThan(5));
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task CheckableItemKeepsMenuOpenAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        var gallery = new MenuActionPage(Page, "/components/overflow-menu");
        await gallery.InitializeAsync();
        await gallery.Toggle.ClickAsync();
        var pin = gallery.Popup.GetByRole(AriaRole.Menuitemcheckbox, new() { Name = "Pin", Exact = true });
        await pin.FocusAsync();
        await Page.Keyboard.PressAsync("Space");
        await Assertions.Expect(pin).ToHaveAttributeAsync("aria-checked", "true");
        await Assertions.Expect(gallery.Popup).ToBeVisibleAsync();
        await Assertions.Expect(gallery.Result).ToContainTextAsync("Checked: True");
        await Page.Keyboard.PressAsync("Space");
        await Assertions.Expect(pin).ToHaveAttributeAsync("aria-checked", "false");
        await Assertions.Expect(gallery.Result).ToContainTextAsync("Checked: False");
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task DirectRadzenRetainsNativeDimensionsAndBusyStateAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        var gallery = new MenuActionPage(Page, "/components/overflow-menu", true);
        await gallery.InitializeAsync();
        foreach (var (dimension, height) in new[] { ("S", 32), ("M", 40), ("L", 48), ("Xl", 56) })
        {
            await gallery.SelectAsync("Dimension", dimension);
            await Assertions.Expect(gallery.Main).ToHaveCSSAsync("height", $"{height}px");
        }
        await gallery.SetAsync("IsBusy", true);
        await Assertions.Expect(gallery.Main).ToBeDisabledAsync();
        await Assertions.Expect(gallery.Toggle).ToBeDisabledAsync();
        await gallery.Toggle.EvaluateAsync("e => e.click()");
        await Assertions.Expect(gallery.Popup).ToHaveCountAsync(0);
        await gallery.SetAsync("IsBusy", false);
        await gallery.Toggle.ClickAsync();
        await Assertions.Expect(gallery.Popup).ToBeVisibleAsync();
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public Task PopupFitsSmallViewportAsync(string theme) => VerifySmallViewportAsync(theme, "/components/overflow-menu");

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task IconAppearancesAndDisabledColorsAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        var gallery = new MenuActionPage(Page, "/components/overflow-menu");
        await gallery.InitializeAsync();
        foreach (var (appearance, light, dark) in new[]
        {
            ("Primary", "rgb(0, 98, 255)", "rgb(57, 132, 255)"),
            ("Secondary", "rgb(116, 118, 123)", "rgb(130, 134, 139)"),
            ("Danger", "rgb(217, 32, 32)", "rgb(234, 60, 60)")
        })
        {
            await gallery.SelectAsync("Appearance", appearance);
            await Assertions.Expect(gallery.Main).ToHaveCSSAsync("color", theme == "admiral" ? light : dark);
            await gallery.SetAsync("Disabled", true);
            await Assertions.Expect(gallery.Main).ToHaveCSSAsync("color", theme == "admiral" ? "rgb(178, 181, 184)" : "rgb(81, 83, 87)");
            await gallery.SetAsync("Disabled", false);
        }
    }
}
