using Microsoft.AspNetCore.Components;

namespace AmalEPeyhum;

/// <summary>What every view of the work takes.</summary>
public abstract class WorkView : ComponentBase
{
    [Parameter, EditorRequired] public IReadOnlyList<WorkItem> Items { get; set; } = [];
    [Parameter] public IReadOnlyList<WorkStatus> Statuses { get; set; } = WorkStatus.Defaults;
    /// <summary>The day that counts as today. Set it when the server and the reader are in different time zones.</summary>
    [Parameter] public DateOnly? Today { get; set; }
    /// <summary>An item was chosen.</summary>
    [Parameter] public EventCallback<WorkItem> OnOpen { get; set; }

    protected DateOnly Now => Today ?? WorkText.Now;
    protected static string Day(DateOnly? date) => WorkText.Day(date);
}
