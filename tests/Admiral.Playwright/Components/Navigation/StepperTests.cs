using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.Navigation;

[Category("Interactions")]
public sealed class StepperTests : GalleryTest
{
    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task MobileNextKeepsTheActiveStepVisibleWithinTheStripAsync(string theme)
    {
        await StartPageAsync(theme, "en", 390, 900);
        await new GalleryPage(Page).NavigateAsync("/components/stepper");
        var demo = Page.Locator(".admiral-component-playground").First;
        await demo.GetByLabel("Mobile", new() { Exact = true }).CheckAsync();
        var steps = demo.Locator(".admiral-stepper--mobile");
        var next = demo.GetByRole(AriaRole.Button, new() { Name = "Next", Exact = true });
        await next.ClickAsync();
        await Assertions.Expect(steps.Locator("[aria-current=step]")).ToContainTextAsync("Confirmation");
        await next.ClickAsync();
        var active = steps.Locator("[aria-current=step]");
        await Assertions.Expect(active).ToContainTextAsync("Complete");
        var bounds = await steps.GetBoundsAsync();
        var preview = await demo.Locator(".admiral-component-playground__preview").GetBoundsAsync();
        Assert.That(bounds.Width, Is.LessThanOrEqualTo(preview.Width));
        await Page.WaitForFunctionAsync("""
            () => {
                const strip = document.querySelector('.admiral-stepper--mobile');
                return strip.querySelector('[aria-current=step]').getBoundingClientRect().right <= strip.getBoundingClientRect().right + 1;
            }
            """, options: new() { Timeout = 3000 });
        Assert.That((await active.GetBoundsAsync()).X, Is.GreaterThanOrEqualTo(bounds.X - 1));
        Assert.That(await steps.EvaluateAsync<double>("e => e.scrollLeft"), Is.GreaterThan(0));
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task ErrorAndWarningMarkersKeepTheirGlyphsReadableAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/components/stepper");
        foreach (var status in new[] { "error", "warning" })
        {
            var icon = Page.Locator($".admiral-step--{status} .admiral-step__icon");
            await Assertions.Expect(icon).ToHaveTextAsync("!");
            var foreground = await icon.GetCssAsync("color");
            var background = await icon.GetCssAsync("background-color");
            Assert.That(ColorContrast.Ratio(foreground, background), Is.GreaterThanOrEqualTo(4.5), $"{status} marker");
        }
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task LocalSelectionSurvivesParentRenderAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/components/stepper");
        var demo = Page.GetByTestId("local-stepper");
        var activeStep = demo.Locator("[aria-current=step]");
        await Assertions.Expect(activeStep).ToContainTextAsync("Document check");
        await demo.Locator(".admiral-step--clickable").ClickAsync();
        await Assertions.Expect(demo.Locator("output")).ToHaveTextAsync("1 / 0");
        await Assertions.Expect(activeStep).ToContainTextAsync("Review details");
        await demo.GetByRole(AriaRole.Button, new() { Name = "Update counter", Exact = true }).ClickAsync();
        await Assertions.Expect(demo.Locator("output")).ToHaveTextAsync("1 / 1");
        await Assertions.Expect(activeStep).ToContainTextAsync("Review details");
    }

    [TestCase("admiral", false)]
    [TestCase("admiral-dark", false)]
    [TestCase("admiral", true)]
    [TestCase("admiral-dark", true)]
    public async Task CompletedStepExposesKeyboardActionAndRetainsFocusOnActivationAsync(string theme, bool mobile)
    {
        await StartPageAsync(theme, "en", mobile ? 390 : 1440, 900);
        var gallery = new GalleryPage(Page);
        await gallery.NavigateAsync("/components/stepper");
        var demo = Page.Locator(".admiral-component-playground").First;
        if (mobile)
        {
            await demo.GetByLabel("Mobile", new() { Exact = true }).CheckAsync();
            await Assertions.Expect(demo.Locator(".admiral-stepper--mobile")).ToHaveCountAsync(1);
        }
        var list = demo.GetByRole(AriaRole.List);
        await Assertions.Expect(list.GetByRole(AriaRole.Listitem)).ToHaveCountAsync(4);
        var action = list.GetByRole(AriaRole.Button, new() { Name = "Details", Exact = true });
        await action.PressAsync("Enter");
        await Assertions.Expect(demo.Locator("output")).ToHaveTextAsync("ActiveStep: 0 · Click: 0");
        var active = list.Locator("[aria-current=step]");
        await Assertions.Expect(active).ToContainTextAsync("Details");
        await Assertions.Expect(active).ToBeFocusedAsync();
        await Assertions.Expect(list.GetByRole(AriaRole.Button)).ToHaveCountAsync(0);
        await Page.ScreenshotAsync(new() { Path = $"{Output}/stepper-{theme}-{mobile}.png", Animations = ScreenshotAnimations.Disabled });
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task PlainRadzenStepsKeepsDisabledPastStepDistinctAndShowsSelectedPanelAsync(string theme)
    {
        await StartPageAsync(theme, "en", 600, 900);
        await new GalleryPage(Page).NavigateAsync("/components/stepper");
        await Page.Locator("[data-doc-tab=theme]").ClickAsync();
        var demo = Page.GetByTestId("native-stepper");
        var details = demo.GetByRole(AriaRole.Tab, new() { NameRegex = new Regex("Details") });
        var disabled = demo.GetByRole(AriaRole.Tab, new() { NameRegex = new Regex("Documents") });
        var confirmation = demo.GetByRole(AriaRole.Tab, new() { NameRegex = new Regex("Confirmation") });
        var marker = disabled.Locator(".rz-steps-number");
        var disabledBackground = await marker.GetCssAsync("background-color");
        var disabledText = await disabled.Locator(".rz-steps-title").GetCssAsync("color");
        var enabledText = await confirmation.Locator(".rz-steps-title").GetCssAsync("color");
        await Assertions.Expect(disabled.Locator("..")).ToHaveClassAsync(new Regex("rz-state-disabled"));
        await details.PressAsync("ArrowRight");
        await Assertions.Expect(disabled).ToBeFocusedAsync();
        await Page.Keyboard.PressAsync("Enter");
        await Assertions.Expect(details).ToHaveAttributeAsync("aria-selected", "true");
        await Page.Keyboard.PressAsync("ArrowRight");
        await Assertions.Expect(confirmation).ToBeFocusedAsync();
        await Page.Keyboard.PressAsync("Enter");
        await Assertions.Expect(confirmation).ToHaveAttributeAsync("aria-selected", "true");
        await Assertions.Expect(demo.GetByRole(AriaRole.Tabpanel)).ToHaveTextAsync("Confirmation panel");
        await Assertions.Expect(demo.Locator("output")).ToHaveTextAsync("SelectedIndex: 2");
        await Assertions.Expect(marker).ToHaveCSSAsync("background-color", disabledBackground);
        Assert.That(disabledText, Is.Not.EqualTo(enabledText));
    }
}
