using Admiral.Playwright.Components.MultiButton;
using Admiral.Playwright.Pages.Components.MenuAction;

namespace Admiral.Playwright.Components.MenuButton;

[Category("Button")]
public sealed class MenuButtonTests : MenuActionTestBase
{
    [TestCase("admiral", false)]
    [TestCase("admiral", true)]
    [TestCase("admiral-dark", false)]
    [TestCase("admiral-dark", true)]
    public Task KeyboardSelectionAndDisabledAsync(string theme, bool themeOnly) =>
        VerifyKeyboardSelectionDisabledAsync(theme, "/components/menu-button", themeOnly);

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public Task DisablingAnOpenMenuClosesItAsync(string theme) =>
        VerifyDisableFromOpenMenuAsync(theme, "/components/menu-button");

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task ChevronReflectsExpandedStateAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        var gallery = new MenuActionPage(Page, "/components/menu-button");
        await gallery.InitializeAsync();
        var arrow = gallery.Toggle.Locator(".admiral-icon").Last;
        var closed = await arrow.GetCssAsync("transform");
        await gallery.Toggle.ClickAsync();
        await Assertions.Expect(gallery.Toggle).ToHaveAttributeAsync("aria-expanded", "true");
        await Assertions.Expect(arrow).Not.ToHaveCSSAsync("transform", closed);
        await gallery.CloseOutsideAsync();
        await Assertions.Expect(arrow).ToHaveCSSAsync("transform", closed);
    }

    [TestCase("admiral", false)]
    [TestCase("admiral", true)]
    [TestCase("admiral-dark", false)]
    [TestCase("admiral-dark", true)]
    public async Task DimensionsAppearancesAndLoadingAsync(string theme, bool themeOnly)
    {
        await StartPageAsync(theme, "en");
        var gallery = new MenuActionPage(Page, "/components/menu-button", themeOnly);
        await gallery.InitializeAsync();
        foreach (var (dimension, height) in new[] { ("S", 32), ("M", 40), ("L", 48), ("Xl", 56) })
        {
            await gallery.SelectAsync("Dimension", dimension);
            await Assertions.Expect(gallery.Main).ToHaveCSSAsync("height", $"{height}px");
        }

        foreach (var appearance in new[] { "Primary", "Secondary", "Tertiary", "Ghost", "White", "Danger", "Success" })
        {
            await gallery.SelectAsync("Appearance", appearance);
            await Page.Mouse.MoveAsync(0, 0);
            var normal = await gallery.ReadStyleAsync(gallery.Main);
            await gallery.Main.HoverAsync();
            var hover = await gallery.ReadStyleAsync(gallery.Main);
            Assert.That(hover, Is.Not.EqualTo(normal), $"{appearance} hover");
            await Page.Mouse.DownAsync();
            var pressed = await gallery.ReadStyleAsync(gallery.Main);
            Assert.That(pressed, Is.Not.EqualTo(normal), $"{appearance} press");
            if (!themeOnly)
            {
                Assert.That(pressed, Is.Not.EqualTo(hover), $"{appearance} distinct Admiral press");
            }
            await Page.Mouse.MoveAsync(0, 0);
            await Page.Mouse.UpAsync();
        }

        var before = await gallery.Widget.GetBoundsAsync();
        await gallery.SetAsync(themeOnly ? "IsBusy" : "Loading", true);
        await Assertions.Expect(gallery.Main).ToBeDisabledAsync();
        await Assertions.Expect(gallery.Toggle).ToBeDisabledAsync();
        await Assertions.Expect(gallery.Main).ToHaveAccessibleNameAsync("Actions");
        await gallery.Toggle.EvaluateAsync("e => e.click()");
        await Assertions.Expect(gallery.Popup).ToHaveCountAsync(0);
        if (!themeOnly)
        {
            Assert.That((await gallery.Widget.GetBoundsAsync()).Width, Is.EqualTo(before.Width).Within(1));
            await Assertions.Expect(gallery.Main).ToHaveAttributeAsync("aria-busy", "true");
        }
        await gallery.SetAsync(themeOnly ? "IsBusy" : "Loading", false);
        await gallery.Toggle.ClickAsync();
        await Assertions.Expect(gallery.Popup).ToBeVisibleAsync();
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task SkeletonPreservesGeometryAndBlocksActivationAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        var gallery = new MenuActionPage(Page, "/components/menu-button");
        await gallery.InitializeAsync();
        var before = await gallery.Widget.GetBoundsAsync();
        await gallery.SetAsync("Skeleton", true);
        await Assertions.Expect(gallery.Toggle).ToBeDisabledAsync();
        await gallery.Toggle.EvaluateAsync("e => e.click()");
        await Assertions.Expect(gallery.Popup).ToHaveCountAsync(0);
        var after = await gallery.Widget.GetBoundsAsync();
        Assert.That(after.Width, Is.EqualTo(before.Width).Within(1));
        Assert.That(after.Height, Is.EqualTo(before.Height).Within(1));
        await gallery.SetAsync("Skeleton", false);
        await gallery.Toggle.ClickAsync();
        await Assertions.Expect(gallery.Popup).ToBeVisibleAsync();
    }

    [TestCase("admiral", "Loading", "Load trigger")]
    [TestCase("admiral-dark", "Loading", "Load trigger")]
    [TestCase("admiral", "Skeleton", "Skeleton trigger")]
    [TestCase("admiral-dark", "Skeleton", "Skeleton trigger")]
    public async Task BusyStateClosesOpenMenuAsync(string theme, string state, string action)
    {
        await StartPageAsync(theme, "en");
        var gallery = new MenuActionPage(Page, "/components/menu-button");
        await gallery.InitializeAsync();
        await gallery.Toggle.ClickAsync();
        await gallery.Popup.GetByRole(AriaRole.Menuitem, new() { Name = action, Exact = true }).ClickAsync();
        await Assertions.Expect(gallery.Toggle).ToBeDisabledAsync();
        await Assertions.Expect(gallery.Toggle).ToHaveAttributeAsync("aria-expanded", "false");
        await Assertions.Expect(gallery.Popup).ToHaveCountAsync(0);
        await gallery.SetAsync(state, false);
        await gallery.Toggle.ClickAsync();
        await Assertions.Expect(gallery.Popup).ToBeVisibleAsync();
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public Task PopupFitsSmallViewportAsync(string theme) => VerifySmallViewportAsync(theme, "/components/menu-button");
}
