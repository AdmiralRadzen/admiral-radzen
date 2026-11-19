using Admiral.Playwright.Pages.Components.GroupActionsPane;

namespace Admiral.Playwright.Components.GroupActionsPane;

[Category("ActionBar")]
public sealed class GroupActionsPaneTests : GalleryTest
{
    [TestCase("admiral", false)]
    [TestCase("admiral-dark", false)]
    [TestCase("admiral", true)]
    [TestCase("admiral-dark", true)]
    public async Task ToolIconsFollowPaneDimensionAsync(string theme, bool themeOnly)
    {
        await StartPageAsync(theme, "en");
        var gallery = new GroupActionsPanePage(Page, themeOnly);
        await gallery.InitializeAsync();
        foreach (var (size, native, height, iconSize) in new[] { ("Small", "s", 32, 20), ("Medium", "m", 40, 20), ("Large", "l", 48, 24), ("ExtraLarge", "xl", 56, 24) })
        {
            await gallery.Size.SelectOptionAsync(themeOnly ? native : size);
            await Assertions.Expect(gallery.Pane).ToHaveCSSAsync("height", $"{height}px");
            var icons = gallery.Pane.Locator(".admiral-group-actions-pane__tools .rzi");
            await Assertions.Expect(icons).ToHaveCountAsync(3);
            foreach (var icon in await icons.AllAsync())
            {
                await Assertions.Expect(icon).ToHaveCSSAsync("width", $"{iconSize}px");
            }
        }
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task ColumnCheckboxHasItsVisibleAccessibleNameAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        var gallery = new GroupActionsPanePage(Page);
        await gallery.InitializeAsync();
        await gallery.ColumnsButton.ClickAsync();
        await Assertions.Expect(gallery.Popup.GetByRole(AriaRole.Checkbox, new() { Name = "Comment", Exact = true })).ToBeVisibleAsync();
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task LabelClickThenSpaceTogglesColumnOnceAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        var gallery = new GroupActionsPanePage(Page);
        await gallery.InitializeAsync();
        await gallery.ColumnsButton.ClickAsync();
        var row = gallery.ColumnRow("Comment");
        var checkbox = row.GetByRole(AriaRole.Checkbox);
        await row.ClickAsync();
        await Assertions.Expect(checkbox).ToHaveAttributeAsync("aria-checked", "true");
        await Assertions.Expect(checkbox).ToBeFocusedAsync();
        await Page.Keyboard.PressAsync("Space");
        await Assertions.Expect(checkbox).ToHaveAttributeAsync("aria-checked", "false");
        await Assertions.Expect(gallery.Popup).ToBeVisibleAsync();
        await Assertions.Expect(gallery.Result).ToContainTextAsync("Column changes: 2");
    }

    [TestCase("admiral", false, "ru")]
    [TestCase("admiral-dark", false, "en")]
    [TestCase("admiral", true, "en")]
    [TestCase("admiral-dark", true, "ru")]
    public async Task OpeningChooserFocusesExposedCheckboxAndEscapeReturnsToButtonAsync(string theme, bool themeOnly, string culture)
    {
        await StartPageAsync(theme, culture);
        var gallery = new GroupActionsPanePage(Page, themeOnly);
        await gallery.InitializeAsync();
        await gallery.ColumnsButton.PressAsync("Enter");
        await Assertions.Expect(gallery.Popup.GetByRole(AriaRole.Checkbox).First).ToBeFocusedAsync();
        await Page.Keyboard.PressAsync("Space");
        await Assertions.Expect(gallery.Result).ToContainTextAsync("Column changes: 1");
        await Page.Keyboard.PressAsync("Escape");
        await Assertions.Expect(gallery.Popup).ToHaveCountAsync(0);
        await Assertions.Expect(gallery.ColumnsButton).ToBeFocusedAsync();
        await Assertions.Expect(gallery.ColumnsButton).ToHaveAttributeAsync("aria-expanded", "false");
    }

