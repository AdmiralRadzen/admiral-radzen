using Admiral.Playwright.Pages;
using Admiral.Playwright.Pages.Components.Layout;

namespace Admiral.Playwright.Components.SideMenu;

[Category("Interactions")]
public sealed class SideMenuTests : GalleryTest
{
    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task UnboundGroupRespondsToExternalExpansionAndLocalTogglesAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/components/side-menu");
        var nav = Page.GetByRole(AriaRole.Navigation, new() { Name = "Admiral sections" });
        var reports = nav.GetByRole(AriaRole.Button, new() { Name = "Reports", Exact = true });
        var external = Page.GetByRole(AriaRole.Checkbox, new() { Name = "Open reports from the application" });
        var child = nav.GetByRole(AriaRole.Link, new() { Name = "Monthly report" });

        await Assertions.Expect(reports).ToHaveAttributeAsync("aria-expanded", "false");
        await external.CheckAsync();
        await Assertions.Expect(reports).ToHaveAttributeAsync("aria-expanded", "true");
        await Assertions.Expect(child).ToBeVisibleAsync();
        await external.UncheckAsync();
        await Assertions.Expect(child).ToBeHiddenAsync();
        await reports.PressAsync("Enter");
        await Assertions.Expect(child).ToBeVisibleAsync();

        var toggle = nav.GetByRole(AriaRole.Button, new() { Name = "Toggle settings" });
        await nav.GetByRole(AriaRole.Link, new() { Name = "Settings" }).PressAsync("Tab");
        await Assertions.Expect(toggle).ToBeFocusedAsync();
        await Assertions.Expect(toggle).ToHaveCSSAsync("outline-style", "solid");
        await Assertions.Expect(toggle).ToHaveCSSAsync("outline-width", "2px");
        await Page.Keyboard.PressAsync("Space");
        await Assertions.Expect(nav.GetByRole(AriaRole.Link, new() { Name = "Integration" })).ToBeVisibleAsync();
        await Assertions.Expect(Page).ToHaveURLAsync(BaseUrl.TrimEnd('/') + "/components/side-menu");
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task TabSkipsOpenDisabledBranchAsync(string theme)
    {
        await StartPageAsync(theme, "en", width: 390, height: 850);
        await new GalleryPage(Page).NavigateAsync("/components/side-menu");
        var nav = Page.GetByRole(AriaRole.Navigation, new() { Name = "Admiral sections" });
        await Assertions.Expect(nav.Locator(".admiral-side-menu__close")).ToHaveCountAsync(0);
        var disabledBranch = nav.Locator(".admiral-side-menu-item--disabled");
        await Assertions.Expect(disabledBranch).ToHaveCSSAsync("opacity", "0.2");
        await Assertions.Expect(disabledBranch.Locator(".admiral-side-menu-item__children")).ToHaveAttributeAsync("inert", "");
        await Assertions.Expect(nav.GetByRole(AriaRole.Button, new() { Name = "Unavailable section" })).ToBeDisabledAsync();
        await nav.GetByRole(AriaRole.Button, new() { Name = "Reports", Exact = true }).PressAsync("Tab");
        await Assertions.Expect(nav.GetByRole(AriaRole.Link, new() { Name = "Settings" })).ToBeFocusedAsync();
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task CloseButtonInMobileLayoutSlotClosesSidebarAsync(string theme)
    {
        await StartPageAsync(theme, "en", width: 390, height: 850);
        var layout = new LayoutPage(Page);
        await layout.InitializeAsync("header-sidebar-body-footer");
        var trigger = layout.Header.GetByRole(AriaRole.Button, new() { Name = "Open navigation", Exact = true });
        await trigger.PressAsync("Enter");
        await layout.Sidebar.GetByRole(AriaRole.Button, new() { Name = "Close navigation", Exact = true }).ClickAsync();
        await Assertions.Expect(layout.Sidebar).ToHaveCSSAsync("visibility", "hidden");
        await Assertions.Expect(trigger).ToBeFocusedAsync();
    }

    [TestCase("admiral", 1440)]
    [TestCase("admiral-dark", 1440)]
    [TestCase("admiral", 390)]
    [TestCase("admiral-dark", 390)]
    public async Task DirectSidebarKeepsPanelMenuStatesAndKeyboardNavigationAsync(string theme, int width)
    {
        await StartPageAsync(theme, "en", width: width, height: 850);
        await new GalleryPage(Page).NavigateAsync("/components/side-menu");
        await Page.Locator("[data-doc-tab=theme]").ClickAsync();
        var demo = Page.GetByTestId("side-menu-radzen");
        var trigger = demo.GetByRole(AriaRole.Button, new() { Name = "Toggle sidebar" });
        var menu = demo.GetByRole(AriaRole.Menu, new() { Name = "Radzen sections" });
        var disabled = menu.GetByRole(AriaRole.Menuitem, new() { Name = "Unavailable section" });
        var reports = menu.GetByRole(AriaRole.Menuitem, new() { Name = "Reports", Exact = true });

        await Assertions.Expect(demo.Locator(".rz-navigation-item-wrapper-active")).ToBeVisibleAsync();
        await Assertions.Expect(disabled).ToBeDisabledAsync();
        await Assertions.Expect(disabled).ToHaveCSSAsync("opacity", "0.2");

        await trigger.ClickAsync();
        await Assertions.Expect(trigger).ToHaveAttributeAsync("aria-expanded", "false");
        await trigger.ClickAsync();
        await Assertions.Expect(trigger).ToHaveAttributeAsync("aria-expanded", "true");

        await menu.FocusAsync();
        await Page.Keyboard.PressAsync("End");
        await Assertions.Expect(menu).ToHaveAttributeAsync("aria-activedescendant", (await disabled.GetAttributeAsync("id"))!);
        await Page.Keyboard.PressAsync("Enter");
        await Page.Keyboard.PressAsync("ArrowUp");
        await Assertions.Expect(menu).ToHaveAttributeAsync("aria-activedescendant", (await reports.GetAttributeAsync("id"))!);
        await Page.Keyboard.PressAsync("Enter");
        await Assertions.Expect(reports).ToHaveAttributeAsync("aria-expanded", "true");
        var child = menu.GetByRole(AriaRole.Menuitem, new() { Name = "Monthly report" });
        await Assertions.Expect(menu).ToHaveAttributeAsync("aria-activedescendant", (await child.GetAttributeAsync("id"))!);
        await Page.Keyboard.PressAsync("Enter");
        await Assertions.Expect(Page).ToHaveURLAsync(BaseUrl.TrimEnd('/') + "/components/pagination");
    }
}
