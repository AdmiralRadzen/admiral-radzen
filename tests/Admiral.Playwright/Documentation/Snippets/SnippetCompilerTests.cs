namespace Admiral.Playwright.Documentation.Snippets;

[Category("Snippets")]
public sealed class SnippetCompilerTests
{
    [Test]
    public async Task MixedBatchKeepsDiagnosticsLocalAndPreservesOrderAsync()
    {
        var compiler = await SnippetCompiler.CreateAsync();
        var results = await compiler.CompileBatchAsync([
            Example("valid", "<RadzenButton Text=\"OK\" />"),
            Example("invalid", "@code { int value = ; }"),
            Example("host", "<script src=\"app.js\"></script>"),
            Example("context", "<p>@missingValue</p>"),
            Example("unknown", "<UnknownExampleComponent />")
        ]);

        Assert.That(results.Select(result => result.Status), Is.EqualTo(new[]
        {
            "self-contained", "compiler-failure", "requires-host-context", "requires-component-context", "compiler-warning"
        }));
        Assert.That(results[0].Diagnostics, Is.Empty);
        Assert.That(results[1].Diagnostics, Is.Not.Empty);
        Assert.That(results[4].Warnings, Is.Not.Empty);

        static RenderedSnippet Example(string id, string code) =>
            new(id, code, [new("Example.razor", "/example", "admiral", "Razor", code)]);
    }
}
