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

    public double AgeInHours => (DateTime.Now - DateTimeInitiated).TotalHours;

    public string AgeDisplay
    {
        get
        {
            var span = DateTime.Now - DateTimeInitiated;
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
            var days = AgeInHours / 24.0;
            if (days >= 3) return AgeBucket.Critical;
            if (days >= 1) return AgeBucket.Warning;
            return AgeBucket.Normal;
        }
    }
}
