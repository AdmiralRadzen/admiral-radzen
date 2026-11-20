using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.ScrollContainer;

[Category("Interactions")]
public sealed class ScrollContainerTests : GalleryTest
{
    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task AdmiralRegionGetsKeyboardFocusBeforeItsLinkAndScrollsBothAxesAsync(string theme)
    {
        await StartPageAsync(theme, "en", width: 390, height: 850);
        await new GalleryPage(Page).NavigateAsync("/components/scroll-container");
        var region = Page.GetByRole(AriaRole.Region, new() { Name = "Admiral scroll area" });

        await Page.Locator("[data-doc-tab=api]").PressAsync("Tab");
        await Assertions.Expect(region).ToBeFocusedAsync();
        await Assertions.Expect(region).ToHaveCSSAsync("outline-style", "solid");
        await Assertions.Expect(region).ToHaveCSSAsync("outline-width", "2px");
        Assert.That(await region.EvaluateAsync<int>("el => el.scrollTop"), Is.Zero);

        await Page.Keyboard.PressAsync("ArrowDown");
        await Page.Keyboard.PressAsync("ArrowRight");
        await Page.WaitForFunctionAsync(
            "() => document.activeElement.scrollTop > 0 && document.activeElement.scrollLeft > 0");

        await Page.Keyboard.PressAsync("Tab");
        await Assertions.Expect(region.GetByRole(AriaRole.Link, new() { Name = "Typography" })).ToBeFocusedAsync();
    }

    [TestCase("admiral", true)]
    [TestCase("admiral", false)]
    [TestCase("admiral-dark", true)]
    [TestCase("admiral-dark", false)]
    public async Task DisabledAxisIgnoresWheelAndBothDisabledAxesRemoveTabStopAsync(string theme, bool disableHorizontal)
    {
        await StartPageAsync(theme, "en", width: 980, height: 920);
        await new GalleryPage(Page).NavigateAsync("/components/scroll-container");
        var demo = Page.GetByTestId("scroll-admiral-demo");
        var region = demo.GetByRole(AriaRole.Region);
        var horizontal = demo.GetByRole(AriaRole.Checkbox, new() { Name = "Horizontal" });
        var vertical = demo.GetByRole(AriaRole.Checkbox, new() { Name = "Vertical" });
        var previewBounds = await demo.Locator(".admiral-component-playground__preview").GetBoundsAsync();
        var regionBounds = await region.GetBoundsAsync();
        Assert.That(regionBounds.X, Is.GreaterThanOrEqualTo(previewBounds.X));
        Assert.That(regionBounds.X + regionBounds.Width, Is.LessThanOrEqualTo(previewBounds.X + previewBounds.Width));

        var disabled = disableHorizontal ? horizontal : vertical;
        var other = disableHorizontal ? vertical : horizontal;
        await disabled.UncheckAsync();
        await Assertions.Expect(region).ToHaveCSSAsync(disableHorizontal ? "overflow-x" : "overflow-y", "hidden");
        await Assertions.Expect(region).ToHaveAttributeAsync("tabindex", "0");
        await region.HoverAsync();
        await Page.Mouse.WheelAsync(180, 180);
        await Page.WaitForFunctionAsync(
            """
            disableHorizontal => {
                const region = document.querySelector('[data-testid="scroll-admiral-demo"] [role="region"]');
                return disableHorizontal ? region.scrollTop > 0 : region.scrollLeft > 0;
            }
            """,
            disableHorizontal);
        Assert.That(await region.EvaluateAsync<double>(
            "(el, disableHorizontal) => disableHorizontal ? el.scrollLeft : el.scrollTop", disableHorizontal), Is.Zero);

        await other.UncheckAsync();
        await Assertions.Expect(region).ToHaveCSSAsync("overflow-x", "hidden");
        await Assertions.Expect(region).ToHaveCSSAsync("overflow-y", "hidden");
        Assert.That(await region.GetAttributeAsync("tabindex"), Is.Null);
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task DirectHtmlRegionUsesNativeViewportAndTenPixelScrollbarAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/components/scroll-container");
        await Page.Locator("[data-doc-tab=theme]").ClickAsync();
        var region = Page.GetByRole(AriaRole.Region, new() { Name = "HTML scroll area" });
        await Assertions.Expect(region).ToHaveCSSAsync("overflow", "auto");
        await Assertions.Expect(region).ToHaveCSSAsync("scrollbar-width", "auto");
        await Assertions.Expect(region).ToHaveCSSAsync("scrollbar-color", "auto");

        Assert.That(await region.EvaluateAsync<bool>("""
            el => {
              const bar = getComputedStyle(el, '::-webkit-scrollbar');
              const thumb = getComputedStyle(el, '::-webkit-scrollbar-thumb');
              return bar.width === '10px' && bar.height === '10px'
                && thumb.minHeight === '20px' && thumb.minWidth === '20px'
                && thumb.borderLeftWidth === '2px' && thumb.backgroundClip === 'content-box';
            }
            """), Is.True, "The scrollbar uses the Admiral track and thumb geometry");

        await region.HoverAsync();
        await Page.Mouse.WheelAsync(180, 180);
        await Page.WaitForFunctionAsync("""
            () => {
                const region = document.querySelector('[aria-label="HTML scroll area"]');
                return region.scrollTop > 0 && region.scrollLeft > 0;
            }
            """);
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task NestedRadzenSplitterPanesScrollIndependentlyAndKeepNativeResizeAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/components/scroll-container");
        await Page.Locator("[data-doc-tab=theme]").ClickAsync();
        var splitter = Page.GetByTestId("scroll-splitter");
        var upper = splitter.GetByRole(AriaRole.Region, new() { Name = "Upper left pane" });
        var lower = splitter.GetByRole(AriaRole.Region, new() { Name = "Lower left pane" });
        var right = splitter.GetByRole(AriaRole.Region, new() { Name = "Right pane" });
        var unstyled = splitter.Locator(":scope > .rz-splitter-pane:not(.admiral-scroll-container)");
        await Assertions.Expect(unstyled).ToHaveCSSAsync("overflow", "hidden");

        await upper.HoverAsync();
        await Page.Mouse.WheelAsync(0, 100);
        await Page.WaitForFunctionAsync("""() => document.querySelector('[aria-label="Upper left pane"]').scrollTop > 0""");
        Assert.That(await lower.EvaluateAsync<int>("el => el.scrollTop"), Is.Zero);
        Assert.That(await right.EvaluateAsync<int>("el => el.scrollTop"), Is.Zero);

        await lower.PressAsync("ArrowDown");
        await Page.WaitForFunctionAsync("""() => document.querySelector('[aria-label="Lower left pane"]').scrollTop > 0""");
        Assert.That(await right.EvaluateAsync<int>("el => el.scrollTop"), Is.Zero);
        await right.HoverAsync();
        await Page.Mouse.WheelAsync(0, 100);
        await Page.WaitForFunctionAsync("""() => document.querySelector('[aria-label="Right pane"]').scrollTop > 0""");

        var separator = splitter.Locator(":scope > .rz-splitter-bar").GetByRole(AriaRole.Separator);
        var before = await separator.GetAttributeAsync("aria-valuenow");
        await separator.PressAsync("ArrowRight");
        await Assertions.Expect(separator).Not.ToHaveAttributeAsync("aria-valuenow", before!);
    }
}
