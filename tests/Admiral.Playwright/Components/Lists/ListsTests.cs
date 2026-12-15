using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.Lists;

[Category("Interactions")]
public sealed class ListsTests : GalleryTest
{
    private static readonly string _longWord = string.Concat(Enumerable.Repeat("DocumentIdentifier0123456789", 8));

    [TestCase("admiral", "rgb(116, 118, 123)", "rgb(0, 98, 255)")]
    [TestCase("admiral-dark", "rgb(130, 134, 139)", "rgb(57, 132, 255)")]
    public async Task MarkerStylesKeepTheirAlignmentAndDefaultOrCustomColorsAsync(string theme, string neutral, string primary)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/components/lists");
        var demo = Page.GetByTestId("lists-admiral-demo");
        var list = demo.GetByRole(AriaRole.List);
        var item = list.GetByRole(AriaRole.Listitem).First;
        var marker = demo.GetByRole(AriaRole.Combobox, new() { Name = "Marker" });

        await Assertions.Expect(list).ToHaveAttributeAsync("data-style", "numbers");
        Assert.That(await ReadMarkerAsync(item, "content"), Does.Contain("counters(admiral-list-counter"));
        foreach (var (option, style, counter) in new[]
        {
            ("LowerLetters", "lowerletters", "admiral-lower-cyrillic"),
            ("UpperLetters", "upperletters", "admiral-upper-cyrillic")
        })
        {
            await marker.SelectOptionAsync(option);
            await Assertions.Expect(list).ToHaveAttributeAsync("data-style", style);
            Assert.That(await ReadMarkerAsync(item, "content"), Does.Contain(counter));
            Assert.That(await ReadMarkerAsync(item, "justify-content"), Is.EqualTo("flex-start"));
        }

        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Ordered", Exact = true }).UncheckAsync();
        await Assertions.Expect(list).ToHaveAttributeAsync("data-style", "bullet");
        Assert.That(await ReadMarkerAsync(item, "color"), Is.EqualTo(neutral));
        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Custom marker color" }).CheckAsync();
        await Assertions.Expect(list).ToHaveAttributeAsync("style", new Regex("--admiral-list-marker-color"));
        Assert.That(await ReadMarkerAsync(item, "color"), Is.EqualTo(primary));

