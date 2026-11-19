using Admiral.Playwright.Pages.Components.ActionBar;

namespace Admiral.Playwright.Components.ActionBar;

[Category("ActionBar")]
public sealed class DirectActionBarTests : GalleryTest
{
    [TestCase("admiral", "ru")]
    [TestCase("admiral-dark", "ru")]
    [TestCase("admiral", "en")]
    [TestCase("admiral-dark", "en")]
    public async Task NativeActionsRetainSizesFocusDisabledAndBusyAsync(string theme, string culture)
    {
        await StartPageAsync(theme, culture);
        var gallery = new ActionBarPage(Page);
        await gallery.InitializeDirectAsync();
        foreach (var (size, height) in new[] { ("Small", 32), ("Medium", 40), ("Large", 48), ("ExtraLarge", 56) })
        {
            await Page.GetByTestId("native-action-size").SelectOptionAsync(size);
            await Assertions.Expect(gallery.NativeAction).ToHaveCSSAsync("height", $"{height}px");
        }
        await Page.Mouse.MoveAsync(0, 0);
        var normal = await gallery.NativeAction.GetCssAsync("background-color");
        await gallery.NativeAction.HoverAsync();
        var hover = await gallery.NativeAction.GetCssAsync("background-color");
        Assert.That(hover, Is.Not.EqualTo(normal));
        await Page.Mouse.DownAsync();
        Assert.That(await gallery.NativeAction.GetCssAsync("background-color"), Is.Not.EqualTo(hover));
        await Page.Mouse.MoveAsync(0, 0);
        await Page.Mouse.UpAsync();
        await Page.Keyboard.PressAsync("Tab");
        await gallery.NativeAction.FocusAsync();
        await Assertions.Expect(gallery.NativeAction).ToHaveCSSAsync("outline-width", "2px");
        await Page.Keyboard.PressAsync("Space");
        await Assertions.Expect(gallery.NativeResult).ToContainTextAsync(culture == "ru" ? "найти" : "search");
        var previous = await gallery.NativeResult.InnerTextAsync();
        foreach (var state in new[] { "Disabled", "IsBusy" })
        {
            await gallery.NativeControls.GetByLabel(state, new() { Exact = true }).CheckAsync();
            await Assertions.Expect(gallery.NativeAction).ToBeDisabledAsync();
            await Assertions.Expect(gallery.NativeToggle).ToBeDisabledAsync();
            await gallery.NativeAction.EvaluateAsync("e => e.click()");
            await gallery.NativeToggle.EvaluateAsync("e => e.click()");
            await Assertions.Expect(gallery.NativePopup).ToHaveCountAsync(0);
            await Assertions.Expect(gallery.NativeResult).ToHaveTextAsync(previous);
            await Assertions.Expect(gallery.NativeAction).ToHaveCSSAsync("color", theme == "admiral" ? "rgb(178, 181, 184)" : "rgb(81, 83, 87)");
            await gallery.NativeControls.GetByLabel(state, new() { Exact = true }).UncheckAsync();
            await Assertions.Expect(gallery.NativeAction).ToBeEnabledAsync();
            await Assertions.Expect(gallery.NativeToggle).ToBeEnabledAsync();
        }
        await gallery.NativeToggle.PressAsync("ArrowDown");
        await Assertions.Expect(gallery.NativePopup).ToBeVisibleAsync();
        var blocked = gallery.NativePopup.GetByRole(AriaRole.Menuitem).Last;
        await blocked.EvaluateAsync("e => e.click()");
        await Assertions.Expect(gallery.NativeResult).ToHaveTextAsync(previous);
        await Page.Keyboard.PressAsync("Escape");
        await Assertions.Expect(gallery.NativeToggle).ToBeFocusedAsync();
    }
}
