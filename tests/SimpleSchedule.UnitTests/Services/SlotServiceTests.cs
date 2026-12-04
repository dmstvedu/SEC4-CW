using Moq;
using SimpleSchedule.Web.Models;
using SimpleSchedule.Web.Repositories;
using SimpleSchedule.Web.Services;
using Xunit;

namespace SimpleSchedule.UnitTests.Services;

public class SlotServiceTests
{
    private readonly Mock<ISlotRepository> _slotRepoMock;
    private readonly Mock<ITagRepository> _tagRepoMock;
    private readonly SlotService _sut;

    public SlotServiceTests()
    {
        _slotRepoMock = new Mock<ISlotRepository>();
        _tagRepoMock = new Mock<ITagRepository>();
        _sut = new SlotService(_slotRepoMock.Object, _tagRepoMock.Object);
    }

    [Fact]
    public async Task GetWeeklyScheduleAsync_GroupsByAllSevenDaysAndOrdersByStartTime()
    {
        // Arrange
        var slots = new List<ScheduleSlot>
        {
            new()
            {
                Id = 1,
                Activity = "Друга пара",
                DayOfWeek = DayOfWeekType.Monday,
                StartTime = new TimeSpan(10, 25, 0),
                EndTime = new TimeSpan(12, 0, 0)
            },
            new()
            {
                Id = 2,
                Activity = "Перша пара",
                DayOfWeek = DayOfWeekType.Monday,
                StartTime = new TimeSpan(8, 30, 0),
                EndTime = new TimeSpan(10, 5, 0)
            }
        };
        _tagRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Tag>());
        _slotRepoMock.Setup(r => r.GetAllAsync(null)).ReturnsAsync(slots);

        // Act
        var schedule = await _sut.GetWeeklyScheduleAsync();

