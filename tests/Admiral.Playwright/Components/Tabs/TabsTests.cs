using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.Tabs;

[Category("Interactions")]
public sealed class TabsTests : GalleryTest
{
    [TestCase("admiral", false)]
    [TestCase("admiral-dark", false)]
    [TestCase("admiral", true)]
    [TestCase("admiral-dark", true)]
    public async Task NarrowTabsRevealKeyboardFocusAndSkipDisabledTabAsync(string theme, bool direct)
    {
        await StartPageAsync(theme, "en", width: 390, height: 850);
        await new GalleryPage(Page).NavigateAsync("/components/tabs");
        if (direct)
        {
            await Page.Locator("[data-doc-tab=theme]").ClickAsync();
        }

        var demo = Page.GetByTestId(direct ? "tabs-radzen-demo" : "tabs-admiral-demo");
        var nav = demo.GetByRole(AriaRole.Tablist, new() { Name = "Account sections" });
        var overview = nav.GetByRole(AriaRole.Tab, new() { Name = "Overview" });
        var disabled = nav.GetByRole(AriaRole.Tab, new() { Name = "Unavailable" });
        var history = nav.GetByRole(AriaRole.Tab, new() { Name = "Transaction history" });
        var settings = nav.GetByRole(AriaRole.Tab, new() { Name = "Account settings" });
        await Assertions.Expect(disabled).ToBeDisabledAsync();
        await Assertions.Expect(demo.GetByRole(AriaRole.Button, new() { Name = "Scroll tabs forward" })).ToBeVisibleAsync();

        await nav.PressAsync("ArrowRight");
        await Assertions.Expect(nav).ToHaveAttributeAsync("aria-activedescendant", (await history.GetAttributeAsync("id"))!);
        await Assertions.Expect(overview).ToHaveAttributeAsync("aria-selected", "true");

        await nav.PressAsync("End");
        await Assertions.Expect(nav).ToHaveAttributeAsync("aria-activedescendant", (await settings.GetAttributeAsync("id"))!);
        await Page.WaitForFunctionAsync("""
            () => {
              const list = document.activeElement;
              if (list?.getAttribute('role') !== 'tablist') return false;
              const active = document.getElementById(list.getAttribute('aria-activedescendant'));
              if (!active) return false;
              const tab = active.getBoundingClientRect();
              const bounds = list.getBoundingClientRect();
              return list.scrollLeft > 0 && tab.left >= bounds.left - 1 && tab.right <= bounds.right + 1;
            }
            """);
        if (!direct)
        {
            await Assertions.Expect(settings).ToHaveCSSAsync("outline-width", "2px");
            await Assertions.Expect(settings).ToHaveCSSAsync("outline-style", "solid");
        }

        await nav.PressAsync("Enter");
        await Assertions.Expect(settings).ToHaveAttributeAsync("aria-selected", "true");
        await Assertions.Expect(demo.GetByRole(AriaRole.Tabpanel)).ToHaveTextAsync("Account preferences");
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task FilledTabsKeepLabelsAndIconsVisibleAndSwitchClientPanelsAsync(string theme)
    {
        await StartPageAsync(theme, "en", width: 390, height: 850);
        await new GalleryPage(Page).NavigateAsync("/components/tabs");
        var demo = Page.GetByTestId("tabs-admiral-demo");
        await demo.GetByRole(AriaRole.Combobox, new() { Name = "Render mode" }).SelectOptionAsync("Client");
        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Size M" }).CheckAsync();
        var nav = demo.GetByRole(AriaRole.Tablist);
        var overview = nav.GetByRole(AriaRole.Tab, new() { Name = "Overview" });
        var history = nav.GetByRole(AriaRole.Tab, new() { Name = "Transaction history" });
        var settings = nav.GetByRole(AriaRole.Tab, new() { Name = "Account settings" });
        await Assertions.Expect(overview).ToHaveCSSAsync("height", "40px");
        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Fill width" }).CheckAsync();
        await Assertions.Expect(demo.Locator(".admiral-tabs--fill")).ToHaveCountAsync(1);
        await Assertions.Expect(history.Locator("svg")).ToBeVisibleAsync();
        await Assertions.Expect(demo.GetByRole(AriaRole.Button, new() { Name = "Scroll tabs forward" })).ToBeVisibleAsync();

        Assert.That(await nav.EvaluateAsync<bool>("""
            list => [...list.querySelectorAll('[role=tab]')].every(button => button.scrollWidth <= button.clientWidth + 1)
            """), Is.True, "Each tab keeps its label and icon inside the button at narrow widths");

        await nav.PressAsync("End");
        await Assertions.Expect(nav).ToHaveAttributeAsync("aria-activedescendant", (await settings.GetAttributeAsync("id"))!);
        await nav.PressAsync("Space");
        await Assertions.Expect(settings).ToHaveAttributeAsync("aria-selected", "true");
        await Assertions.Expect(demo.GetByRole(AriaRole.Tabpanel)).ToHaveTextAsync("Account preferences");
        await Assertions.Expect(demo.GetByRole(AriaRole.Tabpanel, new() { IncludeHidden = true })).ToHaveCountAsync(4);
    }
}
