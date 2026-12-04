using SimpleSchedule.Web.Models;

namespace SimpleSchedule.Web.Data;

public static class DbInitializer
{
    public static void Initialize(AppDbContext context)
    {
        context.Database.EnsureCreated();

        if (context.Tags.Any() || context.Slots.Any())
        {
            return;
        }

        var lectureTag = new Tag { Title = "Лекція", HexColor = "#3B82F6" };
        var practiceTag = new Tag { Title = "Практика", HexColor = "#10B981" };
        var labTag = new Tag { Title = "Лабораторна", HexColor = "#F59E0B" };

        context.Tags.AddRange(lectureTag, practiceTag, labTag);
        context.SaveChanges();

        var initialSlots = new List<ScheduleSlot>
        {
            new()
            {
                Activity = "Інженерія програмного забезпечення",
                DayOfWeek = DayOfWeekType.Monday,
                StartTime = new TimeSpan(8, 30, 0),
                EndTime = new TimeSpan(10, 5, 0),
                TagId = lectureTag.Id
            },
            new()
            {
                Activity = "Тестування та забезпечення якості ПЗ",
                DayOfWeek = DayOfWeekType.Monday,
                StartTime = new TimeSpan(10, 25, 0),
                EndTime = new TimeSpan(12, 0, 0),
                TagId = labTag.Id
            },
            new()
            {
                Activity = "Архітектура веб-застосунків .NET",
                DayOfWeek = DayOfWeekType.Tuesday,
                StartTime = new TimeSpan(10, 25, 0),
                EndTime = new TimeSpan(12, 0, 0),
                TagId = lectureTag.Id
            },
            new()
            {
                Activity = "Бази даних та інформаційні системи",
                DayOfWeek = DayOfWeekType.Wednesday,
                StartTime = new TimeSpan(12, 20, 0),
                EndTime = new TimeSpan(13, 55, 0),
                TagId = practiceTag.Id
            },
            new()
            {
                Activity = "Методи оптимізації та дослідження операцій",
                DayOfWeek = DayOfWeekType.Thursday,
                StartTime = new TimeSpan(8, 30, 0),
                EndTime = new TimeSpan(10, 5, 0),
                TagId = lectureTag.Id
            },
            new()
            {
                Activity = "Практикум з автоматизованого тестування",
                DayOfWeek = DayOfWeekType.Friday,
                StartTime = new TimeSpan(10, 25, 0),
                EndTime = new TimeSpan(12, 0, 0),
                TagId = labTag.Id
            }
        };

        context.Slots.AddRange(initialSlots);
        context.SaveChanges();
    }
}
