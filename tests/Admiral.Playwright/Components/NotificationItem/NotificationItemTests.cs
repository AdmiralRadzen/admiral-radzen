using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.NotificationItem;

[Category("Interactions")]
public sealed class NotificationItemTests : GalleryTest
{
    [TestCase("admiral", "rgb(116, 118, 123)")]
    [TestCase("admiral-dark", "rgb(130, 134, 139)")]
    public async Task InlineNoticeWrapsLongContentAndSupportsKeyboardActionsAsync(string theme, string closeColor)
    {
        await StartPageAsync(theme, "en", width: 320, height: 800);
        await new GalleryPage(Page).NavigateAsync("/components/notification-item");
        var demo = Page.GetByTestId("notification-item-demo");
        var info = demo.Locator(".admiral-notification-item--info");
        await Assertions.Expect(info).ToHaveAttributeAsync("role", "status");
        await Assertions.Expect(info).ToHaveAttributeAsync("aria-live", "polite");
        await Assertions.Expect(demo.GetByRole(AriaRole.Alert)).ToHaveCountAsync(3);
        await Assertions.Expect(demo.Locator(".admiral-notification-item--success"))
            .ToHaveCSSAsync("border-top-color", "rgba(0, 0, 0, 0)");
        await Assertions.Expect(info.Locator(".admiral-notification-item__status-icon")).ToHaveAttributeAsync("aria-hidden", "true");

        var content = info.Locator(".admiral-notification-item__content");
        Assert.That(await content.EvaluateAsync<bool>("el => el.scrollWidth <= el.clientWidth && el.clientHeight > 20"), Is.True);

        await info.GetByRole(AriaRole.Button, new() { Name = "Review" }).PressAsync("Enter");
        await Assertions.Expect(demo.Locator("output")).ToHaveTextAsync("Reviewed");
        await Page.Keyboard.PressAsync("Tab");
        var close = info.GetByRole(AriaRole.Button, new() { Name = "Close notification" });
        await Assertions.Expect(close).ToBeFocusedAsync();
        await Assertions.Expect(close).ToHaveCSSAsync("outline-style", "solid");
        await Assertions.Expect(close).ToHaveCSSAsync("color", closeColor);
        await close.PressAsync("Space");
        await Assertions.Expect(info).ToHaveCountAsync(0);
        await demo.GetByRole(AriaRole.Button, new() { Name = "Show again" }).ClickAsync();
        await Assertions.Expect(info).ToBeVisibleAsync();
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task DirectRadzenAlertKeepsItsIconAndKeyboardDismissalAsync(string theme)
    {
        await StartPageAsync(theme, "en", width: 320, height: 660);
        await new GalleryPage(Page).NavigateAsync("/components/notification-item");
        await Page.Locator("[data-doc-tab=theme]").ClickAsync();

        var alert = Page.GetByTestId("notification-alert-demo").GetByRole(AriaRole.Alert);
        await Assertions.Expect(alert).ToContainTextAsync("The recipient details have changed.");
        await Assertions.Expect(alert.Locator(".rz-alert-icon")).ToBeVisibleAsync();
        var close = alert.GetByRole(AriaRole.Button, new() { Name = "Close alert" });
        await close.PressAsync("Enter");
        await Assertions.Expect(alert).ToHaveCountAsync(0);
    }
}
