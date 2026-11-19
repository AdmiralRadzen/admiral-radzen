using Admiral.Playwright.Pages.Components.SelectBar;

namespace Admiral.Playwright.Components.SegmentedControl;

[Category("Button")]
public sealed class SegmentedControlTests : GalleryTest
{
    [TestCase("admiral", "S", 32, 20)]
    [TestCase("admiral", "M", 40, 24)]
    [TestCase("admiral", "L", 48, 24)]
    [TestCase("admiral", "XL", 56, 24)]
    [TestCase("admiral-dark", "S", 32, 20)]
    [TestCase("admiral-dark", "M", 40, 24)]
    [TestCase("admiral-dark", "L", 48, 24)]
    [TestCase("admiral-dark", "XL", 56, 24)]
    public async Task DimensionsAndDefaultOutlinedAppearanceAsync(string theme, string dimension, int height, int icon)
    {
        await StartPageAsync(theme, "ru");
        var bar = new SelectBarPage(Page);
        await bar.InitializeAsync("segmented-control");
        await bar.Dimension.SelectOptionAsync(dimension);
        await Assertions.Expect(bar.First).ToHaveCSSAsync("height", height + "px");

        var style = await SelectBarPage.StyleAsync(bar.Second);
        Assert.Multiple(() =>
        {
            Assert.That(style.Height, Is.EqualTo(height));
            Assert.That(style.IconSize, Is.EqualTo(icon));
            Assert.That(style.Background, Is.EqualTo("rgba(0, 0, 0, 0)"));
            Assert.That(style.Color, Is.EqualTo(theme == "admiral" ? "rgb(0, 98, 255)" : "rgb(57, 132, 255)"));
        });
        await bar.ToggleAsync("Icon only");
        var square = await SelectBarPage.StyleAsync(bar.Second);
        Assert.That(square.Width, Is.EqualTo(height));
    }

    [TestCase("admiral", false)]
    [TestCase("admiral-dark", false)]
    [TestCase("admiral", true)]
    [TestCase("admiral-dark", true)]
    public async Task SingleAndMultipleSelectionKeyboardAndDisabledSkipAsync(string theme, bool native)
    {
        await StartPageAsync(theme, "en");
        var bar = new SelectBarPage(Page);
        await bar.InitializeAsync("segmented-control", native);
        await bar.Second.ClickAsync();
        await Assertions.Expect(bar.Result).ToHaveTextAsync("Value: cards · Changes: 1");
        await Assertions.Expect(bar.Blocked).ToBeDisabledAsync();
        await bar.FocusWithKeyboardAsync();
        await Page.Keyboard.PressAsync("Home");
        await Assertions.Expect(bar.First).ToHaveAttributeAsync("aria-checked", "true");
        await Page.Keyboard.PressAsync("End");
        await Assertions.Expect(bar.Second).ToHaveAttributeAsync("aria-checked", "true");
        await Page.Keyboard.PressAsync("ArrowRight");
        await Assertions.Expect(bar.First).ToHaveAttributeAsync("aria-checked", "true");
        var focus = await SelectBarPage.StyleAsync(bar.First);
        Assert.That(focus.OutlineWidth, Is.EqualTo(2));

        await bar.ToggleAsync("Multiple");
        await Assertions.Expect(bar.Control).ToHaveAttributeAsync("role", "toolbar");
        await bar.FocusWithKeyboardAsync();
        await Page.Keyboard.PressAsync("Home");
        await Page.Keyboard.PressAsync("Space");
        await Assertions.Expect(bar.First).ToHaveAttributeAsync("aria-pressed", "false");
        await Assertions.Expect(bar.Second).ToHaveAttributeAsync("aria-pressed", "true");
        await Page.Keyboard.PressAsync("Enter");
        await Assertions.Expect(bar.First).ToHaveAttributeAsync("aria-pressed", "true");
        await Page.ScreenshotAsync(new() { Path = $"{Output}/segmented-keyboard-{theme}-{native}.png", Animations = ScreenshotAnimations.Disabled });
    }

    [TestCase("admiral", "Outlined")]
    [TestCase("admiral-dark", "Outlined")]
    [TestCase("admiral", "Filled")]
    [TestCase("admiral-dark", "Filled")]
    public async Task SelectedDisabledDoesNotLookEnabledAsync(string theme, string appearance)
    {
        await StartPageAsync(theme, "ru");
        var bar = new SelectBarPage(Page);
        await bar.InitializeAsync("segmented-control");
        await bar.SetAppearanceAsync(appearance);
        await bar.ToggleAsync("First item disabled");
        await Assertions.Expect(bar.First).ToBeDisabledAsync();
        await Assertions.Expect(bar.First).ToHaveAttributeAsync("aria-checked", "true");
        var selected = await SelectBarPage.StyleAsync(bar.First);
        var disabled = await SelectBarPage.StyleAsync(bar.Blocked);
        Assert.Multiple(() =>
        {
            Assert.That(selected.Color, Is.EqualTo(disabled.Color));
            Assert.That(selected.Background, Is.EqualTo(disabled.Background));
        });
        await bar.ToggleAsync("Disabled");
        await Assertions.Expect(bar.Control).ToHaveAttributeAsync("tabindex", "-1");
        await Assertions.Expect(bar.Second).ToBeDisabledAsync();
    }

