using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.Accordion;

[Category("Interactions")]
public sealed class AccordionTests : GalleryTest
{
    [TestCase("admiral", "rgb(178, 181, 184)", "rgba(0, 0, 0, 0.05)", "rgba(0, 0, 0, 0.12)")]
    [TestCase("admiral-dark", "rgb(81, 83, 87)", "rgba(255, 255, 255, 0.06)", "rgba(255, 255, 255, 0.12)")]
    public async Task DirectAccordionStylesDisabledHoverAndPressedStatesAsync(string theme, string muted, string hover, string pressed)
    {
        await StartPageAsync(theme, "en");
        var demo = await OpenDemoAsync(native: true);
        var disabled = demo.GetByRole(AriaRole.Button, new() { Name = "Unavailable section" });
        var enabled = demo.GetByRole(AriaRole.Button, new() { Name = "Payment details" });
        var chevron = enabled.Locator(".rz-accordion-toggle-icon");
        var background = await enabled.Locator("..").GetCssAsync("background-color");
        Assert.That(ColorContrast.Ratio(await chevron.GetCssAsync("color"), background), Is.GreaterThanOrEqualTo(3));

        await disabled.HoverAsync();
        await Assertions.Expect(disabled).ToBeDisabledAsync();
        await Assertions.Expect(disabled).ToHaveCSSAsync("color", muted);
        await Assertions.Expect(disabled.Locator(".rz-accordion-toggle-icon")).ToHaveCSSAsync("color", muted);
        await Assertions.Expect(disabled).ToHaveCSSAsync("background-color", "rgba(0, 0, 0, 0)");
        await Assertions.Expect(disabled).ToHaveCSSAsync("cursor", "not-allowed");

        await enabled.HoverAsync();
        await Assertions.Expect(enabled).ToHaveCSSAsync("background-color", hover);
        await Page.Mouse.DownAsync();
        await Assertions.Expect(enabled).ToHaveCSSAsync("background-color", pressed);
        await Page.Mouse.MoveAsync(0, 0);
        await Page.Mouse.UpAsync();
        await Assertions.Expect(enabled).ToHaveAttributeAsync("aria-expanded", "false");
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task LongHeadingWrapsAndKeepsChevronInsideTheHeaderAsync(string theme)
    {
        await StartPageAsync(theme, "en", width: 320, height: 850);
        var demo = await OpenDemoAsync(native: true);
        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Long title" }).CheckAsync();
        var header = demo.GetByRole(AriaRole.Button, new() { NameRegex = new Regex("^InternationalTransaction") });
        var icon = header.Locator(".rz-accordion-toggle-icon");
        var bounds = await header.GetBoundsAsync();
        var chevron = await icon.GetBoundsAsync();
        Assert.That(chevron.Width, Is.EqualTo(24).Within(1));
        Assert.That(chevron.X + chevron.Width, Is.LessThanOrEqualTo(bounds.X + bounds.Width));
        Assert.That(bounds.Height, Is.GreaterThan(56));
        await Assertions.Expect(icon).ToHaveCSSAsync("margin-inline-start", "8px");
        await Assertions.Expect(icon).ToHaveCSSAsync("margin-inline-end", "0px");
        await header.ClickAsync();
        await Assertions.Expect(header).ToHaveAttributeAsync("aria-expanded", "true");
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task CompactSizeMatchesHeaderAndPanelGeometryAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        var demo = await OpenDemoAsync(native: false);
        var header = demo.GetByRole(AriaRole.Button, new() { Name = "Payment details" });
        await Assertions.Expect(header).ToHaveCSSAsync("font-size", "16px");
        await demo.GetByRole(AriaRole.Combobox, new() { Name = "Size" }).SelectOptionAsync("m");
        await Assertions.Expect(header).ToHaveCSSAsync("font-size", "14px");
        await Assertions.Expect(header).ToHaveCSSAsync("line-height", "20px");
        await Assertions.Expect(header).ToHaveCSSAsync("padding-top", "10px");
        await Assertions.Expect(header.Locator(".rz-accordion-toggle-icon")).ToHaveCSSAsync("width", "20px");

        await header.ClickAsync();
        var panel = demo.Locator(".rz-accordion-content").Filter(new() { HasText = "Payment schedule and reference." });
        await Assertions.Expect(panel).ToBeVisibleAsync();
        await Assertions.Expect(panel).ToHaveCSSAsync("font-size", "14px");
        await Assertions.Expect(panel).ToHaveCSSAsync("line-height", "20px");
    }

    [TestCase("admiral", "Server")]
    [TestCase("admiral-dark", "Server")]
    [TestCase("admiral", "Client")]
    [TestCase("admiral-dark", "Client")]
    public async Task DirectAccordionRetainsSingleAndMultipleExpansionAsync(string theme, string mode)
    {
        await StartPageAsync(theme, "en");
        var demo = await OpenDemoAsync(native: true);
        await demo.GetByRole(AriaRole.Combobox, new() { Name = "Render mode" }).SelectOptionAsync(mode);
        var first = demo.GetByRole(AriaRole.Button, new() { Name = "Payment details" });
        var last = demo.GetByRole(AriaRole.Button, new() { Name = "Recipient details" });
        var action = demo.GetByRole(AriaRole.Status);

        await first.ClickAsync();
        await Assertions.Expect(first).ToHaveAttributeAsync("aria-expanded", "true");
        await last.PressAsync("Enter");
        await Assertions.Expect(first).ToHaveAttributeAsync("aria-expanded", "false");
        await Assertions.Expect(last).ToHaveAttributeAsync("aria-expanded", "true");
        await Assertions.Expect(action).ToHaveTextAsync("Opened section 3");

        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Multiple open sections" }).CheckAsync();
        await first.ClickAsync();
        await last.PressAsync("Space");
        await Assertions.Expect(first).ToHaveAttributeAsync("aria-expanded", "true");
        await Assertions.Expect(last).ToHaveAttributeAsync("aria-expanded", "true");
        await last.PressAsync("Space");
        await Assertions.Expect(last).ToHaveAttributeAsync("aria-expanded", "false");
        await Assertions.Expect(action).ToHaveTextAsync("Closed section 3");
    }

    [TestCase("admiral", "Server")]
    [TestCase("admiral-dark", "Server")]
    [TestCase("admiral", "Client")]
    [TestCase("admiral-dark", "Client")]
    public async Task ArrowNavigationSkipsDisabledHeaderAndShowsFocusAsync(string theme, string mode)
    {
        await StartPageAsync(theme, "en");
        var demo = await OpenDemoAsync(native: true);
        await demo.GetByRole(AriaRole.Combobox, new() { Name = "Render mode" }).SelectOptionAsync(mode);
        var first = demo.GetByRole(AriaRole.Button, new() { Name = "Payment details" });
        var last = demo.GetByRole(AriaRole.Button, new() { Name = "Recipient details" });

        await first.PressAsync("ArrowDown");
        await Assertions.Expect(last).ToBeFocusedAsync();
        await Assertions.Expect(last.Locator("..")).ToHaveCSSAsync("outline-style", "solid");
        await Page.Keyboard.PressAsync("Home");
        await Assertions.Expect(first).ToBeFocusedAsync();
        await Page.Keyboard.PressAsync("End");
        await Assertions.Expect(last).ToBeFocusedAsync();
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task AccordionStillLoadsNestedTableOnDemandAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/tables");
        var loader = Page.GetByRole(AriaRole.Button, new() { Name = "Load payment table" });
        await loader.ClickAsync();
        var panel = Page.Locator(".rz-accordion-content").Filter(new() { Has = Page.Locator(".rz-data-grid") });
        await Assertions.Expect(panel.Locator("tbody .rz-data-row").First).ToBeVisibleAsync();
        await Assertions.Expect(panel.Locator("[data-admiral-icon-loaded='system/edit-outline'] svg").First).ToBeVisibleAsync();
        await loader.ClickAsync();
        await Assertions.Expect(panel).ToBeHiddenAsync();
    }

    private async Task<ILocator> OpenDemoAsync(bool native)
    {
        await new GalleryPage(Page).NavigateAsync("/components/accordion");
        var demo = Page.GetByTestId("accordion-demo");
        if (native)
        {
            await Page.Locator("[data-doc-tab=theme]").ClickAsync();
            await Assertions.Expect(demo.Locator(".rz-accordion[data-admiral-accordion-size]")).ToHaveCountAsync(0);
        }

        return demo;
    }
}
