using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.Spinner;

[Category("Interactions")]
public sealed class SpinnerTests : GalleryTest
{
    [TestCase("admiral", "rgb(0, 98, 255)")]
    [TestCase("admiral-dark", "rgb(57, 132, 255)")]
    public async Task AdmiralSpinnerKeepsItsSizeInsideFlexAndStopsRotatingForReducedMotionAsync(string theme, string primary)
    {
        await StartPageAsync(theme, "en", width: 320, height: 740);
        await new GalleryPage(Page).NavigateAsync("/components/spinner");
        var demo = Page.GetByTestId("spinner-admiral-demo");
        var spinner = demo.GetByRole(AriaRole.Alert);
        var svg = spinner.Locator("svg");
        await Assertions.Expect(spinner).ToHaveAccessibleNameAsync("Loading");
        await Assertions.Expect(svg).ToHaveAttributeAsync("aria-hidden", "true");
        await Assertions.Expect(svg).ToHaveCSSAsync("animation-duration", "1s");
        await Assertions.Expect(svg.Locator("path")).ToHaveCSSAsync("fill", primary);

        var select = demo.GetByRole(AriaRole.Combobox);
        foreach (var (name, size) in new[] { ("Small", 16), ("MediumSmall", 20), ("Medium", 24), ("Large", 48), ("Xl", 64) })
        {
            await select.SelectOptionAsync(name);
            await Assertions.Expect(svg).ToHaveAttributeAsync("viewBox", $"0 0 {size} {size}");
            await Assertions.Expect(spinner).ToHaveCSSAsync("width", $"{size}px");
            await Assertions.Expect(spinner).ToHaveCSSAsync("height", $"{size}px");
        }

        var surface = demo.GetByTestId("spinner-surface");
        await surface.EvaluateAsync("el => { el.style.width = '12px'; el.style.padding = '0'; }");
        await Assertions.Expect(spinner).ToHaveCSSAsync("width", "64px");

        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Inverse" }).CheckAsync();
        await Assertions.Expect(svg.Locator("path")).ToHaveCSSAsync("fill", "rgb(255, 255, 255)");
        await Assertions.Expect(surface).ToHaveCSSAsync("background-color", primary);
        await Page.EmulateMediaAsync(new() { ReducedMotion = ReducedMotion.Reduce });
        await Assertions.Expect(svg).ToHaveCSSAsync("animation-name", "none");
        await Assertions.Expect(svg).ToBeVisibleAsync();
    }

    [TestCase("admiral", "rgb(0, 98, 255)")]
    [TestCase("admiral-dark", "rgb(57, 132, 255)")]
    public async Task DirectRadzenCircleRetainsNativeModesAndKeepsAStaticArcForReducedMotionAsync(string theme, string primary)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/components/spinner");
        await Page.Locator("[data-doc-tab=theme]").ClickAsync();
        var demo = Page.GetByTestId("spinner-radzen-demo");
        var circle = demo.GetByRole(AriaRole.Progressbar, new() { Name = "Radzen loading progress" });
        var arc = circle.Locator(".rz-progressbar-circular-value");
        await Assertions.Expect(circle).ToHaveCSSAsync("width", "32px");
        await Assertions.Expect(arc).ToHaveCSSAsync("stroke", primary);
        await Assertions.Expect(arc).ToHaveCSSAsync("animation-name", new Regex("rz-progressbar-circular-indeterminate-anim-rotate"));
        Assert.That(await circle.GetAttributeAsync("aria-valuenow"), Is.Null);

        await Page.EmulateMediaAsync(new() { ReducedMotion = ReducedMotion.Reduce });
        await Assertions.Expect(arc).ToHaveCSSAsync("animation-name", "none");
        await Assertions.Expect(arc).ToHaveCSSAsync("stroke-dasharray", "28px, 100px");

        await demo.GetByRole(AriaRole.Combobox).SelectOptionAsync("Large");
        await Assertions.Expect(circle).ToHaveCSSAsync("width", "96px");
        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Indeterminate" }).UncheckAsync();
        await Assertions.Expect(circle).ToHaveAttributeAsync("aria-valuenow", "45");
        await Assertions.Expect(circle.Locator(".rz-progressbar-circular-label")).ToHaveTextAsync("45%");
        Assert.That(await arc.EvaluateAsync<double>("el => Number(el.getAttribute('stroke-dashoffset'))"),
            Is.EqualTo(55).Within(0.001));
    }
}
