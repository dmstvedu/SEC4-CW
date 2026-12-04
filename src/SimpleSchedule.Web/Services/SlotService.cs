using SimpleSchedule.Web.Models;
using SimpleSchedule.Web.Repositories;

namespace SimpleSchedule.Web.Services;

public class SlotService : ISlotService
{
    private readonly ISlotRepository _slotRepository;
    private readonly ITagRepository _tagRepository;

    public SlotService(ISlotRepository slotRepository, ITagRepository tagRepository)
    {
        _slotRepository = slotRepository;
        _tagRepository = tagRepository;
    }

    public async Task<ScheduleIndexViewModel> GetWeeklyScheduleAsync(int? tagId = null)
    {
        var tags = await _tagRepository.GetAllAsync();
        var slots = await _slotRepository.GetAllAsync(tagId);

        var days = new Dictionary<DayOfWeekType, List<ScheduleSlot>>();
        foreach (var day in DayOfWeekExtensions.AllDays)
        {
            days[day] = slots
                .Where(s => s.DayOfWeek == day)
                .OrderBy(s => s.StartTime)
                .ToList();
        }

        return new ScheduleIndexViewModel
        {
            Days = days,
            Tags = tags,
            SelectedTagId = tagId,
            TotalSlotsCount = slots.Count
        };
    }

    public async Task<ScheduleSlot?> GetByIdAsync(int id)
    {
        return await _slotRepository.GetByIdAsync(id);
    }

    public async Task<ServiceResult<ScheduleSlot>> CreateAsync(ScheduleSlot input)
    {
        var validationError = await ValidateSlotAsync(input, excludeSlotId: null);
        if (validationError is not null)
        {
            return ServiceResult<ScheduleSlot>.Failure(validationError);
        }

        var slot = new ScheduleSlot
        {
            Activity = input.Activity.Trim(),
            DayOfWeek = input.DayOfWeek,
            StartTime = input.StartTime,
            EndTime = input.EndTime,
            TagId = input.TagId,
            CreatedAt = DateTime.UtcNow
        };

        await _slotRepository.AddAsync(slot);
        return ServiceResult<ScheduleSlot>.Success(slot);
    }

    public async Task<ServiceResult<ScheduleSlot>> UpdateAsync(ScheduleSlot input)
    {
        var existing = await _slotRepository.GetByIdAsync(input.Id);
        if (existing is null)
        {
            return ServiceResult<ScheduleSlot>.Failure("Слот розкладу не знайдено.");
        }

        var validationError = await ValidateSlotAsync(input, excludeSlotId: input.Id);
        if (validationError is not null)
        {
            return ServiceResult<ScheduleSlot>.Failure(validationError);
        }

        existing.Activity = input.Activity.Trim();
        existing.DayOfWeek = input.DayOfWeek;
        existing.StartTime = input.StartTime;
        existing.EndTime = input.EndTime;
        existing.TagId = input.TagId;

        await _slotRepository.UpdateAsync(existing);
        return ServiceResult<ScheduleSlot>.Success(existing);
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var existing = await _slotRepository.GetByIdAsync(id);
        if (existing is null)
        {
            return ServiceResult.Failure("Слот розкладу не знайдено.");
        }

        await _slotRepository.DeleteAsync(existing);
        return ServiceResult.Success();
    }

    private async Task<string?> ValidateSlotAsync(ScheduleSlot input, int? excludeSlotId)
    {
        if (string.IsNullOrWhiteSpace(input.Activity))
        {
            return "Назва заняття не може бути порожньою.";
        }

        if (input.Activity.Trim().Length > 120)
        {
            return "Назва заняття не може перевищувати 120 символів.";
        }

        if (!input.DayOfWeek.IsValid())
        {
            return "Обрано некоректний день тижня.";
        }

        if (input.StartTime < TimeSpan.Zero ||
            input.EndTime > new TimeSpan(23, 59, 59) ||
            input.StartTime >= input.EndTime)
        {
            return "Час початку має бути меншим за час завершення в межах доби.";
        }

        if (input.TagId.HasValue)
        {
            var tag = await _tagRepository.GetByIdAsync(input.TagId.Value);
            if (tag is null)
            {
                return "Обрану категорію (тег) не знайдено.";
            }
        }

        var hasOverlap = await _slotRepository.HasOverlapAsync(
            input.DayOfWeek,
            input.StartTime,
            input.EndTime,
            excludeSlotId);

        if (hasOverlap)
        {
            return "Обраний часовий інтервал перетинається з іншим заняттям у цей день.";
        }

        return null;
    }
}
