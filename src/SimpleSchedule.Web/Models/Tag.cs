using System.ComponentModel.DataAnnotations;

namespace SimpleSchedule.Web.Models;

public class Tag
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Назва тегу є обов'язковою.")]
    [StringLength(60, ErrorMessage = "Назва тегу не може перевищувати 60 символів.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Колір HEX є обов'язковим.")]
    [RegularExpression(@"^#[0-9A-Fa-f]{6}$", ErrorMessage = "Колір має бути у форматі #RRGGBB.")]
    public string HexColor { get; set; } = "#456882";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<ScheduleSlot> Slots { get; set; } = new List<ScheduleSlot>();
}
