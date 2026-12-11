using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.Pills;

[Category("Interactions")]
public sealed class PillsTests : GalleryTest
{
    private const string LongLabel = "DOCUMENT20261211-ArchiveABCDEFGHIJK0123456789-ArchiveABCDEFGHIJK0123456789-ArchiveABCDEFGHIJK0123456789";

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task LongLabelTruncatesWithinTheGroupAndKeepsBothIconsAsync(string theme)
    {
        await StartPageAsync(theme, "en", width: 390, height: 800);
        await new GalleryPage(Page).NavigateAsync("/components/pills");
        var demo = Page.GetByTestId("pills-admiral-demo");
        var input = demo.GetByRole(AriaRole.Textbox, new() { Name = "Text" });
        var group = demo.Locator(".admiral-pills");

        await input.FillAsync(LongLabel);
        await input.PressAsync("Tab");
        var pill = group.GetByRole(AriaRole.Button, new() { Name = LongLabel, Exact = true });
        var label = pill.Locator(".admiral-pill__text");
        await Assertions.Expect(pill).ToHaveAttributeAsync("title", LongLabel);
        await Assertions.Expect(pill).ToHaveCSSAsync("height", "16px");
        await Assertions.Expect(label).ToHaveCSSAsync("text-overflow", "ellipsis");
        Assert.That(await label.EvaluateAsync<bool>("el => el.scrollWidth > el.clientWidth"), Is.True);

        var bounds = await pill.GetBoundsAsync();
        var groupBounds = await group.GetBoundsAsync();
        var next = await group.GetByText("Archived", new() { Exact = true }).GetBoundsAsync();
        var preview = await demo.Locator(".admiral-component-playground__preview").GetBoundsAsync();
        Assert.That(groupBounds.Width, Is.LessThanOrEqualTo(preview.Width));
        Assert.That(bounds.Width, Is.LessThanOrEqualTo(groupBounds.Width + 0.5));
        Assert.That(next.Y - (bounds.Y + bounds.Height), Is.EqualTo(4).Within(0.5));

        var icons = pill.Locator(".admiral-pill__icon");
        await Assertions.Expect(icons).ToHaveCountAsync(2);
        foreach (var icon in await icons.AllAsync())
        {
            await Assertions.Expect(icon.Locator("svg")).ToBeVisibleAsync();
            await Assertions.Expect(icon).ToHaveAttributeAsync("aria-hidden", "true");
            await Assertions.Expect(icon).ToHaveCSSAsync("width", "16px");
            await Assertions.Expect(icon).ToHaveCSSAsync("height", "16px");
            var iconBounds = await icon.GetBoundsAsync();
            Assert.That(iconBounds.X, Is.GreaterThanOrEqualTo(bounds.X));
            Assert.That(iconBounds.X + iconBounds.Width, Is.LessThanOrEqualTo(bounds.X + bounds.Width));
        }
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task InteractivePillHasUnclippedKeyboardFocusAndVisualDisabledStateAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/components/pills");
        var demo = Page.GetByTestId("pills-admiral-demo");
        var pill = demo.GetByRole(AriaRole.Button, new() { Name = "Details", Exact = true });
        var count = demo.Locator("output");

        await pill.PressAsync("Enter");
        await Assertions.Expect(pill).ToBeFocusedAsync();
        await Assertions.Expect(pill).ToHaveCSSAsync("outline-style", "solid");
        await Assertions.Expect(pill).ToHaveCSSAsync("outline-offset", "2px");
        await Assertions.Expect(demo.Locator(".admiral-pills")).ToHaveCSSAsync("overflow", "visible");
        await pill.PressAsync("Space");
        await Assertions.Expect(count).ToHaveTextAsync("Clicks: 2");
        var enabledBackground = await pill.GetCssAsync("background-color");

        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Disabled" }).CheckAsync();
        await Assertions.Expect(pill).ToBeDisabledAsync();
        await Assertions.Expect(pill).ToHaveCSSAsync("cursor", "not-allowed");
        await Assertions.Expect(pill).Not.ToHaveCSSAsync("background-color", enabledBackground);
        await pill.EvaluateAsync("el => el.click()");
        await Assertions.Expect(count).ToHaveTextAsync("Clicks: 2");

        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Click", Exact = true }).UncheckAsync();
        await Assertions.Expect(pill).ToHaveCountAsync(0);
        await Assertions.Expect(demo.GetByText("Details", new() { Exact = true })).ToBeVisibleAsync();
        await Assertions.Expect(Page.Locator(".admiral-pill__text strong").GetByText("Favorite")).ToBeVisibleAsync();
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task StatusFillsKeepReadableTextAtSixteenPixelsAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/components/pills");
        var group = Page.GetByTestId("pills-appearances");
        var fills = theme == "admiral-dark"
            ? new[] { "rgb(37, 38, 39)", "rgb(234, 60, 60)", "rgb(22, 145, 63)", "rgb(160, 101, 254)", "rgb(239, 80, 24)", "rgb(255, 196, 0)" }
            : new[] { "rgb(234, 235, 236)", "rgb(217, 32, 32)", "rgb(27, 160, 73)", "rgb(138, 63, 252)", "rgb(255, 92, 34)", "rgb(255, 196, 0)" };
        string[] names = ["Neutral", "Error", "Success", "Special", "Warning", "Attention"];

        foreach (var (name, fill) in names.Zip(fills))
        {
            var pill = group.Locator($".admiral-pill--{name.ToLowerInvariant()}");
            await Assertions.Expect(pill).ToHaveCSSAsync("height", "16px");
            await Assertions.Expect(pill).ToHaveCSSAsync("font-size", "12px");
            await Assertions.Expect(pill).ToHaveCSSAsync("background-color", fill);
            Assert.That(ColorContrast.Ratio(await pill.GetCssAsync("color"), fill), Is.GreaterThanOrEqualTo(4.5), name);
        }
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task ThemeOnlyBadgeKeepsNativeShapeVariantsAndWrappingAsync(string theme)
    {
        await StartPageAsync(theme, "en", width: 390, height: 800);
        await new GalleryPage(Page).NavigateAsync("/components/pills");
        await Page.Locator("[data-doc-tab=theme]").ClickAsync();
        var demo = Page.GetByTestId("pills-radzen-demo");
        var badge = demo.GetByTestId("pills-native-badge");
        var input = demo.GetByRole(AriaRole.Textbox, new() { Name = "Text" });

        await Assertions.Expect(badge).ToHaveCSSAsync("border-radius", "10px");
        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "IsPill" }).UncheckAsync();
        await Assertions.Expect(badge).ToHaveCSSAsync("border-radius", "4px");
        await demo.GetByRole(AriaRole.Combobox, new() { Name = "BadgeStyle" }).SelectOptionAsync("Success");
        await Assertions.Expect(badge).ToHaveClassAsync(new Regex(@"\brz-badge-success\b"));
        await demo.GetByRole(AriaRole.Combobox, new() { Name = "Variant" }).SelectOptionAsync("Outlined");
        await Assertions.Expect(badge).ToHaveCSSAsync("background-color", "rgba(0, 0, 0, 0)");
        await Assertions.Expect(badge).Not.ToHaveCSSAsync("box-shadow", "none");

        await input.FillAsync(LongLabel);
        await input.PressAsync("Tab");
        await Assertions.Expect(badge).ToHaveTextAsync(LongLabel);
        await Assertions.Expect(badge).ToHaveCSSAsync("overflow-wrap", "anywhere");
        var bounds = await badge.GetBoundsAsync();
        var preview = await demo.Locator(".admiral-component-playground__preview").GetBoundsAsync();
        var following = await demo.GetByText("Awaiting review", new() { Exact = true }).GetBoundsAsync();
        Assert.That(bounds.X + bounds.Width, Is.LessThanOrEqualTo(preview.X + preview.Width));
        Assert.That(following.Y - (bounds.Y + bounds.Height), Is.EqualTo(4).Within(0.5));
    }
}
