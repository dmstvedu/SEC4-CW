using Microsoft.EntityFrameworkCore;
using SimpleSchedule.Web.Data;
using SimpleSchedule.Web.Models;

namespace SimpleSchedule.Web.Repositories;

public class TagRepository : ITagRepository
{
    private readonly AppDbContext _context;

    public TagRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Tag>> GetAllAsync()
    {
        return await _context.Tags
            .AsNoTracking()
            .OrderBy(t => t.Title)
            .ToListAsync();
    }

    public async Task<Tag?> GetByIdAsync(int id)
    {
        return await _context.Tags.FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Tag?> GetByTitleAsync(string title)
    {
        var normalized = title.Trim().ToLower();
        var tags = await _context.Tags.AsNoTracking().ToListAsync();
        return tags.FirstOrDefault(t => t.Title.Trim().ToLower() == normalized);
    }

    public async Task AddAsync(Tag tag)
    {
        _context.Tags.Add(tag);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Tag tag)
    {
        _context.Tags.Update(tag);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Tag tag)
    {
        _context.Tags.Remove(tag);
        await _context.SaveChangesAsync();
    }
}
