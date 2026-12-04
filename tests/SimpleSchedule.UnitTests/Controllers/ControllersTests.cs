using Microsoft.AspNetCore.Mvc;
using Moq;
using SimpleSchedule.Web.Controllers;
using SimpleSchedule.Web.Models;
using SimpleSchedule.Web.Services;
using Xunit;

namespace SimpleSchedule.UnitTests.Controllers;

public class ControllersTests
{
    [Fact]
    public async Task ScheduleController_Index_ReturnsViewWithWeeklyScheduleModel()
    {
        // Arrange
        var slotServiceMock = new Mock<ISlotService>();
        var tagServiceMock = new Mock<ITagService>();
        var expectedVm = new ScheduleIndexViewModel { TotalSlotsCount = 4 };
        slotServiceMock.Setup(s => s.GetWeeklyScheduleAsync(null)).ReturnsAsync(expectedVm);

        var controller = new ScheduleController(slotServiceMock.Object, tagServiceMock.Object);

        // Act
        var actionResult = await controller.Index(null);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(actionResult);
        var model = Assert.IsType<ScheduleIndexViewModel>(viewResult.Model);
        Assert.Equal(4, model.TotalSlotsCount);
    }

    [Fact]
    public async Task ScheduleController_CreatePost_WhenServiceSucceeds_RedirectsToIndex()
    {
        // Arrange
        var slotServiceMock = new Mock<ISlotService>();
        var tagServiceMock = new Mock<ITagService>();
        var slot = new ScheduleSlot
        {
            Activity = "Кібербезпека",
            DayOfWeek = DayOfWeekType.Wednesday,
            StartTime = new TimeSpan(14, 15, 0),
            EndTime = new TimeSpan(15, 50, 0)
        };
        slotServiceMock
            .Setup(s => s.CreateAsync(slot))
            .ReturnsAsync(ServiceResult<ScheduleSlot>.Success(slot));

        var controller = new ScheduleController(slotServiceMock.Object, tagServiceMock.Object);

        // Act
        var result = await controller.Create(slot);

        // Assert
        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
    }

    [Fact]
    public async Task ScheduleController_CreatePost_WhenServiceFails_ReturnsViewWithModelError()
    {
        // Arrange
        var slotServiceMock = new Mock<ISlotService>();
        var tagServiceMock = new Mock<ITagService>();
        var slot = new ScheduleSlot
        {
            Activity = "Конфліктна пара",
            DayOfWeek = DayOfWeekType.Monday,
            StartTime = new TimeSpan(8, 30, 0),
            EndTime = new TimeSpan(10, 5, 0)
        };
        slotServiceMock
            .Setup(s => s.CreateAsync(slot))
            .ReturnsAsync(ServiceResult<ScheduleSlot>.Failure("Обраний часовий інтервал перетинається з іншим заняттям у цей день."));
        tagServiceMock.Setup(t => t.GetAllAsync()).ReturnsAsync(new List<Tag>());

        var controller = new ScheduleController(slotServiceMock.Object, tagServiceMock.Object);

        // Act
        var result = await controller.Create(slot);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.False(controller.ModelState.IsValid);
        Assert.Same(slot, viewResult.Model);
    }

    [Fact]
    public async Task ScheduleController_EditGet_WhenSlotNotFound_ReturnsNotFound()
    {
        // Arrange
        var slotServiceMock = new Mock<ISlotService>();
        var tagServiceMock = new Mock<ITagService>();
        slotServiceMock.Setup(s => s.GetByIdAsync(404)).ReturnsAsync((ScheduleSlot?)null);

        var controller = new ScheduleController(slotServiceMock.Object, tagServiceMock.Object);

        // Act
        var result = await controller.Edit(404);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task TagsController_CreatePost_WhenValid_RedirectsToIndex()
    {
        // Arrange
        var tagServiceMock = new Mock<ITagService>();
        var createdTag = new Tag { Id = 4, Title = "Модуль", HexColor = "#EC4899" };
        tagServiceMock
            .Setup(s => s.CreateAsync("Модуль", "#EC4899"))
            .ReturnsAsync(ServiceResult<Tag>.Success(createdTag));

        var controller = new TagsController(tagServiceMock.Object);

        // Act
        var result = await controller.Create(new Tag { Title = "Модуль", HexColor = "#EC4899" });

        // Assert
        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
    }

    [Fact]
    public async Task TagsController_CreatePost_WhenDuplicate_ReturnsViewWithModelError()
    {
        // Arrange
        var tagServiceMock = new Mock<ITagService>();
        tagServiceMock
            .Setup(s => s.CreateAsync("Лекція", "#3B82F6"))
            .ReturnsAsync(ServiceResult<Tag>.Failure("Тег із назвою «Лекція» вже існує."));

        var controller = new TagsController(tagServiceMock.Object);
        var model = new Tag { Title = "Лекція", HexColor = "#3B82F6" };

        // Act
        var result = await controller.Create(model);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.False(controller.ModelState.IsValid);
        Assert.Same(model, viewResult.Model);
    }
}
