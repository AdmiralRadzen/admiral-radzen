using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.Toast;

[Category("Interactions")]
public sealed class ToastTests : GalleryTest
{
    [TestCase("admiral", "TopRight")]
    [TestCase("admiral-dark", "BottomLeft")]
    [TestCase("admiral-dark", "BottomRight")]
    public async Task PersistentStackScrollsToItsOldestEntryAsync(string theme, string position)
    {
        const int count = 9;
        await StartPageAsync(theme, "en", width: 320, height: 550);
        await Page.EmulateMediaAsync(new() { ReducedMotion = ReducedMotion.Reduce });
        await new GalleryPage(Page).NavigateAsync("/components/toast");
        await Page.GetByRole(AriaRole.Checkbox, new() { Name = "AutoDeleteTime: 5 s" }).UncheckAsync();
        await Page.GetByRole(AriaRole.Checkbox, new() { Name = "Status icon" }).UncheckAsync();
        await Page.GetByRole(AriaRole.Combobox, new() { Name = "Position" }).SelectOptionAsync(position);
        await Page.GetByRole(AriaRole.Combobox, new() { Name = "Width" }).SelectOptionAsync("480px");

        var host = Page.GetByRole(AriaRole.Region, new() { Name = "Notifications" });
        var add = Page.GetByRole(AriaRole.Button, new() { Name = "Info", Exact = true });
        var titles = host.Locator(".admiral-notification-item__title");
        for (var i = 1; i <= count; i++)
        {
            await add.EvaluateAsync("el => el.click()");
            await Assertions.Expect(titles).ToHaveCountAsync(i);
        }

        await Assertions.Expect(titles.First).ToHaveTextAsync($"Info · message {count}");
        await Assertions.Expect(host.Locator(".admiral-toast-host__progress")).ToHaveCountAsync(0);
        await Assertions.Expect(host.Locator(".admiral-notification-item__status-icon")).ToHaveCountAsync(0);
        var bounds = await host.GetBoundsAsync();
        Assert.That(bounds.X, Is.EqualTo(8).Within(1));
        var viewportWidth = await Page.EvaluateAsync<int>("() => document.documentElement.clientWidth");
        Assert.That(bounds.X + bounds.Width, Is.EqualTo(viewportWidth - 8).Within(1));
        Assert.That(bounds.Y, Is.GreaterThanOrEqualTo(0));
        Assert.That(bounds.Y + bounds.Height, Is.LessThanOrEqualTo(550));

        // Wheel events over a card must reach the stack.
        await titles.First.HoverAsync();
        await Page.Mouse.WheelAsync(0, 2300);
        await Page.WaitForFunctionAsync("() => document.querySelector('.admiral-toast-host').scrollTop > 0");
        var oldest = host.Locator(".admiral-toast-host__entry").Last;
        await Assertions.Expect(oldest.GetByText("Info · message 1")).ToBeInViewportAsync(new() { Ratio = 1 });
        var close = oldest.GetByRole(AriaRole.Button, new() { Name = "Close notification" });
        await close.PressAsync("Enter");
        await Assertions.Expect(titles).ToHaveCountAsync(count - 1);
        await Assertions.Expect(titles.Last).ToHaveTextAsync("Info · message 2");

        await Page.GetByRole(AriaRole.Button, new() { Name = "Close all", Exact = true }).PressAsync("Enter");
        await Assertions.Expect(titles).ToHaveCountAsync(0);
    }

    [TestCase("admiral", "rgb(255, 92, 34)")]
    [TestCase("admiral-dark", "rgb(239, 80, 24)")]
    public async Task TimedToastProgressFollowsItsStatusColorAndIsRemovedWithItsEntryAsync(string theme, string warningColor)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/components/toast");
        var host = Page.GetByRole(AriaRole.Region, new() { Name = "Notifications" });

        await Page.GetByRole(AriaRole.Button, new() { Name = "Warning", Exact = true }).ClickAsync();
        var warning = host.GetByRole(AriaRole.Alert);
        var progress = warning.Locator(".admiral-toast-host__progress");
        await Assertions.Expect(progress).ToHaveCSSAsync("background-color", warningColor);
        await Assertions.Expect(progress).ToHaveCSSAsync("height", "4px");
        await Assertions.Expect(progress).ToHaveCSSAsync("animation-duration", "5s");
        await Assertions.Expect(progress).ToHaveAttributeAsync("aria-hidden", "true");
        await Assertions.Expect(warning).ToHaveCountAsync(0, new() { Timeout = 7000 });
    }

    [TestCase("admiral", "rgb(255, 92, 34)")]
    [TestCase("admiral-dark", "rgb(255, 102, 47)")]
    public async Task DirectRadzenNotificationFitsTheViewportAndKeepsNativeProgressAndCloseAsync(string theme, string warningColor)
    {
        await StartPageAsync(theme, "en", width: 320, height: 660);
        await new GalleryPage(Page).NavigateAsync("/components/toast");
        await Page.Locator("[data-doc-tab=theme]").ClickAsync();
        await Page.GetByRole(AriaRole.Checkbox, new() { Name = "Long reference" }).CheckAsync();
        await Page.GetByRole(AriaRole.Checkbox, new() { Name = "Radzen progress" }).CheckAsync();

        await Page.GetByRole(AriaRole.Button, new() { Name = "Radzen Warning" }).ClickAsync();
        var notification = Page.Locator(".rz-notification-warn");
        var item = notification.Locator(".rz-notification-item");
        var content = item.Locator(".rz-notification-content");
        var close = item.GetByRole(AriaRole.Button, new() { Name = "Close Radzen notification" });
        await Assertions.Expect(item).ToHaveCSSAsync("border-top-color", warningColor);
        await Assertions.Expect(notification).ToHaveCSSAsync("background-color",
            theme == "admiral-dark" ? "rgb(37, 38, 39)" : "rgba(0, 0, 0, 0)");
        await Assertions.Expect(item.Locator(".rz-notification-icon")).ToBeVisibleAsync();
        await Assertions.Expect(notification.GetByRole(AriaRole.Progressbar)).ToBeVisibleAsync();

        var bounds = await item.GetBoundsAsync();
        var textBounds = await content.GetBoundsAsync();
        var closeBounds = await close.GetBoundsAsync();
        Assert.That(bounds.X, Is.GreaterThanOrEqualTo(0));
        Assert.That(closeBounds.X, Is.GreaterThan(textBounds.X + textBounds.Width));
        Assert.That(closeBounds.X + closeBounds.Width, Is.LessThan(bounds.X + bounds.Width));
        Assert.That(bounds.X + bounds.Width, Is.LessThanOrEqualTo(320));
        Assert.That(textBounds.Height, Is.GreaterThan(20));

        await close.PressAsync("Space");
        await Assertions.Expect(notification).ToHaveCountAsync(0);
    }
}