        await marker.SelectOptionAsync("Virgule");
        await Assertions.Expect(list).ToHaveAttributeAsync("data-style", "virgule");
        Assert.That(await ReadMarkerAsync(item, "content"), Does.Contain("—"));
        Assert.That(await ReadMarkerAsync(item, "color"), Is.EqualTo(primary));
    }

    [TestCase("admiral", "rgb(116, 118, 123)", "rgb(0, 98, 255)")]
    [TestCase("admiral-dark", "rgb(130, 134, 139)", "rgb(57, 132, 255)")]
    public async Task LongIconListTextWrapsUnderTheTextAtBothSizesAsync(string theme, string neutral, string primary)
    {
        await StartPageAsync(theme, "en", width: 390, height: 900);
        await new GalleryPage(Page).NavigateAsync("/components/lists");
        var demo = Page.GetByTestId("lists-admiral-demo");
        var input = demo.GetByRole(AriaRole.Textbox, new() { Name = "Text" });
        var list = demo.GetByRole(AriaRole.List);

        await input.FillAsync(_longWord);
        await input.PressAsync("Tab");
        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Ordered", Exact = true }).UncheckAsync();
        await demo.GetByRole(AriaRole.Combobox, new() { Name = "Marker" }).SelectOptionAsync("Icon");
        var label = list.GetByText(_longWord, new() { Exact = true });
        var icon = list.Locator(".admiral-list-icon").First;
        await Assertions.Expect(icon.Locator("svg")).ToBeVisibleAsync();
        await Assertions.Expect(icon).ToHaveAttributeAsync("aria-hidden", "true");
        await Assertions.Expect(icon).ToHaveCSSAsync("color", neutral);
        var explicitColor = await list.Locator(".admiral-list-icon").Last.GetCssAsync("color");
        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Custom marker color" }).CheckAsync();
        await Assertions.Expect(icon).ToHaveCSSAsync("color", primary);
        await Assertions.Expect(list.Locator(".admiral-list-icon").Last).ToHaveCSSAsync("color", explicitColor);

        var dimensionControl = demo.GetByRole(AriaRole.Combobox, new() { Name = "Dimension" });
        foreach (var (dimension, size) in new[] { ("M", 24), ("S", 20) })
        {
            await dimensionControl.SelectOptionAsync(dimension);
            await Assertions.Expect(icon).ToHaveCSSAsync("width", $"{size}px");
            await Assertions.Expect(icon).ToHaveCSSAsync("font-size", $"{size}px");
            var lines = await label.EvaluateAsync<double[][]>("""
                el => {
                    const range = document.createRange();
                    range.selectNodeContents(el);
                    return Array.from(range.getClientRects(), line => [line.left, line.right]);
                }
                """);
            var bounds = await demo.Locator(".admiral-component-playground__preview").GetBoundsAsync();
            var markerBounds = await icon.GetBoundsAsync();
            Assert.That(lines, Has.Length.GreaterThan(1));
            foreach (var line in lines)
            {
                Assert.That(line[0] - (markerBounds.X + markerBounds.Width), Is.EqualTo(8).Within(0.5));
                Assert.That(line[1], Is.LessThanOrEqualTo(bounds.X + bounds.Width));
            }
        }
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task OuterGapSeparatesTheNestedListAndInnerGapSeparatesItsItemsAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/components/lists");
        var outer = Page.GetByTestId("lists-nested-demo");
        var unordered = outer.Locator("ul");
        var ordered = outer.Locator("ol");
        await Assertions.Expect(outer).ToHaveCSSAsync("row-gap", "16px");
        await Assertions.Expect(unordered).ToHaveCSSAsync("margin-block-start", "16px");
        await Assertions.Expect(unordered).ToHaveCSSAsync("row-gap", "4px");
        await Assertions.Expect(ordered).ToHaveCSSAsync("margin-block-start", "16px");
        await Assertions.Expect(ordered).ToHaveCSSAsync("row-gap", "8px");
        await Assertions.Expect(unordered.GetByRole(AriaRole.Listitem).First).ToHaveCSSAsync("line-height", "20px");
        await Assertions.Expect(ordered.GetByRole(AriaRole.Listitem).First).ToHaveCSSAsync("line-height", "24px");
        await Assertions.Expect(outer.GetByRole(AriaRole.Listitem)).ToHaveCountAsync(6);
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task ThemeOnlyPreservesNativeNumberingAndSizesADirectRadzenMarkerAsync(string theme)
    {
        await StartPageAsync(theme, "en", width: 390, height: 900);
        await new GalleryPage(Page).NavigateAsync("/components/lists");
        await Page.Locator("[data-doc-tab=theme]").ClickAsync();
        var demo = Page.GetByTestId("lists-theme-demo");
        var native = demo.Locator("ol");
        var iconList = demo.Locator("#lists-theme-icon");
        var icon = iconList.Locator(".admiral-list-icon.rzi");
        await Assertions.Expect(native).ToHaveAttributeAsync("start", "3");
        await Assertions.Expect(native).ToHaveCSSAsync("list-style-type", "decimal");
        await Assertions.Expect(native.Locator(":scope > li").First).ToHaveCSSAsync("display", "list-item");
        await Assertions.Expect(native.Locator("ul")).Not.ToHaveCSSAsync("list-style-type", "none");
        await Assertions.Expect(native.GetByRole(AriaRole.Listitem)).ToHaveCountAsync(3);
        await Assertions.Expect(icon.Locator("svg")).ToBeVisibleAsync();
        await Assertions.Expect(icon).ToHaveAttributeAsync("aria-hidden", "true");
        await Assertions.Expect(icon).ToHaveCSSAsync("width", "20px");
        await Assertions.Expect(iconList.GetByRole(AriaRole.Listitem)).ToHaveCSSAsync("line-height", "20px");
        await Assertions.Expect(iconList.Locator(".admiral-list-item__content")).ToHaveCSSAsync("padding-inline-start", "28px");
    }

    private static Task<string> ReadMarkerAsync(ILocator item, string property) =>
        item.EvaluateAsync<string>("(el, property) => getComputedStyle(el, '::before').getPropertyValue(property)", property);
}
