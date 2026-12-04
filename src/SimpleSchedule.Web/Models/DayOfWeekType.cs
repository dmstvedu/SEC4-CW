namespace SimpleSchedule.Web.Models;

public enum DayOfWeekType
{
    Monday = 1,
    Tuesday = 2,
    Wednesday = 3,
    Thursday = 4,
    Friday = 5,
    Saturday = 6,
    Sunday = 7
}

public static class DayOfWeekExtensions
{
    private static readonly DayOfWeekType[] OrderedDays =
    [
        DayOfWeekType.Monday,
        DayOfWeekType.Tuesday,
        DayOfWeekType.Wednesday,
        DayOfWeekType.Thursday,
        DayOfWeekType.Friday,
        DayOfWeekType.Saturday,
        DayOfWeekType.Sunday
    ];

    public static IReadOnlyList<DayOfWeekType> AllDays => OrderedDays;

    public static bool IsValid(this DayOfWeekType day) =>
        Enum.IsDefined(typeof(DayOfWeekType), day);

    public static string ToUkrainianName(this DayOfWeekType day) => day switch
    {
        DayOfWeekType.Monday => "Понеділок",
        DayOfWeekType.Tuesday => "Вівторок",
        DayOfWeekType.Wednesday => "Середа",
        DayOfWeekType.Thursday => "Четвер",
        DayOfWeekType.Friday => "П'ятниця",
        DayOfWeekType.Saturday => "Субота",
        DayOfWeekType.Sunday => "Неділя",
        _ => "Невідомо"
    };
}
