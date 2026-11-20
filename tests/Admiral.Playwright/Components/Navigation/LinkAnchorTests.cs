using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.Navigation;

[Category("Interactions")]
public sealed class LinkAnchorTests : GalleryTest
{
    [TestCase("admiral", false)]
    [TestCase("admiral-dark", false)]
    [TestCase("admiral", true)]
    [TestCase("admiral-dark", true)]
    public async Task FragmentLinkKeepsRouteAndQueryAndDisabledLinkStaysMutedAsync(string theme, bool native)
    {
        await StartPageAsync(theme, "en", 600, 900);
        var gallery = new GalleryPage(Page);
        await gallery.NavigateAsync("/components/link?source=keyboard");
        if (native)
        {
            await Page.Locator("[data-doc-tab=theme]").ClickAsync();
        }

        var link = Page.Locator("a.rz-link").Filter(new() { HasTextString = "Details" });
        var enabledColor = await link.GetCssAsync("color");
        await gallery.SetToggleAsync("Disabled");
        await Assertions.Expect(link).ToHaveAttributeAsync("aria-disabled", "true");
        await Assertions.Expect(link).ToHaveAttributeAsync("tabindex", "-1");
        Assert.That(await link.GetAttributeAsync("href"), Is.Null);
        await Assertions.Expect(link).Not.ToHaveCSSAsync("color", enabledColor);
        var disabledColor = await link.GetCssAsync("color");
        await link.HoverAsync();
        await Assertions.Expect(link).ToHaveCSSAsync("color", disabledColor);
        await Assertions.Expect(link.Locator(".rz-link-text")).ToHaveCSSAsync("text-decoration-line", "none");
        await Page.Mouse.MoveAsync(0, 0);

        await gallery.SetToggleAsync("Disabled", false);
        await Assertions.Expect(link).ToHaveAttributeAsync("href", new Regex(@"/components/link\?source=keyboard#link-demo-target$"));
        await Page.Keyboard.PressAsync("Tab");
        await link.FocusAsync();
        await Assertions.Expect(link).ToHaveCSSAsync("outline-style", "solid");
        await Page.Keyboard.PressAsync("Enter");
        await Assertions.Expect(Page).ToHaveURLAsync(new Regex(@"/components/link\?source=keyboard#link-demo-target$"));
        if (!native)
        {
            await Assertions.Expect(Page.Locator(".admiral-component-playground output")).ToHaveTextAsync("Clicks: 1");
        }
    }

    [TestCase("admiral", false)]
    [TestCase("admiral-dark", false)]
    [TestCase("admiral", true)]
    [TestCase("admiral-dark", true)]
    public async Task TocTracksTheInnerScrollerAndJumpsToANestedSectionAsync(string theme, bool native)
    {
        await StartPageAsync(theme, "en");
        var gallery = new GalleryPage(Page);
        await gallery.NavigateAsync("/components/link");
        var toc = Page.Locator(".link-anchor-demo .rz-toc");
        if (native)
        {
            await gallery.SetToggleAsync("Admiral Anchor", false);
            await Assertions.Expect(toc).Not.ToHaveClassAsync(new Regex("admiral-anchor"));
        }

        var active = toc.Locator(".rz-toc-item-selected > .rz-toc-item-wrapper > a");
        await Assertions.Expect(active).ToHaveTextAsync("Overview");
        if (!native)
        {
            var first = toc.GetByRole(AriaRole.Link, new() { Name = "Overview", Exact = true });
            await Assertions.Expect(first).ToHaveCSSAsync("height", "28px");
            await gallery.SetToggleAsync("Small");
            await Assertions.Expect(first).ToHaveCSSAsync("height", "24px");
            await gallery.SetToggleAsync("Multiline");
            var longLabel = toc.GetByRole(AriaRole.Link, new() { NameRegex = new Regex("Example with a long") });
            await Assertions.Expect(longLabel).ToHaveCSSAsync("white-space", "normal");
            Assert.That((await longLabel.GetBoundsAsync()).Height, Is.GreaterThan(24));
        }

        var scroller = Page.Locator("#link-anchor-scroll");
        await scroller.EvaluateAsync("e => e.scrollTop = e.clientHeight");
        await Assertions.Expect(active).ToContainTextAsync("Example with a long");
        await toc.GetByRole(AriaRole.Link, new() { Name = "Notes", Exact = true }).PressAsync("Enter");
        await Assertions.Expect(Page).ToHaveURLAsync(new Regex("/components/link#link-anchor-notes$"));
        await Assertions.Expect(active).ToHaveTextAsync("Notes");
        Assert.That(await scroller.EvaluateAsync<double>("e => e.scrollTop"), Is.GreaterThan(220));
        await Page.ScreenshotAsync(new() { Path = $"{Output}/anchor-{theme}-{native}.png", Animations = ScreenshotAnimations.Disabled });
    }
}
