using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.StatusIndicator;

[Category("Interactions")]
public sealed class StatusIndicatorTests : GalleryTest
{
    private const string LongStatus = "DOCUMENT20261211ABCDEF0123456789ABCDEF0123456789ABCDEF0123456789ABCDEF0123456789";

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task PackagedIconKeepsItsSizeAndCanMoveToEitherSideAsync(string theme)
    {
        await StartPageAsync(theme, "en", width: 390, height: 800);
        await new GalleryPage(Page).NavigateAsync("/components/status-indicator");
        var demo = Page.GetByTestId("status-indicator-admiral-demo");
        var status = demo.GetByRole(AriaRole.Status);
        var label = status.Locator(".admiral-status-indicator__text");
        var icon = status.Locator(".admiral-status-indicator__icon");

        await Assertions.Expect(status).ToHaveCountAsync(1);
        await Assertions.Expect(status).ToHaveCSSAsync("height", "24px");
        await Assertions.Expect(label).ToHaveCSSAsync("font-size", "16px");
        await Assertions.Expect(icon).ToHaveAttributeAsync("aria-hidden", "true");
        await Assertions.Expect(icon).ToHaveAttributeAsync("data-admiral-icon-loaded", "service/check-outline");
        await Assertions.Expect(icon.Locator("svg")).ToBeVisibleAsync();
        await Assertions.Expect(icon).ToHaveCSSAsync("width", "20px");
        var labelBounds = await label.GetBoundsAsync();
        var iconBounds = await icon.GetBoundsAsync();
        Assert.That(labelBounds.X - (iconBounds.X + iconBounds.Width), Is.EqualTo(10).Within(0.5));

        await demo.GetByRole(AriaRole.Combobox, new() { Name = "Size" }).SelectOptionAsync("Small");
        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Icon at end" }).CheckAsync();
        await Assertions.Expect(status).ToHaveCSSAsync("height", "20px");
        await Assertions.Expect(label).ToHaveCSSAsync("font-size", "14px");
        await Assertions.Expect(icon).ToHaveCSSAsync("width", "16px");
        await Assertions.Expect(status.Locator(":scope > :last-child")).ToHaveClassAsync(new Regex("admiral-status-indicator__icon"));
        await Assertions.Expect(icon.Locator("svg")).ToBeVisibleAsync();
        labelBounds = await label.GetBoundsAsync();
        iconBounds = await icon.GetBoundsAsync();
        Assert.That(iconBounds.X - (labelBounds.X + labelBounds.Width), Is.EqualTo(10).Within(0.5));

        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Show icon" }).UncheckAsync();
        await Assertions.Expect(icon).ToHaveCountAsync(0);
        await Assertions.Expect(label).ToHaveTextAsync("Ready");
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task AllAppearancesHaveReadableTextAndKeepTheirMainIconColorsAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/components/status-indicator");
        var demo = Page.GetByTestId("status-indicator-admiral-demo");
        var status = demo.GetByRole(AriaRole.Status);
        var label = status.Locator(".admiral-status-indicator__text");
        var iconPath = status.Locator(".admiral-status-indicator__icon svg path");
        var appearance = demo.GetByRole(AriaRole.Combobox, new() { Name = "Appearance" });
        var colors = theme == "admiral-dark"
            ? new[] { "rgb(130, 134, 139)", "rgb(57, 132, 255)", "rgb(22, 145, 63)", "rgb(239, 80, 24)", "rgb(234, 60, 60)" }
            : new[] { "rgb(116, 118, 123)", "rgb(0, 98, 255)", "rgb(27, 160, 73)", "rgb(255, 92, 34)", "rgb(217, 32, 32)" };
        string[] names = ["Neutral", "Primary", "Success", "Warning", "Danger"];

        var background = await status.EvaluateAsync<string>("""
            el => {
                for (let surface = el; surface; surface = surface.parentElement) {
                    const color = getComputedStyle(surface).backgroundColor;
                    if (color !== 'rgba(0, 0, 0, 0)') return color;
                }
                return 'rgb(255, 255, 255)';
            }
            """);

        foreach (var (name, iconColor) in names.Zip(colors))
        {
            await appearance.SelectOptionAsync(name);
            await Assertions.Expect(iconPath).ToHaveCSSAsync("fill", iconColor);
            Assert.That(ColorContrast.Ratio(await label.GetCssAsync("color"), background),
                Is.GreaterThanOrEqualTo(4.5), name);
        }
    }

    [TestCase("admiral", false)]
    [TestCase("admiral-dark", false)]
    [TestCase("admiral", true)]
    [TestCase("admiral-dark", true)]
    public async Task LongStatusWrapsWithinThePreviewAndKeepsItsIconAsync(string theme, bool themeOnly)
    {
        await StartPageAsync(theme, "en", width: 320, height: 800);
        await new GalleryPage(Page).NavigateAsync("/components/status-indicator");
        if (themeOnly)
        {
            await Page.Locator("[data-doc-tab=theme]").ClickAsync();
        }

        var demo = Page.GetByTestId(themeOnly ? "status-indicator-radzen-demo" : "status-indicator-admiral-demo");
        var input = demo.GetByRole(AriaRole.Textbox, new() { Name = "Text" });
        var status = demo.GetByRole(AriaRole.Status);
        var label = status.Locator(".admiral-status-indicator__text");
        var icon = status.Locator(".admiral-status-indicator__icon");
        await input.FillAsync(LongStatus);
        await input.PressAsync("Tab");
        await Assertions.Expect(label).ToHaveTextAsync(LongStatus);
        await Assertions.Expect(icon).ToBeVisibleAsync();
        await Assertions.Expect(icon).ToHaveCSSAsync("width", themeOnly ? "16px" : "20px");

        var previewBounds = await demo.Locator(".admiral-component-playground__preview").GetBoundsAsync();
        var statusBounds = await status.GetBoundsAsync();
        var labelBounds = await label.GetBoundsAsync();
        var iconBounds = await icon.GetBoundsAsync();
        Assert.That(labelBounds.Height, Is.GreaterThan(24));
        Assert.That(statusBounds.X, Is.GreaterThanOrEqualTo(previewBounds.X));
        Assert.That(statusBounds.X + statusBounds.Width, Is.LessThanOrEqualTo(previewBounds.X + previewBounds.Width + 0.5));
        Assert.That(await label.EvaluateAsync<bool>("el => el.scrollWidth <= el.clientWidth + 1"), Is.True);
        Assert.That(themeOnly ? iconBounds.X - labelBounds.X - labelBounds.Width : labelBounds.X - iconBounds.X - iconBounds.Width,
            Is.EqualTo(10).Within(0.5));

        if (themeOnly)
        {
            await Assertions.Expect(icon).ToHaveTextAsync("check");
            await Assertions.Expect(icon).ToHaveCSSAsync("font-family", new Regex("Admiral Material Symbols"));
            Assert.That(await icon.EvaluateAsync<bool>("""
                async el => (await document.fonts.load('16px ' + getComputedStyle(el).fontFamily, 'check')).length > 0
                """), Is.True);
        }
    }
}
