using SimpleSchedule.Web.Models;

namespace SimpleSchedule.Web.Services;

public interface ISlotService
{
    Task<ScheduleIndexViewModel> GetWeeklyScheduleAsync(int? tagId = null);
    Task<ScheduleSlot?> GetByIdAsync(int id);
    Task<ServiceResult<ScheduleSlot>> CreateAsync(ScheduleSlot input);
    Task<ServiceResult<ScheduleSlot>> UpdateAsync(ScheduleSlot input);
    Task<ServiceResult> DeleteAsync(int id);
}
