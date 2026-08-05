namespace BizTranHandler.Models;

public static class CategoryMeta
{
    public static IReadOnlyList<TaskCategory> All { get; } = Enum.GetValues<TaskCategory>();

    public static string Label(TaskCategory category) => category switch
    {
        TaskCategory.CR => "CR",
        TaskCategory.WHelp => "WHelp",
        TaskCategory.Errors => "Errors",
        TaskCategory.Tasks => "Tasks",
        TaskCategory.SuspendedCR => "Suspended CR",
        TaskCategory.SuspendedErrors => "Suspended Errors",
        _ => category.ToString()
    };

    public static string CssClass(TaskCategory category) => category switch
    {
        TaskCategory.CR => "cat-cr",
        TaskCategory.WHelp => "cat-whelp",
        TaskCategory.Errors => "cat-errors",
        TaskCategory.Tasks => "cat-tasks",
        TaskCategory.SuspendedCR => "cat-suspended-cr",
        TaskCategory.SuspendedErrors => "cat-suspended-errors",
        _ => "cat-default"
    };

    public static bool IsSuspended(TaskCategory category) =>
        category is TaskCategory.SuspendedCR or TaskCategory.SuspendedErrors;
}
