using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.Badge;

[Category("Interactions")]
public sealed class BadgeTests : GalleryTest
{
    private const string LongLabel = "DOCUMENT20261211ABCDEF0123456789ABCDEF0123456789ABCDEF0123456789ABCDEF";

    [TestCase("admiral", false)]
    [TestCase("admiral-dark", false)]
    [TestCase("admiral", true)]
    [TestCase("admiral-dark", true)]
    public async Task LongLabelWrapsInsideThePreviewAsync(string theme, bool themeOnly)
    {
        await StartPageAsync(theme, "en", width: 320, height: 800);
        await new GalleryPage(Page).NavigateAsync("/components/badge");
        if (themeOnly)
        {
            await Page.Locator("[data-doc-tab=theme]").ClickAsync();
        }

        var demo = Page.GetByTestId(themeOnly ? "badge-radzen-demo" : "badge-admiral-demo");
        var badge = demo.Locator(".rz-badge");
        var input = demo.GetByRole(AriaRole.Textbox, new() { Name = "Text" });
        await input.FillAsync(LongLabel);
        await input.PressAsync("Tab");
        await Assertions.Expect(badge).ToHaveTextAsync(LongLabel);
        var preview = await demo.Locator(".admiral-component-playground__preview").GetBoundsAsync();
        var bounds = await badge.GetBoundsAsync();
        Assert.That(bounds.Height, Is.GreaterThan(20));
        Assert.That(bounds.X, Is.GreaterThanOrEqualTo(preview.X));
        Assert.That(bounds.X + bounds.Width, Is.LessThanOrEqualTo(preview.X + preview.Width + 0.5));
        Assert.That(await badge.EvaluateAsync<bool>("el => el.scrollWidth <= el.clientWidth + 1"), Is.True);
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task AdmiralKeepsShortBadgeGeometryAndLabelsTheRenderedContentAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/components/badge");
        var demo = Page.GetByTestId("badge-admiral-demo");
        var badge = demo.Locator(".rz-badge");
        await Assertions.Expect(badge).ToHaveAttributeAsync("aria-label", "Amount 8");
        await Assertions.Expect(badge).ToHaveCSSAsync("height", "20px");
        await Assertions.Expect(badge).ToHaveCSSAsync("border-radius", "10px");
        await Assertions.Expect(badge).ToHaveCSSAsync("padding-inline-start", "6px");

        await demo.GetByRole(AriaRole.Combobox, new() { Name = "Dimension" }).SelectOptionAsync("S");
        await Assertions.Expect(badge).ToHaveCSSAsync("height", "16px");
        await Assertions.Expect(badge).ToHaveCSSAsync("border-radius", "8px");
        await Assertions.Expect(badge).ToHaveCSSAsync("padding-inline-start", "5px");
        var template = Page.GetByTestId("badge-template");
        await Assertions.Expect(template).ToHaveTextAsync("Ready");
        Assert.That(await template.GetAttributeAsync("aria-label"), Is.Null);
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task AdmiralRetainsSemanticFillsWithReadableInkAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/components/badge");
        var demo = Page.GetByTestId("badge-admiral-demo");
        var badge = demo.Locator(".rz-badge");
        var appearance = demo.GetByRole(AriaRole.Combobox, new() { Name = "Appearance" });
        var colors = theme == "admiral-dark"
            ? new[] { "rgb(57, 132, 255)", "rgb(239, 80, 24)", "rgb(22, 145, 63)", "rgb(234, 60, 60)", "rgb(130, 134, 139)", "rgb(255, 255, 255)" }
            : new[] { "rgb(0, 98, 255)", "rgb(255, 92, 34)", "rgb(27, 160, 73)", "rgb(217, 32, 32)", "rgb(116, 118, 123)", "rgb(255, 255, 255)" };
        string[] names = ["Info", "Warning", "Success", "Error", "Grey", "WhiteBlue"];

        foreach (var (name, background) in names.Zip(colors))
        {
            await appearance.SelectOptionAsync(name);
            await Assertions.Expect(badge).ToHaveCSSAsync("background-color", background);
            Assert.That(ColorContrast.Ratio(await badge.GetCssAsync("color"), background), Is.GreaterThanOrEqualTo(4.5), name);
        }
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task BadgeDotsKeepTheirDiameterInFlexRowsAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/components/badge");
        var grid = Page.GetByTestId("badge-dot-grid");

        foreach (var (name, size) in new[] { ("Xs", 6), ("S", 8), ("M", 10), ("L", 12) })
        {
            var dot = grid.GetByRole(AriaRole.Status, new() { Name = $"Info {name}", Exact = true });
            await Assertions.Expect(dot).ToHaveCSSAsync("width", $"{size}px");
            await Assertions.Expect(dot).ToHaveCSSAsync("height", $"{size}px");
            var widthInFlex = await dot.EvaluateAsync<double>("""
                el => {
                    const row = document.createElement('span');
                    row.style.cssText = 'display:flex;width:5px';
                    const clone = el.cloneNode(true);
                    el.after(row);
                    row.append(clone);
                    const width = clone.getBoundingClientRect().width;
                    row.remove();
                    return width;
                }
                """);
            Assert.That(widthInFlex, Is.EqualTo(size).Within(0.5));
        }

        await Page.Locator("[data-doc-tab=theme]").ClickAsync();
        var native = Page.GetByTestId("badge-dot-theme-demo").Locator(".admiral-badge-dot");
        await Assertions.Expect(native).ToHaveAttributeAsync("aria-hidden", "true");
        await Assertions.Expect(native).ToHaveCSSAsync("width", "8px");
        await Assertions.Expect(native).ToHaveCSSAsync("background-color",
            theme == "admiral-dark" ? "rgb(57, 132, 255)" : "rgb(0, 98, 255)");
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task RadzenBadgeKeepsNativeVariantsShadeAndPillShapeAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/components/badge");
        await Page.Locator("[data-doc-tab=theme]").ClickAsync();
        var demo = Page.GetByTestId("badge-radzen-demo");
        var badge = demo.Locator(".rz-badge");
        var style = demo.GetByRole(AriaRole.Combobox, new() { Name = "BadgeStyle" });
        var variant = demo.GetByRole(AriaRole.Combobox, new() { Name = "Variant" });
        var shade = demo.GetByRole(AriaRole.Combobox, new() { Name = "Shade" });

        await Assertions.Expect(badge).ToHaveCSSAsync("border-radius", "4px");
        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "IsPill" }).CheckAsync();
        await Assertions.Expect(badge).ToHaveCSSAsync("border-radius", "10px");

        foreach (var name in new[] { "Primary", "Info", "Success", "Warning", "Danger", "Secondary", "Base", "Light", "Dark" })
        {
            await style.SelectOptionAsync(name);
            await Assertions.Expect(badge).ToHaveClassAsync(new Regex($"\\brz-badge-{name.ToLowerInvariant()}\\b"));
            Assert.That(ColorContrast.Ratio(await badge.GetCssAsync("color"), await badge.GetCssAsync("background-color")),
                Is.GreaterThanOrEqualTo(4.5), name);
        }

        await style.SelectOptionAsync("Warning");
        await variant.SelectOptionAsync("Outlined");
        await Assertions.Expect(badge).ToHaveCSSAsync("background-color", "rgba(0, 0, 0, 0)");
        await Assertions.Expect(badge).Not.ToHaveCSSAsync("box-shadow", "none");
        var defaultColor = await badge.GetCssAsync("color");
        await shade.SelectOptionAsync("Darker");
        await Assertions.Expect(badge).ToHaveClassAsync(new Regex(@"\brz-shade-darker\b"));
        await Assertions.Expect(badge).Not.ToHaveCSSAsync("color", defaultColor);
        await variant.SelectOptionAsync("Text");
        await Assertions.Expect(badge).ToHaveCSSAsync("background-color", "rgba(0, 0, 0, 0)");
        await Assertions.Expect(badge).ToHaveCSSAsync("box-shadow", "none");
    }
}
