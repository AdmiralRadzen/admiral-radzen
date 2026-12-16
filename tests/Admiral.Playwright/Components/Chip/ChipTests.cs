using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.Chip;

[Category("Interactions")]
public sealed class ChipTests : GalleryTest
{
    private const string LongLabel = "DOCUMENT20261211-FilterABCDEFGHIJK0123456789-FilterABCDEFGHIJK0123456789-FilterABCDEFGHIJK0123456789";

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task SelectionUsesItsOwnButtonAndExposesPressedStateAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/components/chips");
        var demo = Page.GetByTestId("chip-admiral-demo");
        var chip = demo.Locator(".admiral-chip");
        var action = chip.Locator(".admiral-chip__action");
        var close = chip.GetByRole(AriaRole.Button, new() { Name = "Remove filter", Exact = true });
        await Assertions.Expect(action).ToHaveAttributeAsync("aria-pressed", "false");
        await action.PressAsync("Enter");
        await Assertions.Expect(action).ToHaveAttributeAsync("aria-pressed", "true");
        await Assertions.Expect(chip).ToHaveCSSAsync("background-color",
            theme == "admiral-dark" ? "rgb(57, 132, 255)" : "rgb(0, 98, 255)");
        Assert.That(ColorContrast.Ratio(await action.GetCssAsync("color"), await chip.GetCssAsync("background-color")),
            Is.GreaterThanOrEqualTo(4.5));
        await Assertions.Expect(chip).ToHaveCSSAsync("outline-style", "solid");
        await action.PressAsync("Space");
        await Assertions.Expect(action).ToHaveAttributeAsync("aria-pressed", "false");
        await Page.Keyboard.PressAsync("Tab");
        await Assertions.Expect(close).ToBeFocusedAsync();
        await Assertions.Expect(close).ToHaveCSSAsync("outline-style", "solid");

        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Disabled" }).CheckAsync();
        await Assertions.Expect(action).ToBeDisabledAsync();
        await Assertions.Expect(close).ToBeDisabledAsync();
        await action.EvaluateAsync("el => el.click()");
        await close.EvaluateAsync("el => el.click()");
        await Assertions.Expect(demo.Locator("output")).ToContainTextAsync("Selected: False");

        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Disabled" }).UncheckAsync();
        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Read only" }).CheckAsync();
        await Assertions.Expect(chip.GetByRole(AriaRole.Button)).ToHaveCountAsync(0);
        await Assertions.Expect(chip).ToContainTextAsync("Filter");
    }

    [TestCase("admiral", "Enter")]
    [TestCase("admiral-dark", "Space")]
    public async Task KeyboardRemovalLeavesTheSelectedValueUnchangedAsync(string theme, string key)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/components/chips");
        var demo = Page.GetByTestId("chip-admiral-demo");
        var chip = demo.Locator(".admiral-chip");
        var action = chip.Locator(".admiral-chip__action");
        await action.PressAsync("Enter");
        await Assertions.Expect(action).ToHaveAttributeAsync("aria-pressed", "true");

        var close = demo.GetByRole(AriaRole.Button, new() { Name = "Remove filter", Exact = true });
        await close.PressAsync(key);
        await Assertions.Expect(chip).ToHaveCountAsync(0);
        await Assertions.Expect(demo.Locator("output")).ToHaveTextAsync("Selected: True · Last event: Close");

        await demo.GetByRole(AriaRole.Button, new() { Name = "Restore chip" }).ClickAsync();
        await action.PressAsync("Delete");
        await Assertions.Expect(chip).ToHaveCountAsync(0);
        await Assertions.Expect(demo.Locator("output")).ToHaveTextAsync("Selected: True · Last event: Close");
    }

    [TestCase("admiral", false)]
    [TestCase("admiral-dark", false)]
    [TestCase("admiral", true)]
    [TestCase("admiral-dark", true)]
    public async Task LongLabelTruncatesWithinTheAvailableWidthAsync(string theme, bool themeOnly)
    {
        await StartPageAsync(theme, "en", width: 320, height: 800);
        await new GalleryPage(Page).NavigateAsync("/components/chips");
        if (themeOnly)
        {
            await Page.Locator("[data-doc-tab=theme]").ClickAsync();
        }

        var demo = Page.GetByTestId(themeOnly ? "chip-radzen-demo" : "chip-admiral-demo");
        var input = demo.GetByRole(AriaRole.Textbox, new() { Name = "Text" });
        var chip = themeOnly ? demo.GetByTestId("chip-native-filter") : demo.Locator(".admiral-chip");
        var label = chip.Locator(themeOnly ? ".rz-chip-text" : ".admiral-chip__text");
        await input.FillAsync(LongLabel);
        await input.PressAsync("Tab");
        await Assertions.Expect(label).ToHaveTextAsync(LongLabel);
        await Assertions.Expect(label).ToHaveCSSAsync("text-overflow", "ellipsis");
        await Assertions.Expect(chip).ToHaveAttributeAsync("title", LongLabel);
        Assert.That(await label.EvaluateAsync<bool>("el => el.scrollWidth > el.clientWidth"), Is.True);

        var bounds = await chip.GetBoundsAsync();
        var preview = await demo.Locator(".admiral-component-playground__preview").GetBoundsAsync();
        Assert.That(bounds.X, Is.GreaterThanOrEqualTo(preview.X));
        Assert.That(bounds.X + bounds.Width, Is.LessThanOrEqualTo(preview.X + preview.Width + 0.5));
        if (!themeOnly)
        {
            await Assertions.Expect(chip.Locator(".rz-badge")).ToBeInViewportAsync(new() { Ratio = 1 });
            await Assertions.Expect(chip.Locator(".admiral-chip__close svg")).ToBeInViewportAsync(new() { Ratio = 1 });
        }
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task RadzenChipKeepsKeyboardSelectionAndRemovalAndShowsDisabledStateAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/components/chips");
        await Page.Locator("[data-doc-tab=theme]").ClickAsync();
        var demo = Page.GetByTestId("chip-radzen-demo");
        var filter = demo.GetByTestId("chip-native-filter");
        var removable = demo.GetByTestId("chip-native-removable");
        await filter.PressAsync("Enter");
        await Assertions.Expect(filter).ToHaveClassAsync(new Regex("rz-chip-selected"));
        await Assertions.Expect(demo.Locator("output")).ToHaveTextAsync("Radzen clicks: 1");
        await Page.Mouse.MoveAsync(0, 0);
        var enabled = await filter.GetCssAsync("color");

        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Disabled" }).CheckAsync();
        await Assertions.Expect(filter).ToHaveAttributeAsync("aria-disabled", "true");
        await Assertions.Expect(filter).ToHaveAttributeAsync("tabindex", "-1");
        await Assertions.Expect(filter).Not.ToHaveCSSAsync("color", enabled);
        await Assertions.Expect(removable.GetByRole(AriaRole.Button, new() { Name = "Remove chip" })).ToBeDisabledAsync();
        await filter.PressAsync("Enter");
        await Assertions.Expect(demo.Locator("output")).ToHaveTextAsync("Radzen clicks: 1");

        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Disabled" }).UncheckAsync();
        await removable.PressAsync("Delete");
        await Assertions.Expect(removable).ToHaveCountAsync(0);
        await demo.GetByRole(AriaRole.Button, new() { Name = "Restore chip" }).ClickAsync();
        var close = removable.GetByRole(AriaRole.Button, new() { Name = "Remove chip" });
        await close.PressAsync("Enter");
        await Assertions.Expect(removable).ToHaveCountAsync(0);
        await Assertions.Expect(demo.Locator("output")).ToHaveTextAsync("Radzen clicks: 1");
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task ThemeOnlyAdmiralGeometryLeavesNativeCloseIconVisibleAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/components/chips");
        await Page.Locator("[data-doc-tab=theme]").ClickAsync();
        var demo = Page.GetByTestId("chip-radzen-demo");
        var removable = demo.GetByTestId("chip-native-removable");
        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Admiral geometry" }).CheckAsync();
        await Assertions.Expect(removable).ToHaveCSSAsync("height", "24px");
        await demo.GetByRole(AriaRole.Combobox, new() { Name = "Size" }).SelectOptionAsync("Medium");
        await Assertions.Expect(removable).ToHaveCSSAsync("height", "32px");
        var icon = removable.GetByRole(AriaRole.Button, new() { Name = "Remove chip" }).Locator(".rzi");
        await Assertions.Expect(icon).ToHaveCSSAsync("font-size", "20px");
        await Assertions.Expect(icon).ToHaveCSSAsync("mask-image", "none");
    }
}
