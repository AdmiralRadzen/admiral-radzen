namespace Admiral.Playwright.Models.Styles;

internal sealed record SelectBarStyle(
    [property: JsonPropertyName("background")] string Background,
    [property: JsonPropertyName("color")] string Color,
    [property: JsonPropertyName("border")] string Border,
    [property: JsonPropertyName("outlineStyle")] string OutlineStyle,
    [property: JsonPropertyName("outlineWidth")] double OutlineWidth,
    [property: JsonPropertyName("outlineOffset")] double OutlineOffset,
    [property: JsonPropertyName("shadow")] string Shadow,
    [property: JsonPropertyName("height")] double Height,
    [property: JsonPropertyName("width")] double Width,
    [property: JsonPropertyName("fontSize")] double FontSize,
    [property: JsonPropertyName("iconSize")] double IconSize,
    [property: JsonPropertyName("gap")] double Gap,
    [property: JsonPropertyName("focusClearance")] double FocusClearance);
