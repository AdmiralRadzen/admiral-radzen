namespace Admiral.Playwright.Documentation.Snippets;

internal sealed class SnippetCompiler
{
    private readonly PackageConsumer _consumer;
    private readonly string _snippetFile;

    private SnippetCompiler(PackageConsumer consumer)
    {
        _consumer = consumer;
        _snippetFile = Path.Combine(consumer.Directory, "ValidationSnippet.razor");
    }

    public static async Task<SnippetCompiler> CreateAsync()
    {
        var compiler = new SnippetCompiler(await PackageConsumer.PrepareAsync("snippets"));
        await File.WriteAllTextAsync(compiler._snippetFile, "<p>Package consumer baseline</p>\n");
        await ProcessRunner.RunAsync(
            "dotnet",
            ["build", compiler._consumer.Project, "--no-restore", "-nologo", "-v:q"],
            environment: compiler._consumer.Environment);
        return compiler;
    }

    public static async Task AssertSelfContainedAsync(IEnumerable<RenderedSnippet> snippets)
    {
        var compiler = await CreateAsync();
        var results = await compiler.CompileBatchAsync(snippets);
        Assert.That(results, Is.Not.Empty);
        foreach (var result in results)
        {
            Assert.That(result.Status, Is.EqualTo("self-contained"), $"{result.Id}: {result.Output}");
        }
    }

    public async Task<SnippetCompilation[]> CompileBatchAsync(IEnumerable<RenderedSnippet> snippets)
    {
        var items = snippets.ToArray();
        var results = new SnippetCompilation[items.Length];
        var pending = new Dictionary<int, string>();
        var isolated = new List<int>();
        try
        {
            for (var index = 0; index < items.Length; index++)
            {
                if (RequiresHostContext(items[index]))
                {
                    results[index] = await CompileAsync(items[index]);
                    continue;
                }

                var path = Path.Combine(_consumer.Directory, $"Example{index}.razor");
                pending.Add(index, path);
                await File.WriteAllTextAsync(path, items[index].Code + "\n");
            }

            while (pending.Count > 0)
            {
                var built = await ProcessRunner.RunWithResultAsync(
                    "dotnet",
                    ["build", _consumer.Project, "--no-restore", "-nologo", "-v:q"],
                    environment: _consumer.Environment);
                var diagnostics = ExtractDiagnostics(built.Output, "error")
                    .Concat(ExtractDiagnostics(built.Output, "warning")).ToArray();
                if (built.Code == 0 && diagnostics.Length == 0)
                {
                    foreach (var index in pending.Keys)
                    {
                        var item = items[index];
                        results[index] = new(item.Id, "self-contained", item.Occurrences, [], [], [], built.Output);
                    }
                    break;
                }

                // Recheck diagnostics in isolation. Generated-code errors may lack a Razor path.
                var retry = pending.Where(file => diagnostics.Any(line => line.Contains(Path.GetFileName(file.Value) + "(")))
                    .Select(file => file.Key).ToArray();
                if (retry.Length == 0)
                {
                    retry = pending.Keys.ToArray();
                }
                foreach (var index in retry)
                {
                    File.Delete(pending[index]);
                    pending.Remove(index);
                    isolated.Add(index);
                }
            }
        }
        finally
        {
            foreach (var file in pending.Values)
            {
                File.Delete(file);
            }
        }

        foreach (var index in isolated)
        {
            results[index] = await CompileAsync(items[index]);
        }
        return results;
    }

    private async Task<SnippetCompilation> CompileAsync(RenderedSnippet snippet)
    {
        if (RequiresHostContext(snippet))
        {
            return new SnippetCompilation(snippet.Id, "requires-host-context", snippet.Occurrences, [], [], [], "");
        }

        await File.WriteAllTextAsync(_snippetFile, snippet.Code + "\n");
        var built = await ProcessRunner.RunWithResultAsync(
            "dotnet",
            ["build", _consumer.Project, "--no-restore", "-nologo", "-v:q"],
            environment: _consumer.Environment);
        var diagnostics = ExtractDiagnostics(built.Output, "error");
        var warnings = ExtractDiagnostics(built.Output, "warning");
        var codes = diagnostics
            .Select(line => Regex.Match(line, @"\berror ((?:CS|RZ)\d+)\b").Groups[1].Value)
            .ToArray();
        var symbols = diagnostics
            .Where(line => Regex.IsMatch(line, @"\berror (?:CS0103|CS0246)\b"))
            .Select(line => Regex.Match(line, "[\"“'‘]([^\"”'’]+)[\"”'’]").Groups[1].Value)
            .Distinct()
            .ToArray();
        var missingContext = codes.Length > 0
            && codes.All(code => code is "CS0103" or "CS0246")
            && !symbols.Any(symbol => symbol is "True" or "False");
        var status = built.Code == 0
            ? warnings.Any(line => line.Contains("warning RZ10012")) ? "compiler-warning" : "self-contained"
            : missingContext ? "requires-component-context" : "compiler-failure";
        return new SnippetCompilation(
            snippet.Id,
            status,
            snippet.Occurrences,
            symbols,
            diagnostics,
            warnings,
            built.Output);
    }

    private static string[] ExtractDiagnostics(string output, string severity)
    {
        return output.Split('\n')
            .Where(line => Regex.IsMatch(line, $@"\b{severity} (?:CS|RZ)\d+\b"))
            .Distinct()
            .ToArray();
    }

    private static bool RequiresHostContext(RenderedSnippet snippet)
    {
        return Regex.IsMatch(snippet.Occurrences[0].Title,
                @"Program\.cs|Host page|Theme and icon assets", RegexOptions.IgnoreCase)
            || Regex.IsMatch(snippet.Code, @"^\s*(<link\b|<script\b|builder\.|using Microsoft\.)");
    }
}
