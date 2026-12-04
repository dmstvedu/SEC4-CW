using SimpleSchedule.Web.Models;

namespace SimpleSchedule.Web.Repositories;

public interface ISlotRepository
{
    Task<List<ScheduleSlot>> GetAllAsync(int? tagId = null);
    Task<ScheduleSlot?> GetByIdAsync(int id);
    Task<bool> HasOverlapAsync(DayOfWeekType dayOfWeek, TimeSpan startTime, TimeSpan endTime, int? excludeSlotId = null);
    Task AddAsync(ScheduleSlot slot);
    Task UpdateAsync(ScheduleSlot slot);
    Task DeleteAsync(ScheduleSlot slot);
}