    [TestCase("admiral", false)]
    [TestCase("admiral-dark", false)]
    [TestCase("admiral", true)]
    [TestCase("admiral-dark", true)]
    public async Task SettingsDisabledClosesChooserButKeepsSearchAndActionsUsableAsync(string theme, bool themeOnly)
    {
        await StartPageAsync(theme, "en");
        var gallery = new GroupActionsPanePage(Page, themeOnly);
        await gallery.InitializeAsync();
        await gallery.ColumnsButton.ClickAsync();
        await Assertions.Expect(gallery.Popup).ToBeVisibleAsync();
        var enabled = await gallery.ColumnsButton.GetCssAsync("color");
        await gallery.SetAsync("SettingsButtonsDisabled", true);
        await Assertions.Expect(gallery.Popup).ToHaveCountAsync(0);
        await Assertions.Expect(gallery.ColumnsButton).ToBeDisabledAsync();
        await Assertions.Expect(gallery.SettingsButton).ToBeDisabledAsync();
        Assert.That(await gallery.ColumnsButton.GetCssAsync("color"), Is.Not.EqualTo(enabled));
        await gallery.ColumnsButton.EvaluateAsync("e => e.click()");
        await gallery.SettingsButton.EvaluateAsync("e => e.click()");
        await Assertions.Expect(gallery.Popup).ToHaveCountAsync(0);
        await Assertions.Expect(gallery.Result).ToContainTextAsync("Settings: 0");
        await gallery.Actions.First.ClickAsync();
        await Assertions.Expect(gallery.Result).ToContainTextAsync("Actions: 1");
        await gallery.SearchButton.ClickAsync();
        await Assertions.Expect(gallery.SearchInput).ToBeFocusedAsync();
        await gallery.SearchInput.FillAsync("invoice");
        await Assertions.Expect(gallery.Result).ToContainTextAsync("Search: invoice");
        await Page.Keyboard.PressAsync("Escape");
        await Assertions.Expect(gallery.SearchInput).ToHaveCountAsync(0);
        await Assertions.Expect(gallery.SearchButton).ToBeFocusedAsync();
        await gallery.SetAsync("SettingsButtonsDisabled", false);
        await Assertions.Expect(gallery.ColumnsButton).ToBeEnabledAsync();
        await gallery.ColumnsButton.ClickAsync();
        await Assertions.Expect(gallery.Popup).ToBeVisibleAsync();
    }

    [TestCase("admiral", false)]
    [TestCase("admiral-dark", false)]
    [TestCase("admiral", true)]
    [TestCase("admiral-dark", true)]
    public async Task DisabledColumnCannotChangeAndEnabledColumnEmitsOnceAsync(string theme, bool themeOnly)
    {
        await StartPageAsync(theme, "en");
        var gallery = new GroupActionsPanePage(Page, themeOnly);
        await gallery.InitializeAsync();
        if (!themeOnly)
        {
            await gallery.SetAsync("Disabled date column", true);
        }

        await gallery.ColumnsButton.ClickAsync();
        var date = gallery.Popup.GetByRole(AriaRole.Checkbox, new() { Name = "Date", Exact = true });
        await Assertions.Expect(date).ToHaveAttributeAsync("aria-disabled", "true");
        await date.EvaluateAsync("e => e.click()");
        await Assertions.Expect(date).ToHaveAttributeAsync("aria-checked", "true");
        await Assertions.Expect(gallery.Result).ToContainTextAsync("Column changes: 0");
        await gallery.Popup.GetByRole(AriaRole.Checkbox, new() { Name = "Comment", Exact = true }).ClickAsync();
        await Assertions.Expect(gallery.Result).ToContainTextAsync("Column changes: 1");
        await Assertions.Expect(gallery.Popup).ToBeVisibleAsync();
    }

    [TestCase("admiral", false)]
    [TestCase("admiral-dark", false)]
    [TestCase("admiral", true)]
    [TestCase("admiral-dark", true)]
    public async Task DisabledActionsAreVisuallyNeutralAndDoNotEmitAsync(string theme, bool themeOnly)
    {
        await StartPageAsync(theme, "en");
        var gallery = new GroupActionsPanePage(Page, themeOnly);
        await gallery.InitializeAsync();
        var enabled = await gallery.Actions.First.GetCssAsync("color");
        await gallery.SetAsync("Disabled actions", true);
        foreach (var action in await gallery.Actions.AllAsync())
        {
            await Assertions.Expect(action).ToBeDisabledAsync();
            Assert.That(await action.GetCssAsync("color"), Is.Not.EqualTo(enabled));
            await action.EvaluateAsync("e => e.click()");
        }
        await Assertions.Expect(gallery.Result).ToContainTextAsync("Actions: 0");
        await Assertions.Expect(gallery.SearchButton).ToBeEnabledAsync();
        await Assertions.Expect(gallery.SettingsButton).ToBeEnabledAsync();
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task RemovingColumnsDuringCallbackClosesChooserAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        var gallery = new GroupActionsPanePage(Page);
        await gallery.InitializeAsync();
        await gallery.SetAsync("Remove columns on change", true);
        await gallery.ColumnsButton.ClickAsync();
        await gallery.Popup.GetByRole(AriaRole.Checkbox, new() { Name = "Comment", Exact = true }).ClickAsync();
        await Assertions.Expect(gallery.Popup).ToHaveCountAsync(0);
        await Assertions.Expect(gallery.ColumnsButton).ToHaveCountAsync(0);
        await Assertions.Expect(gallery.Result).ToContainTextAsync("Column changes: 1");
    }

