using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.InputFields;

[Category("Interactions")]
public sealed class InputFieldsTests : GalleryTest
{
    [TestCase("admiral", "text-input")]
    [TestCase("admiral-dark", "text-input")]
    [TestCase("admiral", "number-input")]
    [TestCase("admiral-dark", "number-input")]
    [TestCase("admiral", "text-area")]
    [TestCase("admiral-dark", "text-area")]
    public async Task KeyboardClearReturnsFocusAndDirectControlsRespectSizeAndDisabledAsync(string theme, string route)
    {
        await StartPageAsync(theme, "en", width: 390, height: 900);
        await new GalleryPage(Page).NavigateAsync("/components/" + route);
        var demo = Page.Locator(".admiral-component-playground").First;
        var preview = demo.Locator(".admiral-component-playground__preview");
        var field = preview.Locator("input, textarea");
        var clear = preview.GetByRole(AriaRole.Button, new() { Name = "Clear value" });

        await clear.PressAsync("Enter");
        await Assertions.Expect(field).ToHaveValueAsync("");
        await Assertions.Expect(field).ToBeFocusedAsync();
        await Assertions.Expect(clear).ToHaveCountAsync(0);
        await field.PressAsync("5");
        await Assertions.Expect(clear).ToBeVisibleAsync();
        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Disabled" }).CheckAsync();
        await Assertions.Expect(field).ToBeDisabledAsync();
        await Assertions.Expect(clear).ToHaveCountAsync(0);

        await Page.Locator("[data-doc-tab=theme]").ClickAsync();
        var size = demo.GetByRole(AriaRole.Combobox, new() { Name = route == "text-area" ? "Dimension" : "Theme size" });
        await preview.Locator(".admiral-text-input, .admiral-number-input, .admiral-text-area").WaitForAsync(new() { State = WaitForSelectorState.Detached });
        if (route == "text-input")
        {
            var value = demo.GetByRole(AriaRole.Textbox, new() { Name = "Text / Value" });
            await value.FillAsync("New value");
            await value.PressAsync("Tab");
            await Assertions.Expect(field).ToHaveValueAsync("New value");
        }

        var surface = preview.Locator(".rz-form-field-content, .rz-numeric, textarea");
        if (route == "number-input")
        {
            var up = preview.Locator(".rz-numeric-up");
            Assert.That(ColorContrast.Ratio(await up.GetCssAsync("color"), await surface.GetCssAsync("background-color")),
                Is.GreaterThanOrEqualTo(3));
            await up.ClickAsync();
            await Assertions.Expect(field).ToHaveValueAsync("101");
        }
        foreach (var (option, height, areaHeight) in new[] { ("s", 32, 70), ("m", 40, 86), ("xl", 56, 102) })
        {
            await size.SelectOptionAsync(option);
            await Assertions.Expect(surface).ToHaveCSSAsync("height", $"{(route == "text-area" ? areaHeight : height)}px");
        }
        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Disabled" }).CheckAsync();
        await Assertions.Expect(field).ToBeDisabledAsync();
    }
}
