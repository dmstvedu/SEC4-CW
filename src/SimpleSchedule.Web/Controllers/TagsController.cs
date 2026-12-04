using Microsoft.AspNetCore.Mvc;
using SimpleSchedule.Web.Models;
using SimpleSchedule.Web.Services;

namespace SimpleSchedule.Web.Controllers;

public class TagsController : Controller
{
    private readonly ITagService _tagService;

    public TagsController(ITagService tagService)
    {
        _tagService = tagService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var tags = await _tagService.GetAllAsync();
        return View(tags);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Tag { HexColor = "#3B82F6" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Tag model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _tagService.CreateAsync(model.Title, model.HexColor);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Помилка створення тегу.");
            return View(model);
        }

        if (TempData is not null)
        {
            TempData["SuccessMessage"] = $"Тег «{result.Data?.Title}» успішно створено.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var tag = await _tagService.GetByIdAsync(id);
        if (tag is null)
        {
            return NotFound();
        }

        return View(tag);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Tag model)
    {
        model.Id = id;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _tagService.UpdateAsync(id, model.Title, model.HexColor);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Помилка оновлення тегу.");
            return View(model);
        }

        if (TempData is not null)
        {
            TempData["SuccessMessage"] = "Тег успішно оновлено.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _tagService.DeleteAsync(id);
        if (!result.IsSuccess && TempData is not null)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
        }
        else if (TempData is not null)
        {
            TempData["SuccessMessage"] = "Тег видалено.";
        }

        return RedirectToAction(nameof(Index));
    }
}
