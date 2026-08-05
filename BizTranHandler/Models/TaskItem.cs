namespace BizTranHandler.Models;

public enum AgeBucket
{
    Normal,
    Warning,
    Critical
}

public class TaskItem
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public TaskCategory Category { get; init; }
    public string Initiator { get; init; } = "";
    public string GlobalEmpCode { get; init; } = "";
    public string OverallBusinessProcess { get; init; } = "";
    public string BusinessProcessName { get; init; } = "";
    public string ResponsiblePerson { get; init; } = "";
    public string Company { get; init; } = "";
    public DateTime DateTimeInitiated { get; init; }
    public DateTime? DateAssigned { get; init; }

    public string ResolutionComments { get; set; } = "";
    public string OtherComments { get; set; } = "";
    public bool IsClosed { get; set; }

    // Age is measured from when the item was assigned, not when it was initiated.
    // Unassigned items (DateAssigned == null) have no age yet.
    public double AgeInHours => DateAssigned is { } assigned ? (DateTime.Now - assigned).TotalHours : 0;

    public string AgeDisplay
    {
        get
        {
            if (DateAssigned is not { } assigned)
                return "—";

            var span = DateTime.Now - assigned;
            if (span.TotalDays >= 1)
                return $"{(int)span.TotalDays}d";
            if (span.TotalHours >= 1)
                return $"{(int)span.TotalHours}h";
            return $"{Math.Max(1, (int)span.TotalMinutes)}m";
        }
    }

    public AgeBucket AgeBucket
    {
        get
        {
            if (DateAssigned is null) return AgeBucket.Normal;

            var days = AgeInHours / 24.0;
            if (days >= 3) return AgeBucket.Critical;
            if (days >= 1) return AgeBucket.Warning;
            return AgeBucket.Normal;
        }
    }
}
