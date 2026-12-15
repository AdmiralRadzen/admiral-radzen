namespace Admiral.Playwright.Infrastructure.Browser;

public abstract class GalleryTest : BrowserTest
{
    protected IPage Page { get; private set; } = null!;
    protected IBrowserContext Context { get; private set; } = null!;

    // A stable root scrollbar gutter can be included in clientWidth but excluded from fixed positioning.
    protected Task<double> FixedViewportWidthAsync() => Page.EvaluateAsync<double>("""
        () => {
            const probe = document.createElement('div');
            probe.style.cssText = 'position:fixed;inset:0;visibility:hidden;pointer-events:none';
            document.body.append(probe);
            const width = probe.getBoundingClientRect().width;
            probe.remove();
            return width;
        }
        """);

    protected async Task StartPageAsync(string theme, string culture = "ru", int width = 1440, int height = 1000)
    {
        (Context, Page) = await NewPageAsync(theme, culture, width, height);
    }
}
