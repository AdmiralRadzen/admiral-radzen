using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.Skeleton;

[Category("Interactions")]
public sealed class SkeletonTests : GalleryTest
{
    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task AdmiralButtonSkeletonStillAnimatesAndRemainsDisabledAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/components/button");
        var skeleton = Page.Locator("button.admiral-button--skeleton").First;
        await Assertions.Expect(skeleton).ToBeDisabledAsync();
        await Assertions.Expect(skeleton).ToHaveCSSAsync("animation-name", "rz-admiral-skeleton-pulse");

        await Page.EmulateMediaAsync(new() { ReducedMotion = ReducedMotion.Reduce });
        await Assertions.Expect(skeleton).ToBeVisibleAsync();
        await Assertions.Expect(skeleton).ToHaveCSSAsync("animation-name", "none");
    }

    [TestCase("admiral", "rgb(245, 245, 246)", "rgb(234, 235, 236)", "rgb(116, 118, 123)")]
    [TestCase("admiral-dark", "rgb(19, 19, 20)", "rgb(37, 38, 39)", "rgb(130, 134, 139)")]
    public async Task PseudoTextAndIconMatchTheirDimensionAndPaletteAsync(string theme, string neutral05, string neutral10, string neutral50)
    {
        await StartPageAsync(theme, "en", width: 390, height: 800);
        await new GalleryPage(Page).NavigateAsync("/components/skeleton");
        var demo = Page.GetByTestId("skeleton-admiral-demo");
        var text = demo.Locator(".admiral-pseudo-text");
        var icon = demo.Locator(".admiral-pseudo-icon");
        var dimension = demo.GetByRole(AriaRole.Combobox, new() { Name = "Dimension" });
        var appearance = demo.GetByRole(AriaRole.Combobox, new() { Name = "Appearance" });

        await Assertions.Expect(text).ToHaveAttributeAsync("aria-hidden", "true");
        await Assertions.Expect(icon).ToHaveAttributeAsync("aria-hidden", "true");
        await Assertions.Expect(text).ToHaveCSSAsync("animation-name", "none");
        await Assertions.Expect(icon).ToHaveCSSAsync("animation-name", "none");

        foreach (var (size, width, height, diameter) in new[] { ("S", 65, 8, 20), ("M", 74, 12, 24), ("L", 74, 12, 24), ("Xl", 74, 12, 24) })
        {
            await dimension.SelectOptionAsync(size);
            await Assertions.Expect(text).ToHaveCSSAsync("width", $"{width}px");
            await Assertions.Expect(text).ToHaveCSSAsync("height", $"{height}px");
            await Assertions.Expect(icon).ToHaveCSSAsync("width", $"{diameter}px");
            await Assertions.Expect(icon).ToHaveCSSAsync("height", $"{diameter}px");
        }

        foreach (var (name, color) in new[]
        {
            ("Primary", neutral05), ("Secondary", neutral10), ("Tertiary", neutral05),
            ("Ghost", neutral10), ("White", neutral50), ("Danger", neutral05), ("Success", neutral05)
        })
        {
            await appearance.SelectOptionAsync(name);
            await Assertions.Expect(text).ToHaveCSSAsync("background-color", color);
            await Assertions.Expect(icon).ToHaveCSSAsync("background-color", color);
        }
    }

    [TestCase("admiral", "rgb(234, 235, 236)")]
    [TestCase("admiral-dark", "rgb(59, 60, 62)")]
    public async Task NativeRadzenSkeletonHonorsAllModesAndReducedMotionAsync(string theme, string background)
    {
        await StartPageAsync(theme, "en", width: 390, height: 800);
        await new GalleryPage(Page).NavigateAsync("/components/skeleton");
        await Page.Locator("[data-doc-tab=theme]").ClickAsync();
        var demo = Page.GetByTestId("skeleton-radzen-demo");
        var skeleton = demo.Locator(".rz-skeleton");
        var shape = demo.GetByRole(AriaRole.Combobox, new() { Name = "Shape" });
        var animation = demo.GetByRole(AriaRole.Combobox, new() { Name = "Animation" });

        await Assertions.Expect(skeleton).ToHaveCSSAsync("width", "192px");
        await Assertions.Expect(skeleton).ToHaveCSSAsync("height", "24px");
        await Assertions.Expect(skeleton).ToHaveCSSAsync("animation-name", "none");
        await Assertions.Expect(skeleton).ToHaveCSSAsync("background-color", background);

        await shape.SelectOptionAsync("Circular");
        await Assertions.Expect(skeleton).ToHaveCSSAsync("width", "40px");
        await Assertions.Expect(skeleton).ToHaveCSSAsync("height", "40px");
        await Assertions.Expect(skeleton).ToHaveCSSAsync("border-radius", "50%");
        await animation.SelectOptionAsync("Pulse");
        await Assertions.Expect(skeleton).ToHaveCSSAsync("animation-name", "rz-admiral-skeleton-pulse");
        await Assertions.Expect(skeleton).ToHaveCSSAsync("animation-duration", "2s");

        await shape.SelectOptionAsync("Rectangular");
        await Assertions.Expect(skeleton).ToHaveCSSAsync("height", "64px");
        await Assertions.Expect(skeleton).ToHaveCSSAsync("border-radius", "0px");
        await animation.SelectOptionAsync("Wave");
        await Assertions.Expect(skeleton).ToHaveCSSAsync("animation-name", "rz-wave");

        await Page.EmulateMediaAsync(new() { ReducedMotion = ReducedMotion.Reduce });
        await Assertions.Expect(skeleton).ToHaveCSSAsync("animation-name", "none");
        await Assertions.Expect(skeleton).ToHaveCSSAsync("background-image", "none");
        await Assertions.Expect(skeleton).ToHaveCSSAsync("background-color", background);
        await animation.SelectOptionAsync("Pulse");
        await Assertions.Expect(skeleton).ToHaveClassAsync(new Regex("rz-skeleton-pulse"));
        await Assertions.Expect(skeleton).ToHaveCSSAsync("animation-name", "none");
        await Assertions.Expect(skeleton).ToHaveCSSAsync("background-color", background);

        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Show placeholder" }).UncheckAsync();
        await Assertions.Expect(skeleton).ToHaveCountAsync(0);
    }

    [TestCase("admiral", "rgb(0, 98, 255)", "rgb(27, 160, 73)", "rgb(255, 92, 34)", "rgb(217, 32, 32)")]
    [TestCase("admiral-dark", "rgb(57, 132, 255)", "rgb(22, 145, 63)", "rgb(239, 80, 24)", "rgb(234, 60, 60)")]
    public async Task PulseKeepsTheDotWhenItsRingIsDisabledAsync(string theme, string info, string success, string warning, string danger)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/components/skeleton");
        var demo = Page.GetByTestId("pulse-admiral-demo");
        var pulse = demo.Locator(".admiral-pulse");
        await Assertions.Expect(pulse).ToHaveAttributeAsync("aria-hidden", "true");
        var size = demo.GetByRole(AriaRole.Combobox, new() { Name = "Size" });
        foreach (var (name, diameter, ring) in new[] { ("Small", 8, 6), ("Medium", 12, 10), ("Large", 16, 14) })
        {
            await size.SelectOptionAsync(name);
            await Assertions.Expect(pulse).ToHaveCSSAsync("width", $"{diameter}px");
            await Assertions.Expect(pulse).ToHaveCSSAsync("height", $"{diameter}px");
            Assert.That(await pulse.EvaluateAsync<string>("el => getComputedStyle(el, '::before').width"), Is.EqualTo($"{ring}px"));
        }

        var status = demo.GetByRole(AriaRole.Combobox, new() { Name = "Status" });
        foreach (var (name, color) in new[] { ("Info", info), ("Success", success), ("Warning", warning), ("Danger", danger) })
        {
            await status.SelectOptionAsync(name);
            await Assertions.Expect(pulse).ToHaveCSSAsync("background-color", color);
        }

        var normalMotion = await pulse.EvaluateAsync<string[]>("""
            el => { const ring = getComputedStyle(el, '::before'); return [ring.animationName, ring.animationDuration]; }
            """);
        Assert.That(normalMotion, Is.EqualTo(new[] { "admiral-pulse-ring", "2.5s" }));
        await pulse.EvaluateAsync("el => el.style.setProperty('--admiral-pulse-color', '#8A3FFC')");
        await Assertions.Expect(pulse).ToHaveCSSAsync("background-color", "rgb(138, 63, 252)");
        await pulse.EvaluateAsync("el => el.style.removeProperty('--admiral-pulse-color')");
        await Page.EmulateMediaAsync(new() { ReducedMotion = ReducedMotion.Reduce });
        Assert.That(await pulse.EvaluateAsync<string>("el => getComputedStyle(el, '::before').content"), Is.EqualTo("none"));
        await Assertions.Expect(pulse).ToHaveCSSAsync("background-color", danger);
        await Assertions.Expect(demo.GetByText("Rejected", new() { Exact = true })).ToBeVisibleAsync();

        await Page.Locator("[data-doc-tab=theme]").ClickAsync();
        var themePulse = Page.GetByTestId("pulse-theme-demo").Locator(".admiral-pulse");
        await Assertions.Expect(themePulse).ToHaveCSSAsync("background-color", warning);
        await Assertions.Expect(themePulse).ToHaveCSSAsync("width", "12px");
        Assert.That(await themePulse.EvaluateAsync<string>("el => getComputedStyle(el, '::before').content"), Is.EqualTo("none"));
    }
}