    [TestCase("admiral", "Outlined")]
    [TestCase("admiral-dark", "Outlined")]
    [TestCase("admiral", "Filled")]
    [TestCase("admiral-dark", "Filled")]
    public async Task SelectedHoverAndPressAndAdjacentMultipleSeparatorAsync(string theme, string appearance)
    {
        await StartPageAsync(theme, "en");
        var bar = new SelectBarPage(Page);
        await bar.InitializeAsync("segmented-control");
        await bar.SetAppearanceAsync(appearance);
        await Page.Mouse.MoveAsync(0, 0);
        var normal = await SelectBarPage.StyleAsync(bar.First);
        await bar.First.HoverAsync();
        var hover = await SelectBarPage.StyleAsync(bar.First);
        await Page.Mouse.DownAsync();
        var press = await SelectBarPage.StyleAsync(bar.First);
        await Page.Mouse.UpAsync();
        Assert.Multiple(() =>
        {
            Assert.That(hover.Background, Is.Not.EqualTo(normal.Background));
            Assert.That(press.Background, Is.Not.EqualTo(hover.Background));
        });
        await bar.ToggleAsync("Multiple");
        var second = await SelectBarPage.StyleAsync(bar.Second);
        if (appearance == "Outlined")
        {
            Assert.That(second.Shadow, Does.Contain("-1px"));
        }
        else
        {
            Assert.That((await SelectBarPage.StyleAsync(bar.First)).Gap, Is.EqualTo(1));
        }
    }
    [TestCase("admiral", false)]
    [TestCase("admiral-dark", false)]
    [TestCase("admiral", true)]
    [TestCase("admiral-dark", true)]
    public async Task DisabledItemsAreMutedAndStableOnHoverAsync(string theme, bool native)
    {
        await StartPageAsync(theme, "ru");
        var bar = new SelectBarPage(Page);
        await bar.InitializeAsync("segmented-control", native);
        var normal = await SelectBarPage.StyleAsync(bar.Second);
        var disabled = await SelectBarPage.StyleAsync(bar.Blocked);
        Assert.That(disabled.Color, Is.EqualTo(theme == "admiral" ? "rgb(178, 181, 184)" : "rgb(81, 83, 87)"));
        Assert.That(disabled.Color, Is.Not.EqualTo(normal.Color));
        await bar.Blocked.HoverAsync();
        var hover = await SelectBarPage.StyleAsync(bar.Blocked);
        Assert.That(hover.Background, Is.EqualTo(disabled.Background));
        await bar.ToggleAsync("First item disabled");
        await bar.ToggleAsync("Disabled");
        await Assertions.Expect(bar.Control).ToHaveAttributeAsync("tabindex", "-1");
        await Assertions.Expect(bar.Second).ToBeDisabledAsync();
        await Assertions.Expect(bar.Result).ToHaveTextAsync("Value: list · Changes: 0");
    }

    [TestCase("admiral", "Outlined")]
    [TestCase("admiral-dark", "Outlined")]
    [TestCase("admiral", "Filled")]
    [TestCase("admiral-dark", "Filled")]
    public async Task IconOnlySquareAndAdjacentSelectedSegmentsAreSeparatedAsync(string theme, string appearance)
    {
        await StartPageAsync(theme, "en");
        var bar = new SelectBarPage(Page);
        await bar.InitializeAsync("segmented-control");
        await bar.SetAppearanceAsync(appearance);
        await bar.ToggleAsync("Multiple");
        await bar.ToggleAsync("Icon only");
        var first = await SelectBarPage.StyleAsync(bar.First);
        var second = await SelectBarPage.StyleAsync(bar.Second);
        Assert.Multiple(() =>
        {
            Assert.That(first.Width, Is.EqualTo(first.Height));
            if (appearance == "Outlined")
            {
                Assert.That(second.Shadow, Does.Contain("-1px"));
            }
            else
            {
                Assert.That(first.Gap, Is.EqualTo(1));
            }
        });
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task PlainRadzenSizesAndVerticalLayoutAtNarrowWidthAsync(string theme)
    {
        await StartPageAsync(theme, "en", 390, 800);
        var bar = new SelectBarPage(Page);
        await bar.InitializeAsync("segmented-control", native: true);
        await bar.ToggleAsync("Vertical");
        await Assertions.Expect(bar.Control).ToHaveAttributeAsync("aria-orientation", "vertical");
        foreach (var (dimension, height) in new[] { ("S", 32), ("M", 40), ("L", 48), ("XL", 56) })
        {
            await bar.Dimension.SelectOptionAsync(dimension);
            await Assertions.Expect(bar.First).ToHaveCSSAsync("height", height + "px");
            var first = await bar.First.BoundingBoxAsync();
            var second = await bar.Second.BoundingBoxAsync();
            Assert.That(second!.X, Is.EqualTo(first!.X));
            Assert.That(second.Y, Is.GreaterThan(first.Y));
        }
        await Page.ScreenshotAsync(new() { Path = $"{Output}/native-selectbar-narrow-{theme}.png", Animations = ScreenshotAnimations.Disabled });
    }

}
