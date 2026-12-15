using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.Modal;

[Category("Interactions")]
public sealed class ModalTests : GalleryTest
{
    [TestCase("admiral", false)]
    [TestCase("admiral-dark", false)]
    [TestCase("admiral", true)]
    [TestCase("admiral-dark", true)]
    public async Task LongTitleKeepsCloseButtonInsideTheDialogAsync(string theme, bool native)
    {
        await StartPageAsync(theme, "en", width: 320, height: 560);
        var opener = await OpenPageAsync(native);
        await Page.GetByRole(AriaRole.Checkbox, new() { Name = "Long title" }).CheckAsync();
        await opener.ClickAsync();
        var dialog = await WaitForDialogAsync();
        var close = dialog.GetByRole(AriaRole.Button, new() { Name = "Close dialog" });
        var bounds = await dialog.GetBoundsAsync();
        var closeBounds = await close.GetBoundsAsync();
        Assert.That(closeBounds.X + closeBounds.Width, Is.LessThanOrEqualTo(bounds.X + bounds.Width));
        Assert.That(closeBounds.Width, Is.EqualTo(32).Within(1));
        var iconColor = await close.Locator(".rzi-times").GetCssAsync("color");
        var titleBackground = await dialog.Locator(".rz-dialog-titlebar").GetCssAsync("background-color");
        Assert.That(ColorContrast.Ratio(iconColor, titleBackground), Is.GreaterThanOrEqualTo(3));

        await close.ClickAsync();
        await Assertions.Expect(dialog).ToBeHiddenAsync();
        await Assertions.Expect(opener).ToBeFocusedAsync();
    }

