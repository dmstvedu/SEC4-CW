using Microsoft.AspNetCore.Mvc;
using SimpleSchedule.Web.Models;
using SimpleSchedule.Web.Services;

namespace SimpleSchedule.Web.Controllers;

public class ScheduleController : Controller
{
    private readonly ISlotService _slotService;
    private readonly ITagService _tagService;

    public ScheduleController(ISlotService slotService, ITagService tagService)
    {
        _slotService = slotService;
        _tagService = tagService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int? tagId = null)
    {
        var viewModel = await _slotService.GetWeeklyScheduleAsync(tagId);
        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Create(DayOfWeekType day = DayOfWeekType.Monday)
    {
        ViewBag.Tags = await _tagService.GetAllAsync();
        var model = new ScheduleSlot
        {
            DayOfWeek = day.IsValid() ? day : DayOfWeekType.Monday,
            StartTime = new TimeSpan(8, 30, 0),
            EndTime = new TimeSpan(10, 5, 0)
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ScheduleSlot model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Tags = await _tagService.GetAllAsync();
            return View(model);
        }

        var result = await _slotService.CreateAsync(model);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Помилка створення заняття.");
            ViewBag.Tags = await _tagService.GetAllAsync();
            return View(model);
        }

        if (TempData is not null)
        {
            TempData["SuccessMessage"] = "Заняття успішно додано до розкладу.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var slot = await _slotService.GetByIdAsync(id);
        if (slot is null)
        {
            return NotFound();
        }

        ViewBag.Tags = await _tagService.GetAllAsync();
        return View(slot);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ScheduleSlot model)
    {
        model.Id = id;

        if (!ModelState.IsValid)
        {
            ViewBag.Tags = await _tagService.GetAllAsync();
            return View(model);
        }

        var result = await _slotService.UpdateAsync(model);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Помилка оновлення заняття.");
            ViewBag.Tags = await _tagService.GetAllAsync();
            return View(model);
        }

        if (TempData is not null)
        {
            TempData["SuccessMessage"] = "Заняття успішно оновлено.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _slotService.DeleteAsync(id);
        if (!result.IsSuccess && TempData is not null)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
        }
        else if (TempData is not null)
        {
            TempData["SuccessMessage"] = "Заняття видалено з розкладу.";
        }

        return RedirectToAction(nameof(Index));
    }
}
