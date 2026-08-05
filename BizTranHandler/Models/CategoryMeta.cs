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

    // WHelp resolves on its own and never needs a manual close; suspended items
    // are handled elsewhere. Only these three are user-closeable from the dashboard.
    public static bool IsEditable(TaskCategory category) =>
        category is TaskCategory.CR or TaskCategory.Errors or TaskCategory.Tasks;

    // Mirrors the two real SQL tables (BusinessTransactions / OtherTransactions) so the
    // close page knows which table a given category's row would need to be updated in.
    public static string TableName(TaskCategory category) => category switch
    {
        TaskCategory.CR => "BusinessTransactions",
        TaskCategory.SuspendedCR => "BusinessTransactions",
        _ => "OtherTransactions"
    };
}
