using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Components.ImageViewer;

[Category("Interactions")]
public sealed class ImageViewerGalleryTests : GalleryTest
{
    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task DirectPreviewRestoresFocusWhenDismissedAsync(string theme)
    {
        await StartPageAsync(theme, "en", width: 390, height: 900);
        await new GalleryPage(Page).NavigateAsync("/components/image-viewer");
        var demo = Page.Locator(".admiral-component-playground").First;
        var preview = demo.Locator(".admiral-component-playground__preview");
        var tab = Page.Locator("[data-doc-tab=theme]");
        await tab.ClickAsync();
        await Assertions.Expect(tab).ToHaveAttributeAsync("aria-pressed", "true");
        var open = preview.GetByRole(AriaRole.Button, new() { Name = "Open image" });
        var dialog = preview.GetByRole(AriaRole.Dialog);
        foreach (var key in new[] { "Escape", "Enter" })
        {
            await open.PressAsync("Enter");
            await Assertions.Expect(dialog).ToBeVisibleAsync();
            await Assertions.Expect(dialog.GetByRole(AriaRole.Button)).ToBeFocusedAsync();
            await Page.Keyboard.PressAsync(key);
            await Assertions.Expect(dialog).ToBeHiddenAsync();
            await Assertions.Expect(open).ToBeFocusedAsync();
        }
    }
}
