using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Radzen;
using Radzen.Admiral.Components.Models;
using Radzen.Blazor;

namespace Radzen.Admiral.Components;

public partial class AdmiralGroupActionsPane
{
    [Inject] private IJSRuntime JS { get; set; } = default!;

    [Parameter]
    public IReadOnlyList<AdmiralActionItem> Actions { get; set; } = [];

    [Parameter]
    public EventCallback<AdmiralActionItem> ActionClicked { get; set; }

    [Parameter]
    public AdmiralGroupActionsPaneSize Size { get; set; } = AdmiralGroupActionsPaneSize.ExtraLarge;

    [Parameter]
    public IReadOnlyList<AdmiralPaneColumn> Columns { get; set; } = [];

    [Parameter]
    public EventCallback<IReadOnlyList<AdmiralPaneColumn>> ColumnsChanged { get; set; }

    [Parameter]
    public string SearchValue { get; set; } = string.Empty;

    [Parameter]
    public EventCallback<string> SearchValueChanged { get; set; }

    [Parameter]
    public bool ShowSettings { get; set; } = true;

    /// <summary>Disables columns and settings controls; search and text actions remain independent.</summary>
    [Parameter]
    public bool SettingsButtonsDisabled { get; set; }

    [Parameter]
    public EventCallback SettingsClicked { get; set; }

    [Parameter]
    public string SearchPlaceholder { get; set; } = "Search";

    [Parameter]
    public string SearchAriaLabel { get; set; } = "Search";

    [Parameter]
    public string OpenSearchAriaLabel { get; set; } = "Open search";

    [Parameter]
    public string CloseSearchAriaLabel { get; set; } = "Close search";

    [Parameter]
    public string ConfigureColumnsAriaLabel { get; set; } = "Configure columns";

    [Parameter]
    public string VisibleColumnsAriaLabel { get; set; } = "Visible columns";

    [Parameter]
    public string SettingsAriaLabel { get; set; } = "Settings";

    [Parameter]
    public string? Class { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private bool searchOpen;
    private bool columnsOpen;
    private bool focusColumns;
    private readonly string columnsPopupId = $"admiral-group-columns-{Guid.NewGuid():N}";
    private ElementReference columnsTrigger;
    private ElementReference columnsMenu;
    private ElementReference searchInput;
    private bool focusSearch;
    private bool focusSearchTrigger;
    private RadzenButton? searchTrigger;
    private RadzenButton? columnsButton;
    private RadzenPopup? columnsPopup;
    private bool IsCompact => Size is AdmiralGroupActionsPaneSize.Small or AdmiralGroupActionsPaneSize.Medium;
    private ButtonSize ActionButtonSize => IsCompact ? ButtonSize.ExtraSmall : ButtonSize.Small;
    private ButtonSize ToolButtonSize => IsCompact ? ButtonSize.ExtraSmall : ButtonSize.Medium;
    private string PopupCssClass => "admiral-group-actions-pane__popup admiral-group-actions-pane__popup--" + (Size switch
    {
        AdmiralGroupActionsPaneSize.Small => "s",
        AdmiralGroupActionsPaneSize.Medium => "m",
        AdmiralGroupActionsPaneSize.Large => "l",
        _ => "xl"
    });
    private string CssClass => string.Join(' ', new[] { "admiral-group-actions-pane", ShowSettings ? null : "admiral-group-actions-pane--without-settings", Class }
        .Prepend(Size switch
        {
            AdmiralGroupActionsPaneSize.Small => "admiral-group-actions-pane--s",
            AdmiralGroupActionsPaneSize.Medium => "admiral-group-actions-pane--m",
            AdmiralGroupActionsPaneSize.Large => "admiral-group-actions-pane--l",
            _ => "admiral-group-actions-pane--xl"
        })
        .Where(value => !string.IsNullOrWhiteSpace(value)));

    private Task InvokeAction(AdmiralActionItem item) => item.Disabled
        ? Task.CompletedTask
        : ActionClicked.InvokeAsync(item);

    private Task InvokeSettings(MouseEventArgs _) => SettingsButtonsDisabled
        ? Task.CompletedTask
        : SettingsClicked.InvokeAsync();

    protected override async Task OnParametersSetAsync()
    {
        if (columnsOpen && (SettingsButtonsDisabled || Columns.Count == 0))
        {
            focusColumns = false;
            if (columnsPopup is not null)
                await columnsPopup.CloseAsync();
        }
    }

    private void OpenSearch(MouseEventArgs _)
    {
        searchOpen = true;
        focusSearch = true;
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (focusColumns && columnsOpen)
        {
            focusColumns = false;
            await using var module = await JS.InvokeAsync<IJSObjectReference>("import", "./_content/Radzen.Admiral.Components/admiral-group-actions-pane.js");
            await module.InvokeVoidAsync("focusFirstCheckbox", columnsMenu, columnsButton?.Element);
        }
        else if (focusSearch)
        {
            focusSearch = false;
            await searchInput.FocusAsync();
        }
        else if (focusSearchTrigger && searchTrigger is not null)
        {
            focusSearchTrigger = false;
            await searchTrigger.Element.FocusAsync();
        }
    }

    private Task SearchKeyDown(KeyboardEventArgs args) => args.Key == "Escape" ? CloseSearch() : Task.CompletedTask;

    private async Task CloseSearch()
    {
        searchOpen = false;
        focusSearchTrigger = true;
        await SearchValueChanged.InvokeAsync(string.Empty);
    }

    private Task HandleSearchInput(ChangeEventArgs args) =>
        SearchValueChanged.InvokeAsync(args.Value?.ToString() ?? string.Empty);

    private Task ChangeColumn(AdmiralPaneColumn column, bool visible)
    {
        if (SettingsButtonsDisabled || Columns.FirstOrDefault(item => item.Id == column.Id) is not { Disabled: false })
            return Task.CompletedTask;
        var updated = Columns.Select(item => item.Id == column.Id ? item with { Visible = visible } : item).ToArray();
        return ColumnsChanged.InvokeAsync(updated);
    }

    private async Task ToggleColumns(MouseEventArgs _)
    {
        if (SettingsButtonsDisabled || Columns.Count == 0 || columnsPopup is null)
            return;
        await columnsPopup.ToggleAsync(columnsTrigger, syncWidth: true);
        focusColumns = columnsOpen;
    }

    private async Task ColumnsKeyDown(KeyboardEventArgs args)
    {
        if (args.Key != "Escape" || columnsPopup is null)
            return;
        await columnsPopup.CloseAsync();
        if (!SettingsButtonsDisabled && Columns.Count > 0 && columnsButton is not null)
            await columnsButton.Element.FocusAsync();
    }
    private void OnColumnsOpened() => columnsOpen = true;
    private void OnColumnsClosed() { columnsOpen = false; focusColumns = false; }
}
