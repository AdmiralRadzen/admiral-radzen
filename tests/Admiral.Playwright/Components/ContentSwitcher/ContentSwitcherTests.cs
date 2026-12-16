using Admiral.Playwright.Pages.Components.SelectBar;

namespace Admiral.Playwright.Components.ContentSwitcher;

[Category("Button")]
public sealed class ContentSwitcherTests : GalleryTest
{
    [TestCase("admiral", "S", 32, 14)]
    [TestCase("admiral-dark", "S", 32, 14)]
    [TestCase("admiral", "M", 40, 14)]
    [TestCase("admiral-dark", "M", 40, 14)]
    [TestCase("admiral", "L", 48, 16)]
    [TestCase("admiral-dark", "L", 48, 16)]
    public async Task SizesSpacingAndPillShapeDoNotInheritSelectBarBordersAsync(string theme, string dimension, int height, int font)
    {
        await StartPageAsync(theme, "ru");
        var bar = new SelectBarPage(Page);
        await bar.InitializeAsync("content-switcher");
        await bar.Dimension.SelectOptionAsync(dimension);
        await Assertions.Expect(bar.Control).ToHaveCSSAsync("height", height + "px");
        var first = await SelectBarPage.StyleAsync(bar.First);
        var second = await SelectBarPage.StyleAsync(bar.Second);
        Assert.Multiple(() =>
        {
            Assert.That(first.Gap, Is.EqualTo(8));
            Assert.That(first.Height, Is.EqualTo(height - 8));
            Assert.That(first.FontSize, Is.EqualTo(font));
            Assert.That(second.OutlineStyle, Is.EqualTo("none"));
            Assert.That(first.IconSize, Is.EqualTo(20));
        });
        await Page.ScreenshotAsync(new() { Path = $"{Output}/content-switcher-{theme}-{dimension}.png", Animations = ScreenshotAnimations.Disabled });
    }

    [TestCase("admiral", "Default")]
    [TestCase("admiral-dark", "Default")]
    [TestCase("admiral", "Primary")]
    [TestCase("admiral-dark", "Primary")]
    public async Task KeyboardFocusFitsInsideClippingContainerForEverySizeAsync(string theme, string appearance)
    {
        await StartPageAsync(theme, "en");
        var bar = new SelectBarPage(Page);
        await bar.InitializeAsync("content-switcher");
        await bar.SetAppearanceAsync(appearance);
        foreach (var dimension in new[] { "S", "M", "L" })
        {
            await bar.Dimension.SelectOptionAsync(dimension);
            await Assertions.Expect(bar.Control).ToHaveCSSAsync("height", (dimension == "S" ? 32 : dimension == "M" ? 40 : 48) + "px");
            await bar.FocusWithKeyboardAsync();
            await Page.Keyboard.PressAsync("Home");
            await Assertions.Expect(bar.First).ToHaveAttributeAsync("class", new Regex("rz-state-focused"));
            var first = await SelectBarPage.StyleAsync(bar.First);
            Assert.Multiple(() =>
            {
                Assert.That(first.OutlineStyle, Is.EqualTo("solid"));
                Assert.That(first.OutlineWidth, Is.EqualTo(2));
                Assert.That(first.FocusClearance, Is.GreaterThanOrEqualTo(first.OutlineWidth + first.OutlineOffset));
            });
            await Page.Keyboard.PressAsync("End");
            await Assertions.Expect(bar.Second).ToHaveAttributeAsync("aria-checked", "true");
            await Page.Keyboard.PressAsync("ArrowRight");
            await Assertions.Expect(bar.First).ToHaveAttributeAsync("aria-checked", "true");
        }
        await Page.ScreenshotAsync(new() { Path = $"{Output}/content-switcher-focus-{theme}-{appearance}.png", Animations = ScreenshotAnimations.Disabled });
    }

