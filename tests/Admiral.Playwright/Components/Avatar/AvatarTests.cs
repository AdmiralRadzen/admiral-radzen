using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.Avatar;

[Category("Interactions")]
public sealed class AvatarTests : GalleryTest
{
    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task InitialsKeepGraphemesAndGroupReservesAnOverflowSlotAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/components/avatar");
        var demo = Page.GetByTestId("avatar-admiral-demo");
        var avatar = demo.Locator(".admiral-component-playground__preview > .admiral-avatar");
        var name = demo.GetByRole(AriaRole.Textbox, new() { Name = "Name" });
        await name.FillAsync("👩‍💻 Анна");
        await name.PressAsync("Tab");
        await Assertions.Expect(avatar.Locator(".admiral-avatar__initials")).ToHaveTextAsync("👩‍💻А");
        await demo.GetByRole(AriaRole.Combobox, new() { Name = "Size" }).SelectOptionAsync("Xxs");
        await Assertions.Expect(avatar).ToHaveCSSAsync("width", "20px");
        await Assertions.Expect(avatar.Locator(".admiral-avatar__initials")).ToHaveTextAsync("👩‍💻");
        await demo.GetByRole(AriaRole.Combobox, new() { Name = "Status" }).SelectOptionAsync("Success");
        await Assertions.Expect(avatar).ToHaveCSSAsync("width", "24px");
        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Disabled" }).CheckAsync();
        await Assertions.Expect(avatar).ToBeDisabledAsync();
        var group = demo.GetByRole(AriaRole.Group);
        await Assertions.Expect(group.GetByRole(AriaRole.Button)).ToHaveCountAsync(3);
        await group.GetByRole(AriaRole.Button, new() { Name = "2 hidden users" }).PressAsync("Space");
        await Assertions.Expect(demo.GetByRole(AriaRole.Status)).ToContainTextAsync("Overflow");

        await Page.Locator("[data-doc-tab=theme]").ClickAsync();
        await Assertions.Expect(demo).ToHaveCountAsync(0);
        var preview = Page.Locator(".admiral-component-playground__preview");
        await preview.GetByRole(AriaRole.Button, new() { Name = "Alex Morozov" }).PressAsync("Enter");
        await Assertions.Expect(preview.GetByRole(AriaRole.Status)).ToHaveTextAsync("Clicks: 1");
    }
}
