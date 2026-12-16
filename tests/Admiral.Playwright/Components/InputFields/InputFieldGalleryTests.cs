using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.InputFields;

[Category("Interactions")]
public sealed class InputFieldGalleryTests : GalleryTest
{
    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task LabelFocusChildValueAndSizesAsync(string theme)
    {
        await StartPageAsync(theme, "en", width: 390, height: 900);
        await new GalleryPage(Page).NavigateAsync("/components/input-field");
        var demo = Page.Locator(".admiral-component-playground").First;
        var preview = demo.Locator(".admiral-component-playground__preview");
        var input = preview.GetByRole(AriaRole.Textbox, new() { Name = "Name" });
        var size = demo.GetByRole(AriaRole.Combobox, new() { Name = "Size" });
        foreach (var (option, height) in new[] { ("Small", 32), ("Medium", 40), ("ExtraLarge", 56) })
        {
            await size.SelectOptionAsync(option);
            await Assertions.Expect(input).ToHaveCSSAsync("height", $"{height}px");
        }
        await EnterNameAsync();
        var tab = Page.Locator("[data-doc-tab=theme]");
        await tab.ClickAsync();
        await Assertions.Expect(tab).ToHaveAttributeAsync("aria-pressed", "true");
        await EnterNameAsync();

        async Task EnterNameAsync()
        {
            await preview.GetByText("Name", new() { Exact = true }).ClickAsync();
            await Assertions.Expect(input).ToBeFocusedAsync();
            await input.FillAsync("Ada");
            await input.PressAsync("Tab");
            await Assertions.Expect(preview.GetByRole(AriaRole.Status)).ToContainTextAsync("Ada");
        }
    }
}
