using System.Globalization;

namespace AmalEPeyhum;

/// <summary>One thing to do. Make these from your own records; Id leads back to them.</summary>
public sealed record WorkItem(string Id, string Title)
{
    /// <summary>One of the values in the statuses you use. WorkStatus.Defaults has to_do, in_progress and done.</summary>
    public string Status { get; init; } = "to_do";
    /// <summary>When it starts. It needs a due date too.</summary>
    public DateOnly? Start { get; init; }
    public DateOnly? Due { get; init; }
    /// <summary>What it belongs to, such as a project.</summary>
    public string? Project { get; init; }
    public string? Person { get; init; }
}

public enum WorkStage { ToDo, Doing, Done }

/// <summary>A step that work goes through. Each one is a column on the board.</summary>
public sealed record WorkStatus(string Value, string Label, WorkStage Stage)
{
    public static readonly IReadOnlyList<WorkStatus> Defaults = [new("to_do", "To do", WorkStage.ToDo), new("in_progress", "In progress", WorkStage.Doing), new("done", "Done", WorkStage.Done)];
}

/// <summary>An item was moved to another status.</summary>
public sealed record WorkMove(WorkItem Item, string Status);

/// <summary>The words and dates the views share.</summary>
internal static class WorkText
{
    public static DateOnly Now => DateOnly.FromDateTime(DateTime.Now);
    public static DateOnly Monday(DateOnly date) => date.AddDays(-(((int)date.DayOfWeek + 6) % 7));
    public static string Day(DateOnly? date) => date is not { } d ? "No date" : d.ToString(d.Year == Now.Year ? "MMM d" : "MMM d, yyyy", CultureInfo.CurrentCulture);

    /// <summary>A status that is not in the list counts as not started, so an item is never lost.</summary>
    public static WorkStatus Of(this IReadOnlyList<WorkStatus> statuses, WorkItem item) => statuses.FirstOrDefault(s => s.Value == item.Status) ?? statuses[0];
    public static bool Late(this IReadOnlyList<WorkStatus> statuses, WorkItem item, DateOnly today) => item.Due < today && statuses.Of(item).Stage != WorkStage.Done;
    public static string Tone(this IReadOnlyList<WorkStatus> statuses, WorkItem item, DateOnly today) =>
        statuses.Of(item).Stage switch { WorkStage.Done => "done", _ when statuses.Late(item, today) => "bad", WorkStage.Doing => "now", _ => "" };
    public static string Describe(this IReadOnlyList<WorkStatus> statuses, WorkItem item, DateOnly today) => statuses.Of(item).Label + (statuses.Late(item, today) ? ", late" : "")
        + (item.Due is null ? ", no date" : item.Start is null ? $", due {Day(item.Due)}" : $", {Day(item.Start)} to {Day(item.Due)}");
    public static string Join(params string?[] parts) => string.Join(", ", parts.Where(p => !string.IsNullOrWhiteSpace(p)));
}
