using SimpleSchedule.Web.Models;

namespace SimpleSchedule.Web.Services;

public interface ITagService
{
    Task<List<Tag>> GetAllAsync();
    Task<Tag?> GetByIdAsync(int id);
    Task<ServiceResult<Tag>> CreateAsync(string title, string hexColor);
    Task<ServiceResult<Tag>> UpdateAsync(int id, string title, string hexColor);
    Task<ServiceResult> DeleteAsync(int id);
}
