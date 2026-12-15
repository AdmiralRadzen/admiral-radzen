using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.Progress;

[Category("Interactions")]
public sealed class ProgressTests : GalleryTest
{
    [TestCase("admiral", "rgb(215, 216, 218)", "rgb(217, 32, 32)")]
    [TestCase("admiral-dark", "rgb(59, 60, 62)", "rgb(234, 60, 60)")]
    public async Task ProgressUsesInvariantAriaAndKeepsHeaderPlacementAsync(string theme, string trackColor, string errorFill)
    {
        await StartPageAsync(theme, "ru", width: 390, height: 800);
        await Page.EmulateMediaAsync(new() { ReducedMotion = ReducedMotion.Reduce });
        await new GalleryPage(Page).NavigateAsync("/components/progress");
        var demo = Page.GetByTestId("progress-admiral-demo");
        var header = demo.Locator(".admiral-progress-header");
        var pageBar = demo.GetByRole(AriaRole.Progressbar, new() { Name = "Загрузка документов" });
        var input = demo.GetByRole(AriaRole.Spinbutton);
        await Assertions.Expect(header).ToHaveCSSAsync("position", "relative");
        await Assertions.Expect(header).ToHaveCSSAsync("height", "4px");
        await Assertions.Expect(header).ToHaveCSSAsync("background-color", trackColor);
        await Assertions.Expect(pageBar).ToHaveCSSAsync("background-color", trackColor);

        await input.FillAsync("12.5");
        await input.PressAsync("Tab");
        await Assertions.Expect(header).ToHaveAttributeAsync("aria-valuenow", "12.5");
        await Assertions.Expect(pageBar).ToHaveAttributeAsync("aria-valuenow", "12.5");
        await Assertions.Expect(demo.GetByText("12,5%", new() { Exact = true })).ToBeVisibleAsync();
        Assert.That(await pageBar.EvaluateAsync<double>("el => el.firstElementChild.getBoundingClientRect().width / el.clientWidth"),
            Is.EqualTo(0.125).Within(0.005));

        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Показывать значение" }).UncheckAsync();
        await Assertions.Expect(pageBar).ToHaveAttributeAsync("aria-valuenow", "12.5");
        await Assertions.Expect(demo.GetByText("12,5%", new() { Exact = true })).ToHaveCountAsync(0);
        await input.FillAsync("150");
        await input.PressAsync("Tab");
        await Assertions.Expect(header).ToHaveAttributeAsync("aria-valuenow", "100");
        await Assertions.Expect(pageBar).ToHaveAttributeAsync("aria-valuenow", "100");
        await input.FillAsync("-1");
        await input.PressAsync("Tab");
        await Assertions.Expect(pageBar).ToHaveAttributeAsync("aria-valuenow", "0");

        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Внутри страницы" }).UncheckAsync();
        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Ошибка" }).CheckAsync();
        await Assertions.Expect(header).ToHaveCSSAsync("position", "fixed");
        await Assertions.Expect(header).ToHaveCSSAsync("pointer-events", "none");
        var viewportWidth = await Page.EvaluateAsync<int>("() => document.documentElement.clientWidth");
        Assert.That((await header.GetBoundsAsync()).Width, Is.EqualTo(viewportWidth).Within(1));
        await Assertions.Expect(header.Locator("span")).ToHaveCSSAsync("background-color", errorFill);
        await Assertions.Expect(pageBar.Locator("span")).ToHaveCSSAsync("background-color", errorFill);
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task RadzenBufferSharesTheTrackAndCustomLabelsWrapAsync(string theme)
    {
        await StartPageAsync(theme, "en", width: 320, height: 740);
        await new GalleryPage(Page).NavigateAsync("/components/progress");
        await Page.Locator("[data-doc-tab=theme]").ClickAsync();
        var demo = Page.GetByTestId("progress-radzen-demo");
        var backup = demo.GetByRole(AriaRole.Progressbar, new() { Name = "Radzen backup" });
        await Assertions.Expect(backup).ToHaveAttributeAsync("aria-valuemin", "10");
        await Assertions.Expect(backup).ToHaveAttributeAsync("aria-valuemax", "110");
        await Assertions.Expect(backup).ToHaveAttributeAsync("aria-valuenow", "46");

        var label = backup.Locator(".rz-progressbar-label");
        var fill = backup.Locator(".rz-progressbar-value");
        var buffer = backup.Locator(".rz-progressbar-buffer-value");
        await Assertions.Expect(fill).ToHaveCSSAsync("height", "4px");
        await Assertions.Expect(buffer).ToHaveCSSAsync("height", "4px");
        var labelBounds = await label.GetBoundsAsync();
        var fillBounds = await fill.GetBoundsAsync();
        var bufferBounds = await buffer.GetBoundsAsync();
        Assert.That(labelBounds.Height, Is.GreaterThan(16));
        Assert.That(labelBounds.Y + labelBounds.Height, Is.LessThan(fillBounds.Y));
        Assert.That(bufferBounds.Y, Is.EqualTo(fillBounds.Y).Within(0.5));
        Assert.That(bufferBounds.Width / (await backup.GetBoundsAsync()).Width, Is.EqualTo(0.75).Within(0.01));

        var download = demo.GetByRole(AriaRole.Progressbar, new() { Name = "Radzen download" });
        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Show value" }).UncheckAsync();
        await Assertions.Expect(download).ToHaveCSSAsync("height", "4px");
        await Assertions.Expect(download.Locator(".rz-progressbar-label")).ToHaveCountAsync(0);
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task RadzenIndeterminateRendersAtZeroAndRespectsReducedMotionAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/components/progress");
        await Page.Locator("[data-doc-tab=theme]").ClickAsync();
        var demo = Page.GetByTestId("progress-radzen-demo");
        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Indeterminate" }).CheckAsync();
        var loading = demo.GetByRole(AriaRole.Progressbar, new() { Name = "Radzen download" });
        await Assertions.Expect(loading).ToHaveClassAsync(new Regex(@"\brz-progressbar-indeterminate\b"));
        var fill = loading.Locator(".rz-progressbar-value");
        Assert.That(await loading.GetAttributeAsync("aria-valuenow"), Is.Null);
        Assert.That((await fill.GetBoundsAsync()).Width, Is.EqualTo((await loading.GetBoundsAsync()).Width).Within(0.5));
        Assert.That(await fill.EvaluateAsync<string>("el => getComputedStyle(el, '::before').animationName"),
            Does.StartWith("rz-progressbar-indeterminate-anim"));

        await Page.EmulateMediaAsync(new() { ReducedMotion = ReducedMotion.Reduce });
        Assert.That(await fill.EvaluateAsync<string>("el => getComputedStyle(el, '::before').animationName"), Is.EqualTo("none"));
        var segmentWidth = await fill.EvaluateAsync<double>("el => parseFloat(getComputedStyle(el, '::before').width)");
        Assert.That(segmentWidth / (await loading.GetBoundsAsync()).Width, Is.EqualTo(0.25).Within(0.01));
    }
}
