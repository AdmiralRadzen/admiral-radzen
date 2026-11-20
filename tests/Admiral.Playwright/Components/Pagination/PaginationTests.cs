using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.Pagination;

[Category("Interactions")]
public sealed class PaginationTests : GalleryTest
{
    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task AdmiralPickerAndSectionIndicatorUpdateBoundValuesAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/components/pagination");
        var demo = Page.GetByTestId("pagination-admiral-demo");
        var pages = demo.GetByRole(AriaRole.Navigation, new() { Name = "Result pages" });
        var pagePicker = pages.Locator(".admiral-pagination-one__page").GetByRole(AriaRole.Combobox);
        var next = pages.GetByRole(AriaRole.Button, new() { Name = "Next page" });
        var previous = pages.GetByRole(AriaRole.Button, new() { Name = "Previous page" });

        await Assertions.Expect(previous).ToBeDisabledAsync();
        await pagePicker.ClickAsync();
        await Page.GetByRole(AriaRole.Option, new() { Name = "10", Exact = true }).ClickAsync();
        await Assertions.Expect(demo.GetByRole(AriaRole.Status).First).ToHaveTextAsync("Page: 10; size: 10");
        await Assertions.Expect(pages.Locator(".admiral-pagination-one__range")).ToHaveTextAsync("91–93 of 93");
        await Assertions.Expect(next).ToBeDisabledAsync();

        await previous.PressAsync("Enter");
        await Assertions.Expect(demo.GetByRole(AriaRole.Status).First).ToHaveTextAsync("Page: 9; size: 10");
        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Simple" }).CheckAsync();
        await Assertions.Expect(pagePicker).ToHaveCountAsync(0);
        await next.ClickAsync();
        await Assertions.Expect(next).ToBeDisabledAsync();

        var sections = demo.GetByRole(AriaRole.Navigation, new() { Name = "Sections" });
        var selected = sections.GetByRole(AriaRole.Button, new() { Name = "Section 4" });
        await selected.PressAsync("Space");
        await Assertions.Expect(selected).ToHaveAttributeAsync("aria-pressed", "true");
        await Assertions.Expect(sections.Locator("[aria-current=page]")).ToHaveCountAsync(1);
        await Assertions.Expect(demo.GetByRole(AriaRole.Status).Last).ToHaveTextAsync("Section: 4");
    }

    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task DirectPagerShowsDisabledArrowsAndKeepsNativeNavigationAsync(string theme)
    {
        await StartPageAsync(theme, "en");
        await new GalleryPage(Page).NavigateAsync("/components/pagination");
        await Page.Locator("[data-doc-tab=theme]").ClickAsync();
        var demo = Page.GetByTestId("pagination-radzen-demo");
        var pager = demo.Locator(".rz-pager");
        var previous = pager.Locator(".rz-pager-prev");
        var next = pager.Locator(".rz-pager-next");

        await Assertions.Expect(previous).ToBeDisabledAsync();
        await Assertions.Expect(next).ToBeEnabledAsync();
        Assert.That(await previous.Locator(".rz-pager-icon").GetCssAsync("color"),
            Is.Not.EqualTo(await next.Locator(".rz-pager-icon").GetCssAsync("color")));

        await pager.GetByRole(AriaRole.Button, new() { Name = "Go to page 3." }).ClickAsync();
        var current = pager.Locator("[aria-current=page]");
        await Assertions.Expect(current).ToHaveTextAsync("3");
        await Assertions.Expect(demo.GetByRole(AriaRole.Status)).ToHaveTextAsync("Page: 3; size: 10");
        await previous.PressAsync("Enter");
        await Assertions.Expect(current).ToHaveTextAsync("2");

        await pager.Locator(".rz-pager-last").ClickAsync();
        await Assertions.Expect(current).ToHaveTextAsync("10");
        await Assertions.Expect(next).ToBeDisabledAsync();
        await Assertions.Expect(previous).ToBeEnabledAsync();
        Assert.That(await next.Locator(".rz-pager-icon").GetCssAsync("color"),
            Is.Not.EqualTo(await previous.Locator(".rz-pager-icon").GetCssAsync("color")));
    }
}
