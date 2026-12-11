using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.Tag;

[Category("Interactions")]
public sealed class TagTests : GalleryTest
{
    private const string Label = "Long status to test truncation";

    [TestCase("admiral", "rgba(0, 0, 0, 0.12)", "rgb(195, 244, 211)")]
    [TestCase("admiral-dark", "rgba(255, 255, 255, 0.12)", "rgb(14, 59, 30)")]
    public async Task HoverUsesTheColorOfTheCurrentStatusModeAsync(string theme, string dotHover, string backgroundHover)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/components/tag");
        var demo = Page.GetByTestId("tag-admiral-demo");
        var tag = demo.GetByRole(AriaRole.Button, new() { Name = Label, Exact = true });

        await tag.HoverAsync();
        await Assertions.Expect(tag).ToHaveCSSAsync("background-color", dotHover);
        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Background", Exact = true }).CheckAsync();
        await tag.HoverAsync();
        await Assertions.Expect(tag).ToHaveCSSAsync("background-color", backgroundHover);

        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Custom colors" }).CheckAsync();
        var customFill = await tag.GetCssAsync("background-color");
        await tag.HoverAsync();
        await Assertions.Expect(tag).Not.ToHaveCSSAsync("background-color", backgroundHover);
        await Assertions.Expect(tag).Not.ToHaveCSSAsync("background-color", customFill);
        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "No border" }).CheckAsync();
        await Assertions.Expect(tag).ToHaveCSSAsync("border-top-color", "rgba(0, 0, 0, 0)");
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task CustomNeutralDotAndBackgroundIconFitWithTruncatedLabelAsync(string theme)
    {
        await StartPageAsync(theme, "en", width: 390, height: 800);
        await new GalleryPage(Page).NavigateAsync("/components/tag");
        var demo = Page.GetByTestId("tag-admiral-demo");
        var tag = demo.GetByRole(AriaRole.Button, new() { Name = Label, Exact = true });
        var dot = tag.Locator(".admiral-tag__dot");
        var icon = tag.Locator(".admiral-tag__icon");
        var text = tag.Locator(".admiral-tag__text");

        await demo.GetByRole(AriaRole.Combobox, new() { Name = "Kind" }).SelectOptionAsync("Neutral");
        await Assertions.Expect(dot).ToHaveCountAsync(0);
        await Assertions.Expect(tag).ToHaveCSSAsync("height", "24px");
        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Custom colors" }).CheckAsync();
        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Icon", Exact = true }).CheckAsync();
        await Assertions.Expect(dot).ToHaveCSSAsync("width", "8px");
        await Assertions.Expect(dot).ToHaveAttributeAsync("aria-hidden", "true");
        Assert.That(await dot.GetCssAsync("background-color"), Is.Not.EqualTo("rgba(0, 0, 0, 0)"));
        await Assertions.Expect(icon).ToHaveCountAsync(0);

        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Background", Exact = true }).CheckAsync();
        await demo.GetByRole(AriaRole.Combobox, new() { Name = "Size" }).SelectOptionAsync("Small");
        await demo.GetByRole(AriaRole.Combobox, new() { Name = "Width" }).SelectOptionAsync("130px");
        await Assertions.Expect(dot).ToHaveCountAsync(0);
        await Assertions.Expect(icon.Locator("svg")).ToBeVisibleAsync();
        await Assertions.Expect(icon).ToHaveAttributeAsync("aria-hidden", "true");
        await Assertions.Expect(tag).ToHaveCSSAsync("height", "20px");
        await Assertions.Expect(tag).ToHaveCSSAsync("width", "130px");
        await Assertions.Expect(text).ToHaveCSSAsync("text-overflow", "ellipsis");
        await Assertions.Expect(tag).ToHaveAttributeAsync("title", Label);
        Assert.That(await text.EvaluateAsync<bool>("el => el.scrollWidth > el.clientWidth"), Is.True);
        var iconBounds = await icon.GetBoundsAsync();
        var textBounds = await text.GetBoundsAsync();
        Assert.That(textBounds.X - (iconBounds.X + iconBounds.Width), Is.EqualTo(4).Within(0.5));
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task OnlyEnabledInteractiveTagsHaveKeyboardActionsAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/components/tag");
        var demo = Page.GetByTestId("tag-admiral-demo");
        var tag = demo.GetByRole(AriaRole.Button, new() { Name = Label, Exact = true });
        var count = demo.Locator("output");

        await tag.PressAsync("Enter");
        await Assertions.Expect(tag).ToBeFocusedAsync();
        await Assertions.Expect(tag).ToHaveCSSAsync("outline-style", "solid");
        await tag.PressAsync("Space");
        await Assertions.Expect(count).ToHaveTextAsync("Clicks: 2");
        var enabledColor = await tag.GetCssAsync("color");

        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Disabled" }).CheckAsync();
        await Assertions.Expect(tag).ToBeDisabledAsync();
        await Assertions.Expect(tag).Not.ToHaveCSSAsync("color", enabledColor);
        var disabledBackground = await tag.GetCssAsync("background-color");
        await tag.HoverAsync();
        await Assertions.Expect(tag).ToHaveCSSAsync("background-color", disabledBackground);
        await tag.EvaluateAsync("el => el.click()");
        await Assertions.Expect(count).ToHaveTextAsync("Clicks: 2");

        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Click", Exact = true }).UncheckAsync();
        await Assertions.Expect(tag).ToHaveCountAsync(0);
        await Assertions.Expect(demo.GetByText(Label, new() { Exact = true })).ToBeVisibleAsync();
    }

    [TestCase("admiral", "rgb(195, 244, 211)")]
    [TestCase("admiral-dark", "rgb(14, 59, 30)")]
    public async Task ThemeOnlyPreservesNativeBadgeVariantsAndStylesNativeTagButtonAsync(string theme, string hoverColor)
    {
        await StartPageAsync(theme, "en", width: 390, height: 800);
        await new GalleryPage(Page).NavigateAsync("/components/tag");
        await Page.Locator("[data-doc-tab=theme]").ClickAsync();
        var demo = Page.GetByTestId("tag-radzen-demo");
        var badge = demo.Locator(".rz-badge").Filter(new() { HasText = Label });
        var tag = demo.GetByRole(AriaRole.Button, new() { Name = "Success", Exact = true });

        var success = await badge.GetCssAsync("background-color");
        await demo.GetByRole(AriaRole.Combobox, new() { Name = "BadgeStyle" }).SelectOptionAsync("Danger");
        await Assertions.Expect(badge).ToHaveClassAsync(new Regex(@"\brz-badge-danger\b"));
        await Assertions.Expect(badge).Not.ToHaveCSSAsync("background-color", success);
        var variant = demo.GetByRole(AriaRole.Combobox, new() { Name = "Variant" });
        await variant.SelectOptionAsync("Flat");
        await Assertions.Expect(badge).ToHaveClassAsync(new Regex(@"\brz-variant-flat\b"));
        await variant.SelectOptionAsync("Outlined");
        await Assertions.Expect(badge).ToHaveCSSAsync("background-color", "rgba(0, 0, 0, 0)");
        await Assertions.Expect(badge).Not.ToHaveCSSAsync("box-shadow", "none");

        await tag.HoverAsync();
        await Assertions.Expect(tag).ToHaveCSSAsync("background-color", hoverColor);
        await tag.PressAsync("Space");
        await Assertions.Expect(tag).ToHaveCSSAsync("outline-style", "solid");
        await Assertions.Expect(demo.Locator("output")).ToHaveTextAsync("Clicks: 1");
    }
}
