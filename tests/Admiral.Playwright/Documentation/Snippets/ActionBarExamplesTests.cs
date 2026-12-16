using Admiral.Playwright.Pages;

namespace Admiral.Playwright.Documentation.Snippets;

[Category("Snippets")]
public sealed class ActionBarExamplesTests : GalleryTest
{
    [Test]
    public async Task AdmiralAndDirectRadzenActionAndPaneExamplesCompileAsync()
    {
        await StartPageAsync("admiral", "en");
        await new GalleryPage(Page).NavigateAsync("/components/action-bar");
        var snippets = new List<RenderedSnippet>();
        foreach (var tab in new[] { "admiral", "theme" })
        {
            await Page.Locator($"[data-doc-tab={tab}]").ClickAsync();
            var examples = await Page.Locator(".docs-code-example pre code").AllAsync();
            Assert.That(examples, Has.Count.EqualTo(2));
            for (var index = 0; index < examples.Count; index++)
            {
                var code = await examples[index].InnerTextAsync();
                var snippet = new RenderedSnippet($"action-bar-{tab}-{index}", code,
                    [new("ActionBar.razor", "/components/action-bar", tab, "Razor", code)]);
                snippets.Add(snippet);
            }
        }

        await SnippetCompiler.AssertSelfContainedAsync(snippets);
    }
}