    [TestCase("admiral", false)]
    [TestCase("admiral-dark", false)]
    [TestCase("admiral", true)]
    [TestCase("admiral-dark", true)]
    public async Task ChooserFitsNarrowViewportAsync(string theme, bool themeOnly)
    {
        await StartPageAsync(theme, "en", 390, 700);
        var gallery = new GroupActionsPanePage(Page, themeOnly);
        await gallery.InitializeAsync();
        await gallery.ColumnsButton.ClickAsync();
        await Assertions.Expect(gallery.Popup).ToBeVisibleAsync();
        var bounds = await gallery.Popup.GetBoundsAsync();
        Assert.That(bounds.X, Is.GreaterThanOrEqualTo(0));
        Assert.That(bounds.Y, Is.GreaterThanOrEqualTo(0));
        Assert.That(bounds.X + bounds.Width, Is.LessThanOrEqualTo(390));
        Assert.That(bounds.Y + bounds.Height, Is.LessThanOrEqualTo(700));
        var previousBottom = bounds.Y;
        foreach (var checkbox in await gallery.Popup.GetByRole(AriaRole.Checkbox).AllAsync())
        {
            var item = await checkbox.GetBoundsAsync();
            Assert.That(item.Y, Is.GreaterThanOrEqualTo(previousBottom));
            Assert.That(item.X, Is.GreaterThanOrEqualTo(bounds.X));
            Assert.That(item.X + item.Width, Is.LessThanOrEqualTo(bounds.X + bounds.Width));
            previousBottom = item.Y + item.Height;
        }
        await Page.ScreenshotAsync(new() { Path = $"{Output}/{theme}-{themeOnly}-columns-mobile.png", Animations = ScreenshotAnimations.Disabled });
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task DisablingSettingsDuringColumnCallbackClosesChooserAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        var gallery = new GroupActionsPanePage(Page);
        await gallery.InitializeAsync();
        await gallery.SetAsync("Disable settings on change", true);
        await gallery.ColumnsButton.ClickAsync();
        await gallery.Popup.GetByRole(AriaRole.Checkbox).First.ClickAsync();
        await Assertions.Expect(gallery.Popup).ToHaveCountAsync(0);
        await Assertions.Expect(gallery.ColumnsButton).ToBeDisabledAsync();
        await Assertions.Expect(gallery.SettingsButton).ToBeDisabledAsync();
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task ChooserFitsWithoutSettingsAtSmallSizeAsync(string theme)
    {
        await StartPageAsync(theme, "en", 390, 700);
        var gallery = new GroupActionsPanePage(Page);
        await gallery.InitializeAsync();
        await gallery.SetAsync("Show settings", false);
        await gallery.Size.SelectOptionAsync("Small");
        await Assertions.Expect(gallery.SettingsButton).ToHaveCountAsync(0);
        await gallery.ColumnsButton.ClickAsync();
        await Assertions.Expect(gallery.Popup).ToBeVisibleAsync();
        var box = await gallery.Popup.GetBoundsAsync();
        Assert.That(box.X, Is.GreaterThanOrEqualTo(0));
        Assert.That(box.X + box.Width, Is.LessThanOrEqualTo(390));
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task DirectRadzenBusyKeepsActionAccessibleAndInertAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        var gallery = new GroupActionsPanePage(Page, true);
        await gallery.InitializeAsync();
        await gallery.SetAsync("IsBusy", true);
        await Assertions.Expect(gallery.Actions.First).ToBeDisabledAsync();
        await Assertions.Expect(gallery.Actions.First).ToHaveAccessibleNameAsync("Edit");
        await gallery.Actions.First.EvaluateAsync("e => e.click()");
        await Assertions.Expect(gallery.Result).ToContainTextAsync("Actions: 0");
        await gallery.SetAsync("IsBusy", false);
        await Assertions.Expect(gallery.Actions.First).ToBeEnabledAsync();
        await gallery.Actions.First.ClickAsync();
        await Assertions.Expect(gallery.Result).ToContainTextAsync("Actions: 1");
    }

    [TestCase("admiral", false)]
    [TestCase("admiral-dark", false)]
    [TestCase("admiral", true)]
    [TestCase("admiral-dark", true)]
    public async Task ColumnRowsFollowSmallMediumLargeGeometryAsync(string theme, bool themeOnly)
    {
        await StartPageAsync(theme, "en");
        var gallery = new GroupActionsPanePage(Page, themeOnly);
        await gallery.InitializeAsync();
        foreach (var (size, native, rowHeight, fontSize) in new[] { ("Small", "s", 32, 14), ("Medium", "m", 40, 16), ("Large", "l", 48, 16), ("ExtraLarge", "xl", 48, 16) })
        {
            await gallery.Size.SelectOptionAsync(themeOnly ? native : size);
            await gallery.ColumnsButton.ClickAsync();
            var rows = gallery.Popup.Locator(".admiral-group-actions-pane__menu > .admiral-group-actions-pane__column");
            await Assertions.Expect(rows).ToHaveCountAsync(3);
            foreach (var row in await rows.AllAsync())
            {
                await Assertions.Expect(row).ToHaveCSSAsync("height", $"{rowHeight}px");
                await Assertions.Expect(row).ToHaveCSSAsync("font-size", $"{fontSize}px");
            }
            await Assertions.Expect(gallery.Popup.GetByRole(AriaRole.Checkbox).First).ToBeFocusedAsync();
            await Page.Keyboard.PressAsync("Escape");
            await Assertions.Expect(gallery.Popup).ToHaveCountAsync(0);
        }
    }
}
