using Microsoft.EntityFrameworkCore;
using SimpleSchedule.Web.Data;
using SimpleSchedule.Web.Models;

namespace SimpleSchedule.Web.Repositories;

public class SlotRepository : ISlotRepository
{
    private readonly AppDbContext _context;

    public SlotRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ScheduleSlot>> GetAllAsync(int? tagId = null)
    {
        var query = _context.Slots
            .Include(s => s.Tag)
            .AsNoTracking()
            .AsQueryable();

        if (tagId.HasValue)
        {
            query = query.Where(s => s.TagId == tagId.Value);
        }

        var list = await query.ToListAsync();
        return list
            .OrderBy(s => s.DayOfWeek)
            .ThenBy(s => s.StartTime)
            .ToList();
    }

    public async Task<ScheduleSlot?> GetByIdAsync(int id)
    {
        return await _context.Slots
            .Include(s => s.Tag)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<bool> HasOverlapAsync(
        DayOfWeekType dayOfWeek,
        TimeSpan startTime,
        TimeSpan endTime,
        int? excludeSlotId = null)
    {
        var daySlots = await _context.Slots
            .AsNoTracking()
            .Where(s => s.DayOfWeek == dayOfWeek)
            .ToListAsync();

        return daySlots.Any(s =>
            (!excludeSlotId.HasValue || s.Id != excludeSlotId.Value) &&
            s.StartTime < endTime &&
            s.EndTime > startTime);
    }

    public async Task AddAsync(ScheduleSlot slot)
    {
        _context.Slots.Add(slot);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(ScheduleSlot slot)
    {
        _context.Slots.Update(slot);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(ScheduleSlot slot)
    {
        _context.Slots.Remove(slot);
        await _context.SaveChangesAsync();
    }
}
