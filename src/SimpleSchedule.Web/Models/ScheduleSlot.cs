using System.ComponentModel.DataAnnotations;

namespace SimpleSchedule.Web.Models;

public class ScheduleSlot
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Назва заняття є обов'язковою.")]
    [StringLength(120, ErrorMessage = "Назва заняття не може перевищувати 120 символів.")]
    public string Activity { get; set; } = string.Empty;

    [Required(ErrorMessage = "Оберіть день тижня.")]
    public DayOfWeekType DayOfWeek { get; set; } = DayOfWeekType.Monday;

    [Required(ErrorMessage = "Вкажіть час початку.")]
    public TimeSpan StartTime { get; set; } = new(8, 30, 0);

    [Required(ErrorMessage = "Вкажіть час завершення.")]
    public TimeSpan EndTime { get; set; } = new(10, 5, 0);

    public int? TagId { get; set; }

    public Tag? Tag { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string FormattedTimeRange => $"{StartTime:hh\\:mm} – {EndTime:hh\\:mm}";
}
