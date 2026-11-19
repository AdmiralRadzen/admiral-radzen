using Admiral.Playwright.Pages.Components.ActionBar;

namespace Admiral.Playwright.Components.ActionBar;

[Category("ActionBar")]
public sealed class ActionBarContentBoxTests : GalleryTest
{
    [TestCase("admiral")]
    [TestCase("admiral-dark")]
    public async Task PaddingAndBorderReduceAvailableActionSpaceAsync(string theme)
    {
        await StartPageAsync(theme, "ru");
        var gallery = new ActionBarPage(Page);
        await gallery.InitializeAsync();
        await gallery.SetWidthAsync(200);
        await gallery.ExpectVisibleActionCountAsync(2);

        await gallery.SetToolbarStyleAsync("box-sizing:border-box;padding-inline:16px;border-inline:2px solid transparent");
        await gallery.ExpectVisibleActionCountAsync(1);
        await gallery.OverflowButton.ClickAsync();
        await gallery.WaitForMenuFocusAsync();
        Assert.That(await gallery.GetMenuTextsAsync(), Is.EqualTo(new[] { "Редактировать", "Копировать", "Скачать", "Удалить" }));
        await Page.Keyboard.PressAsync("Escape");

        await gallery.SetToolbarStyleAsync(string.Empty);
        await gallery.ExpectVisibleActionCountAsync(2);
    }

    [TestCase("admiral", "0.5")]
    [TestCase("admiral-dark", "0.5")]
    [TestCase("admiral", "1.25")]
    [TestCase("admiral-dark", "1.25")]
    public async Task TransformDoesNotChangeLogicalActionCapacityAsync(string theme, string scale)
    {
        await StartPageAsync(theme, "ru");
        var gallery = new ActionBarPage(Page);
        await gallery.InitializeAsync();
        await gallery.SetToolbarStyleAsync($"transform:scale({scale});transform-origin:left center");
        await gallery.SetWidthAsync(200);
        await gallery.ExpectVisibleActionCountAsync(2);
        await gallery.OverflowButton.ClickAsync();
        await gallery.WaitForMenuFocusAsync();
        Assert.That(await gallery.GetMenuTextsAsync(), Is.EqualTo(new[] { "Копировать", "Скачать", "Удалить" }));
    }
}