    [TestCase("admiral", false, "Default")]
    [TestCase("admiral-dark", false, "Default")]
    [TestCase("admiral", false, "Primary")]
    [TestCase("admiral-dark", false, "Primary")]
    [TestCase("admiral", true, "Default")]
    [TestCase("admiral-dark", true, "Default")]
    public async Task DisabledSelectedAndUnselectedItemsStayMutedAndDoNotChangeValueAsync(string theme, bool native, string appearance)
    {
        await StartPageAsync(theme, "ru");
        var bar = new SelectBarPage(Page);
        await bar.InitializeAsync("content-switcher", native);
        if (!native)
        {
            await bar.SetAppearanceAsync(appearance);
        }
        await bar.ToggleAsync("First item disabled");
        await Assertions.Expect(bar.First).ToBeDisabledAsync();
        var disabled = await SelectBarPage.StyleAsync(bar.First);
        var blocked = await SelectBarPage.StyleAsync(bar.Blocked);
        Assert.Multiple(() =>
        {
            Assert.That(disabled.Color, Is.EqualTo(blocked.Color));
            Assert.That(disabled.Background, Is.EqualTo(blocked.Background));
        });
        await bar.First.HoverAsync();
        Assert.That((await SelectBarPage.StyleAsync(bar.First)).Background, Is.EqualTo(disabled.Background));
        await bar.FocusWithKeyboardAsync();
        await Page.Keyboard.PressAsync("Home");
        await Assertions.Expect(bar.Second).ToHaveAttributeAsync("aria-checked", "true");
        await Assertions.Expect(bar.Result).ToHaveTextAsync("Value: cards · Changes: 1");
        await bar.ToggleAsync("Disabled");
        await Assertions.Expect(bar.Control).ToHaveAttributeAsync("tabindex", "-1");
        await Assertions.Expect(bar.Second).ToBeDisabledAsync();
    }

    [TestCase("admiral", "Default")]
    [TestCase("admiral-dark", "Default")]
    [TestCase("admiral", "Primary")]
    [TestCase("admiral-dark", "Primary")]
    public async Task InactiveHoverPressAndAdaptiveFillAsync(string theme, string appearance)
    {
        await StartPageAsync(theme, "en");
        var bar = new SelectBarPage(Page);
        await bar.InitializeAsync("content-switcher");
        await bar.SetAppearanceAsync(appearance);
        await Page.Mouse.MoveAsync(0, 0);
        var normal = await SelectBarPage.StyleAsync(bar.Second);
        await bar.Second.HoverAsync();
        var hover = await SelectBarPage.StyleAsync(bar.Second);
        await Page.Mouse.DownAsync();
        var press = await SelectBarPage.StyleAsync(bar.Second);
        await Page.Mouse.UpAsync();
        Assert.Multiple(() =>
        {
            Assert.That(hover.Background, Is.Not.EqualTo(normal.Background));
            Assert.That(hover.Color, Is.EqualTo(normal.Color));
            Assert.That(press.Color, Is.EqualTo(normal.Color));
            Assert.That(press.Background, Is.Not.EqualTo(hover.Background));
        });
        await Assertions.Expect(bar.Second).ToHaveAttributeAsync("aria-checked", "true");
        await bar.ToggleAsync("Fill");
        await Assertions.Expect(bar.Control).ToHaveAttributeAsync("class", new Regex("admiral-content-switcher--fill"));
        var first = await bar.First.BoundingBoxAsync();
        var second = await bar.Second.BoundingBoxAsync();
        var blocked = await bar.Blocked.BoundingBoxAsync();
        Assert.That(first!.Width, Is.EqualTo(second!.Width).Within(1));
        Assert.That(first.Width, Is.EqualTo(blocked!.Width).Within(1));
        await Page.SetViewportSizeAsync(390, 800);
        await bar.ToggleAsync("Icon only");
        await bar.FocusWithKeyboardAsync();
        await Page.Keyboard.PressAsync("Home");
        await Page.Keyboard.PressAsync("ArrowRight");
        await Assertions.Expect(bar.Second).ToHaveAttributeAsync("aria-label", "Cards");
        await Assertions.Expect(bar.Second).ToHaveAttributeAsync("aria-checked", "true");
        await Page.ScreenshotAsync(new() { Path = $"{Output}/content-switcher-narrow-{theme}-{appearance}.png", Animations = ScreenshotAnimations.Disabled });
    }
}
