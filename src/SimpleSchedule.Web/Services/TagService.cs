using System.Text.RegularExpressions;
using SimpleSchedule.Web.Models;
using SimpleSchedule.Web.Repositories;

namespace SimpleSchedule.Web.Services;

public class TagService : ITagService
{
    private static readonly Regex HexColorRegex = new(@"^#[0-9A-Fa-f]{6}$", RegexOptions.Compiled);
    private readonly ITagRepository _tagRepository;

    public TagService(ITagRepository tagRepository)
    {
        _tagRepository = tagRepository;
    }

    public async Task<List<Tag>> GetAllAsync()
    {
        return await _tagRepository.GetAllAsync();
    }

    public async Task<Tag?> GetByIdAsync(int id)
    {
        return await _tagRepository.GetByIdAsync(id);
    }

    public async Task<ServiceResult<Tag>> CreateAsync(string title, string hexColor)
    {
        var trimmedTitle = (title ?? string.Empty).Trim();
        var trimmedColor = (hexColor ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(trimmedTitle))
        {
            return ServiceResult<Tag>.Failure("Назва тегу не може бути порожньою.");
        }

        if (trimmedTitle.Length > 60)
        {
            return ServiceResult<Tag>.Failure("Назва тегу не може перевищувати 60 символів.");
        }

        if (!HexColorRegex.IsMatch(trimmedColor))
        {
            return ServiceResult<Tag>.Failure("Некоректний формат кольору. Використовуйте формат #RRGGBB.");
        }

        var existing = await _tagRepository.GetByTitleAsync(trimmedTitle);
        if (existing is not null)
        {
            return ServiceResult<Tag>.Failure($"Тег із назвою «{trimmedTitle}» вже існує.");
        }

        var tag = new Tag
        {
            Title = trimmedTitle,
            HexColor = trimmedColor.ToUpperInvariant(),
            CreatedAt = DateTime.UtcNow
        };

        await _tagRepository.AddAsync(tag);
        return ServiceResult<Tag>.Success(tag);
    }

    public async Task<ServiceResult<Tag>> UpdateAsync(int id, string title, string hexColor)
    {
        var existing = await _tagRepository.GetByIdAsync(id);
        if (existing is null)
        {
            return ServiceResult<Tag>.Failure("Тег не знайдено.");
        }

        var trimmedTitle = (title ?? string.Empty).Trim();
        var trimmedColor = (hexColor ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(trimmedTitle))
        {
            return ServiceResult<Tag>.Failure("Назва тегу не може бути порожньою.");
        }

        if (!HexColorRegex.IsMatch(trimmedColor))
        {
            return ServiceResult<Tag>.Failure("Некоректний формат кольору. Використовуйте формат #RRGGBB.");
        }

        var conflict = await _tagRepository.GetByTitleAsync(trimmedTitle);
        if (conflict is not null && conflict.Id != id)
        {
            return ServiceResult<Tag>.Failure($"Тег із назвою «{trimmedTitle}» вже використовується.");
        }

        existing.Title = trimmedTitle;
        existing.HexColor = trimmedColor.ToUpperInvariant();

        await _tagRepository.UpdateAsync(existing);
        return ServiceResult<Tag>.Success(existing);
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var existing = await _tagRepository.GetByIdAsync(id);
        if (existing is null)
        {
            return ServiceResult.Failure("Тег не знайдено.");
        }

        await _tagRepository.DeleteAsync(existing);
        return ServiceResult.Success();
    }
}