        // Assert
        Assert.Equal(7, schedule.Days.Count);
        Assert.Equal(2, schedule.TotalSlotsCount);
        Assert.Equal("Перша пара", schedule.Days[DayOfWeekType.Monday][0].Activity);
        Assert.Equal("Друга пара", schedule.Days[DayOfWeekType.Monday][1].Activity);
        Assert.Empty(schedule.Days[DayOfWeekType.Sunday]);
    }

    [Fact]
    public async Task CreateAsync_WithValidSlot_ReturnsSuccessAndAddsSlot()
    {
        // Arrange
        var input = new ScheduleSlot
        {
            Activity = "Алгоритми і структури даних",
            DayOfWeek = DayOfWeekType.Tuesday,
            StartTime = new TimeSpan(8, 30, 0),
            EndTime = new TimeSpan(10, 5, 0),
            TagId = 1
        };
        _tagRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Tag { Id = 1, Title = "Лекція" });
        _slotRepoMock
            .Setup(r => r.HasOverlapAsync(DayOfWeekType.Tuesday, input.StartTime, input.EndTime, null))
            .ReturnsAsync(false);

        // Act
        var result = await _sut.CreateAsync(input);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("Алгоритми і структури даних", result.Data!.Activity);
        _slotRepoMock.Verify(r => r.AddAsync(It.IsAny<ScheduleSlot>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WithEmptyActivity_ReturnsFailure()
    {
        // Arrange
        var input = new ScheduleSlot
        {
            Activity = "   ",
            DayOfWeek = DayOfWeekType.Monday,
            StartTime = new TimeSpan(8, 30, 0),
            EndTime = new TimeSpan(10, 5, 0)
        };

        // Act
        var result = await _sut.CreateAsync(input);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("порожньою", result.ErrorMessage);
        _slotRepoMock.Verify(r => r.AddAsync(It.IsAny<ScheduleSlot>()), Times.Never);
    }

    [Theory]
    [InlineData(10, 0, 10, 0)]
    [InlineData(14, 0, 12, 30)]
    public async Task CreateAsync_WhenStartTimeGreaterOrEqualEndTime_ReturnsFailure(
        int startHour, int startMin, int endHour, int endMin)
    {
        // Arrange
        var input = new ScheduleSlot
        {
            Activity = "Математичний аналіз",
            DayOfWeek = DayOfWeekType.Wednesday,
            StartTime = new TimeSpan(startHour, startMin, 0),
            EndTime = new TimeSpan(endHour, endMin, 0)
        };

        // Act
        var result = await _sut.CreateAsync(input);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Час початку має бути меншим", result.ErrorMessage);
        _slotRepoMock.Verify(r => r.AddAsync(It.IsAny<ScheduleSlot>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WhenNonExistentTagIdSpecified_ReturnsFailure()
    {
        // Arrange
        var input = new ScheduleSlot
        {
            Activity = "Фізика",
            DayOfWeek = DayOfWeekType.Thursday,
            StartTime = new TimeSpan(8, 30, 0),
            EndTime = new TimeSpan(10, 5, 0),
            TagId = 99
        };
        _tagRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Tag?)null);

        // Act
        var result = await _sut.CreateAsync(input);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("не знайдено", result.ErrorMessage);
        _slotRepoMock.Verify(r => r.AddAsync(It.IsAny<ScheduleSlot>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WhenTimeOverlapsWithExistingSlot_ReturnsFailure()
    {
        // Arrange
        var input = new ScheduleSlot
        {
            Activity = "Дублююча пара",
            DayOfWeek = DayOfWeekType.Monday,
            StartTime = new TimeSpan(9, 0, 0),
            EndTime = new TimeSpan(10, 30, 0)
        };
        _slotRepoMock
            .Setup(r => r.HasOverlapAsync(DayOfWeekType.Monday, input.StartTime, input.EndTime, null))
            .ReturnsAsync(true);

        // Act
        var result = await _sut.CreateAsync(input);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("перетинається", result.ErrorMessage);
        _slotRepoMock.Verify(r => r.AddAsync(It.IsAny<ScheduleSlot>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WithValidChanges_ExcludesSelfFromOverlapAndUpdates()
    {
        // Arrange
        var existing = new ScheduleSlot
        {
            Id = 10,
            Activity = "Стара назва",
            DayOfWeek = DayOfWeekType.Friday,
            StartTime = new TimeSpan(8, 30, 0),
            EndTime = new TimeSpan(10, 5, 0)
        };
        var updatedInput = new ScheduleSlot
        {
            Id = 10,
            Activity = "Оновлена назва дисципліни",
            DayOfWeek = DayOfWeekType.Friday,
            StartTime = new TimeSpan(8, 30, 0),
            EndTime = new TimeSpan(10, 15, 0)
        };
        _slotRepoMock.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(existing);
        _slotRepoMock
            .Setup(r => r.HasOverlapAsync(DayOfWeekType.Friday, updatedInput.StartTime, updatedInput.EndTime, 10))
            .ReturnsAsync(false);

        // Act
        var result = await _sut.UpdateAsync(updatedInput);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("Оновлена назва дисципліни", existing.Activity);
        _slotRepoMock.Verify(r => r.UpdateAsync(existing), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenSlotDoesNotExist_ReturnsFailure()
    {
        // Arrange
        _slotRepoMock.Setup(r => r.GetByIdAsync(77)).ReturnsAsync((ScheduleSlot?)null);
        var input = new ScheduleSlot
        {
            Id = 77,
            Activity = "Неіснуюче заняття",
            DayOfWeek = DayOfWeekType.Monday,
            StartTime = new TimeSpan(8, 30, 0),
            EndTime = new TimeSpan(10, 5, 0)
        };

        // Act
        var result = await _sut.UpdateAsync(input);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Слот розкладу не знайдено.", result.ErrorMessage);
    }

    [Fact]
    public async Task DeleteAsync_WhenSlotExists_DeletesAndReturnsSuccess()
    {
        // Arrange
        var existing = new ScheduleSlot { Id = 12, Activity = "Вибіркова дисципліна" };
        _slotRepoMock.Setup(r => r.GetByIdAsync(12)).ReturnsAsync(existing);

        // Act
        var result = await _sut.DeleteAsync(12);

        // Assert
        Assert.True(result.IsSuccess);
        _slotRepoMock.Verify(r => r.DeleteAsync(existing), Times.Once);
    }
}
