namespace SimpleSchedule.Web.Models;

public class ScheduleIndexViewModel
{
    public Dictionary<DayOfWeekType, List<ScheduleSlot>> Days { get; set; } = new();

    public List<Tag> Tags { get; set; } = new();

    public int? SelectedTagId { get; set; }

    public int TotalSlotsCount { get; set; }
}
