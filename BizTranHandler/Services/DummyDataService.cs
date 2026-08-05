using BizTranHandler.Models;

namespace BizTranHandler.Services;

public class DummyDataService
{
    private static readonly string[] Names =
    {
        "M. Phiri", "T. Banda", "K. Mwansa", "J. Zulu", "A. Chanda",
        "S. Tembo", "R. Mulenga", "L. Kabwe", "D. Sakala", "N. Chilufya"
    };

    private static readonly string[] BusinessProcesses =
    {
        "Promotion", "Transfer", "Onboarding", "Access Request",
        "Termination", "Leave Request", "Expense Claim", "Salary Adjustment"
    };

    private static readonly string[] Companies =
    {
        "Acme Corp", "Globex Ltd", "Initech", "Umbrella Co",
        "Stark Industries", "Wayne Holdings"
    };

    private readonly List<TaskItem> _items;

    public DummyDataService()
    {
        _items = GenerateItems(150);
    }

    public IReadOnlyList<TaskItem> GetAll() => _items;

    public TaskItem? GetById(Guid id) => _items.FirstOrDefault(i => i.Id == id);

    public void CloseItem(Guid id, string resolutionComments, string otherComments)
    {
        var item = GetById(id);
        if (item is null) return;

        item.ResolutionComments = resolutionComments;
        item.OtherComments = otherComments;
        item.IsClosed = true;
    }

    private static List<TaskItem> GenerateItems(int count)
    {
        var random = new Random();
        var categories = CategoryMeta.All;
        var items = new List<TaskItem>(count);

        for (var i = 0; i < count; i++)
        {
            var category = categories[random.Next(categories.Count)];
            var process = BusinessProcesses[random.Next(BusinessProcesses.Length)];
            var initiator = Names[random.Next(Names.Length)];
            var responsible = Names[random.Next(Names.Length)];

            // Mix of ages: mostly recent, with a meaningful tail stretching to several days old.
            var ageMinutes = random.Next(100) switch
            {
                < 30 => random.Next(1, 24 * 60),           // under a day
                < 65 => random.Next(24 * 60, 3 * 24 * 60), // 1-3 days
                < 90 => random.Next(3 * 24 * 60, 7 * 24 * 60), // 3-7 days
                _ => random.Next(7 * 24 * 60, 12 * 24 * 60)    // up to ~12 days
            };
            var initiated = DateTime.Now.AddMinutes(-ageMinutes);

            DateTime? assigned = random.Next(100) < 70
                ? initiated.AddMinutes(random.Next(5, Math.Max(6, ageMinutes)))
                : null;

            items.Add(new TaskItem
            {
                Category = category,
                Initiator = initiator,
                GlobalEmpCode = $"E{random.Next(10000, 99999)}",
                OverallBusinessProcess = $"{process}: {initiator}",
                BusinessProcessName = process,
                ResponsiblePerson = responsible,
                Company = Companies[random.Next(Companies.Length)],
                DateTimeInitiated = initiated,
                DateAssigned = assigned
            });
        }

        return items;
    }
}
