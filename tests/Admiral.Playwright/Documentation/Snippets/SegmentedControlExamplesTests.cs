using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Documentation.Snippets;

[Category("Snippets")]
public sealed class SegmentedControlExamplesTests : GalleryTest
{
    [Test]
    public async Task MappedAndPlainRadzenExamplesCompileAsync()
    {
        await StartPageAsync("admiral", "en");
        await new GalleryPage(Page).NavigateAsync("/components/segmented-control");
        var snippets = new List<RenderedSnippet>();
        foreach (var tab in new[] { "admiral", "theme" })
        {
            await Page.Locator($"[data-doc-tab={tab}]").ClickAsync();
            var code = await Page.Locator(".docs-code-example pre code").InnerTextAsync();
            var snippet = new RenderedSnippet($"segmented-control-{tab}", code,
                [new("SegmentedControl.razor", "/components/segmented-control", tab, "Razor", code)]);
            snippets.Add(snippet);
        }

        await SnippetCompiler.AssertSelfContainedAsync(snippets);
    }
}
