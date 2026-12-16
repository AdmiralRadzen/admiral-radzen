using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Interactions;

[Category("Interactions")]
public sealed class MenuKeyboardTests : GalleryTest
{
    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task MenuWithOnlyDisabledItemsReceivesFocusAndClosesOnEscapeAsync(string theme)
    {
        await StartPageAsync(theme, "en", 600, 900);
        var gallery = new GalleryPage(Page);
        await gallery.NavigateAsync("/components/menu");
        var trigger = Page.GetByRole(AriaRole.Button, new() { Name = "Show unavailable actions", Exact = true });
        var menu = Page.GetByRole(AriaRole.Menu, new() { Name = "Unavailable actions", Exact = true });
        await trigger.PressAsync("ArrowDown");
        await Assertions.Expect(menu).ToBeVisibleAsync();
        await Assertions.Expect(trigger).ToHaveAttributeAsync("aria-expanded", "true");
        await Assertions.Expect(menu.GetByRole(AriaRole.Menuitem, new() { Name = "Archive" })).ToBeDisabledAsync();
        await Assertions.Expect(menu).ToBeFocusedAsync();
        await Page.Keyboard.PressAsync("Escape");
        await Assertions.Expect(menu).ToHaveCountAsync(0);
        await Assertions.Expect(trigger).ToBeFocusedAsync();
        await Assertions.Expect(trigger).ToHaveAttributeAsync("aria-expanded", "false");
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task PlainRadzenMenuSkipsDisabledItemsAndOpensSubmenuFromKeyboardAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        var gallery = new GalleryPage(Page);
        await gallery.NavigateAsync("/components/menu");
        await Page.Locator("[data-doc-tab=theme]").ClickAsync();
        var demo = Page.GetByTestId("native-menubar");
        var menu = demo.GetByRole(AriaRole.Menubar, new() { Name = "Document navigation", Exact = true });
        var file = menu.GetByRole(AriaRole.Menuitem, new() { Name = "File", Exact = true });
        var help = menu.GetByRole(AriaRole.Menuitem, new() { Name = "Help", Exact = true });
        var publish = menu.GetByRole(AriaRole.Menuitem, new() { Name = "Publish", Exact = true });
        var output = demo.Locator("output");
        await Assertions.Expect(publish).ToHaveAttributeAsync("aria-disabled", "true");
        await menu.PressAsync("Home");
        await Assertions.Expect(menu).ToHaveAttributeAsync("aria-activedescendant", (await file.GetAttributeAsync("id"))!);
        await menu.PressAsync("ArrowRight");
        await Assertions.Expect(menu).ToHaveAttributeAsync("aria-activedescendant", (await help.GetAttributeAsync("id"))!);
        await menu.PressAsync("Enter");
        await Assertions.Expect(output).ToHaveTextAsync("help");
        await menu.PressAsync("Home");
        await menu.PressAsync("ArrowDown");
        var export = menu.GetByRole(AriaRole.Menuitem, new() { Name = "Export", Exact = true });
        await Assertions.Expect(export).ToBeVisibleAsync();
        await menu.PressAsync("Enter");
        await Assertions.Expect(output).ToHaveTextAsync("export");
    }

    [TestCase("admiral", TestName = "Interactions: Menu: arrows, Home/End, checkbox, Escape, return focus, disabled skip / admiral")]
    [TestCase("admiral-dark", TestName = "Interactions: Menu: arrows, Home/End, checkbox, Escape, return focus, disabled skip / admiral-dark")]
    public async Task MenuArrowsHomeEndCheckboxEscapeReturnFocusDisabledSkipAsync(string theme)
    {
        // Arrange
        await StartPageAsync(theme, "en");
        var gallery = new GalleryPage(Page);
        await gallery.NavigateAsync("/components/menu");
        var trigger = Page.GetByRole(
            AriaRole.Button,
            new PageGetByRoleOptions { Name = "Open item examples", Exact = true });

        // Act: open the menu using the keyboard.
        await trigger.FocusAsync();
        await Page.Keyboard.PressAsync("ArrowDown");

        // Assert
        await Page.WaitForSelectorAsync(".admiral-menu__popup");
        await Page.WaitForFunctionAsync("() => document.activeElement?.classList.contains('admiral-menu-item')");

        Assert.That(await gallery.GetActiveTextAsync(), Does.Match(new Regex("Edit payment")));

        // Act: move to the next enabled item.
        await Page.Keyboard.PressAsync("ArrowDown");

        // Assert
        Assert.That(await gallery.GetActiveTextAsync(), Does.Match(new Regex("Pin in recent")));

        // Act: toggle the checkable menu item.
        await Page.Keyboard.PressAsync("Space");

        // Assert
        await Page.WaitForFunctionAsync("() => document.activeElement?.getAttribute('aria-checked') === 'true'");

        // Act: move to the last enabled item.
        await Page.Keyboard.PressAsync("End");

        // Assert
        Assert.That(await gallery.GetActiveTextAsync(), Does.Match(new Regex("Delete")));

        // Act: move back over the disabled entry.
        await Page.Keyboard.PressAsync("ArrowUp");

        // Assert
        Assert.That(await gallery.GetActiveTextAsync(), Does.Match(new Regex("Current operation")));

        // Act: return to the first enabled item.
        await Page.Keyboard.PressAsync("Home");

        // Assert
        Assert.That(await gallery.GetActiveTextAsync(), Does.Match(new Regex("Edit payment")));

        // Act: dismiss the menu and return focus to its trigger.
        await Page.Keyboard.PressAsync("Escape");

        // Assert
        await Page.WaitForSelectorAsync(
            ".admiral-menu__popup",
            new PageWaitForSelectorOptions { State = WaitForSelectorState.Detached });

        Assert.That(await trigger.EvaluateAsync<bool>("e => e === document.activeElement"), Is.EqualTo(true));
        Assert.That(await trigger.GetAttributeAsync("aria-expanded"), Is.EqualTo("false"));
    }

    [TestCase("admiral", TestName = "Interactions: Menu: Tab exits; resize keeps popup in viewport / admiral")]
    [TestCase("admiral-dark", TestName = "Interactions: Menu: Tab exits; resize keeps popup in viewport / admiral-dark")]
    public async Task MenuTabExitsResizeKeepsPopupInViewportAsync(string theme)
    {
        // Arrange
        await StartPageAsync(theme, "en");
        var gallery = new GalleryPage(Page);
        await gallery.NavigateAsync("/components/menu");
        var trigger = Page.Locator(".admiral-layout__body").GetByRole(
            AriaRole.Button,
            new LocatorGetByRoleOptions { Name = "Actions", Exact = true }).First;

        // Act: open the popup.
        await trigger.ClickAsync();

        // Assert
        await Page.WaitForSelectorAsync(".admiral-menu__popup");

        // Act: shrink the browser while the popup is open.
        await Page.SetViewportSizeAsync(600, 900);
        await Page.WaitForTimeoutAsync(250);

        // Assert
        var bounds = await Page.Locator(".admiral-menu__popup").GetBoundsAsync();

        Assert.That(bounds.X >= 0 && bounds.X + bounds.Width <= 600, Is.True);

        // Act: leave the popup using Tab.
        await Page.Keyboard.PressAsync("Tab");

        // Assert
        await Page.WaitForSelectorAsync(
            ".admiral-menu__popup",
            new PageWaitForSelectorOptions { State = WaitForSelectorState.Detached });

        // Cleanup: restore the original viewport.
        await Page.SetViewportSizeAsync(1440, 1000);
    }
}