    [TestCase("admiral", 1024, 480, 0.90)]
    [TestCase("admiral-dark", 1024, 480, 0.90)]
    [TestCase("admiral", 320, 420, 0.84)]
    [TestCase("admiral-dark", 320, 420, 0.84)]
    public async Task AdmiralScrollContentKeepsViewportMarginsAndActionsVisibleAsync(string theme, int width, int height, double limit)
    {
        await StartPageAsync(theme, "en", width, height);
        var opener = await OpenPageAsync(native: false);
        await Page.GetByRole(AriaRole.Checkbox, new() { Name = "Long content" }).CheckAsync();
        await opener.ClickAsync();
        var dialog = await WaitForDialogAsync();
        var bounds = await dialog.GetBoundsAsync();
        Assert.That(bounds.Height, Is.EqualTo(height * limit).Within(1));
        Assert.That(bounds.Y, Is.EqualTo((height - bounds.Height) / 2).Within(1));
        var viewportWidth = await Page.EvaluateAsync<int>("() => document.documentElement.clientWidth");
        Assert.That(bounds.Width, Is.EqualTo(Math.Min(488, viewportWidth - 32)).Within(1));

        var confirm = dialog.GetByRole(AriaRole.Button, new() { Name = "Confirm" });
        var cancel = dialog.GetByRole(AriaRole.Button, new() { Name = "Cancel" });
        var confirmBounds = await confirm.GetBoundsAsync();
        if (width < 576)
        {
            Assert.That(confirmBounds.Y, Is.LessThan((await cancel.GetBoundsAsync()).Y));
        }

        var content = dialog.Locator(".admiral-dialog__scroll-content");
        await content.HoverAsync();
        await Page.Mouse.WheelAsync(0, 180);
        await Page.WaitForFunctionAsync("() => document.querySelector('.admiral-dialog__scroll-content').scrollTop > 0");
        Assert.That((await confirm.GetBoundsAsync()).Y, Is.EqualTo(confirmBounds.Y).Within(1));
        await confirm.ClickAsync();
        await Assertions.Expect(Page.GetByTestId("modal-demo").GetByRole(AriaRole.Status)).ToHaveTextAsync("Confirmed");
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task NativeDialogKeepsNestedLayoutScrollableAndWithinItsContentAsync(string theme)
    {
        await StartPageAsync(theme, "en", width: 390, height: 620);
        var opener = await OpenPageAsync(native: true);
        await Page.GetByRole(AriaRole.Checkbox, new() { Name = "Long content" }).CheckAsync();
        await opener.ClickAsync();
        var dialog = await WaitForDialogAsync();
        var content = dialog.Locator(".rz-dialog-content");
        var nested = content.Locator(".rz-body");
        var shellBody = Page.Locator(".admiral-layout__body.rz-body").First;
        await Assertions.Expect(shellBody).ToHaveCSSAsync("overflow-y", "hidden");

        var contentBounds = await content.GetBoundsAsync();
        var nestedBounds = await nested.GetBoundsAsync();
        Assert.That(nestedBounds.X + nestedBounds.Width, Is.LessThanOrEqualTo(contentBounds.X + contentBounds.Width));
        await nested.HoverAsync();
        await Page.Mouse.WheelAsync(0, 200);
        await Page.WaitForFunctionAsync("() => document.querySelector('.rz-dialog .rz-body').scrollTop > 0");

        await Page.Keyboard.PressAsync("Escape");
        await Assertions.Expect(dialog).ToBeHiddenAsync();
        await Assertions.Expect(opener).ToBeFocusedAsync();
    }

    [TestCase("admiral", false)]
    [TestCase("admiral-dark", true)]
    public async Task NativeDismissOptionsAndFocusTrapStayAvailableAsync(string theme, bool native)
    {
        await StartPageAsync(theme, "en");
        var opener = await OpenPageAsync(native);
        await opener.ClickAsync();
        var dialog = await WaitForDialogAsync();
        var close = dialog.GetByRole(AriaRole.Button, new() { Name = "Close dialog" });
        var confirm = dialog.GetByRole(AriaRole.Button, new() { Name = "Confirm" });
        var cancel = dialog.GetByRole(AriaRole.Button, new() { Name = "Cancel" });
        await Assertions.Expect(cancel).ToBeFocusedAsync();
        await Page.Keyboard.PressAsync("Shift+Tab");
        await Assertions.Expect(close).ToBeFocusedAsync();
        await Page.Keyboard.PressAsync("Shift+Tab");
        await Assertions.Expect(confirm).ToBeFocusedAsync();
        await Page.Mouse.ClickAsync(10, 10);
        await Assertions.Expect(dialog).ToBeHiddenAsync();
        await Assertions.Expect(opener).ToBeFocusedAsync();

        await Page.GetByRole(AriaRole.Checkbox, new() { Name = "Close on Escape" }).UncheckAsync();
        await Page.GetByRole(AriaRole.Checkbox, new() { Name = "Close on overlay click" }).UncheckAsync();
        await Page.GetByRole(AriaRole.Checkbox, new() { Name = "Close button" }).UncheckAsync();
        await opener.ClickAsync();
        dialog = await WaitForDialogAsync();
        await Page.Keyboard.PressAsync("Escape");
        await Page.Mouse.ClickAsync(10, 10);
        await Assertions.Expect(dialog).ToBeVisibleAsync();
        await Assertions.Expect(close).ToHaveCountAsync(0);
        await cancel.ClickAsync();
        await Assertions.Expect(Page.GetByTestId("modal-demo").GetByRole(AriaRole.Status)).ToHaveTextAsync("Cancelled");
    }

    private async Task<ILocator> OpenPageAsync(bool native)
    {
        await new GalleryPage(Page).NavigateAsync("/components/modal");
        if (native)
        {
            await Page.Locator("[data-doc-tab=theme]").ClickAsync();
        }

        return Page.GetByRole(AriaRole.Button, new() { Name = "Open dialog" });
    }

    private async Task<ILocator> WaitForDialogAsync()
    {
        var dialog = Page.Locator(".rz-dialog[role=dialog]");
        await dialog.WaitForAsync();
        await Page.WaitForFunctionAsync("() => document.querySelector('.rz-dialog').getAnimations().every(a => a.playState === 'finished')");
        return dialog;
    }
}
