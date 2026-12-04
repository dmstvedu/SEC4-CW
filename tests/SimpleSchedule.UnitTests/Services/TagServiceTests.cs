using Moq;
using SimpleSchedule.Web.Models;
using SimpleSchedule.Web.Repositories;
using SimpleSchedule.Web.Services;
using Xunit;

namespace SimpleSchedule.UnitTests.Services;

public class TagServiceTests
{
    private readonly Mock<ITagRepository> _tagRepoMock;
    private readonly TagService _sut;

    public TagServiceTests()
    {
        _tagRepoMock = new Mock<ITagRepository>();
        _sut = new TagService(_tagRepoMock.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllTagsFromRepository()
    {
        // Arrange
        var expectedTags = new List<Tag>
        {
            new() { Id = 1, Title = "Лекція", HexColor = "#3B82F6" },
            new() { Id = 2, Title = "Практика", HexColor = "#10B981" }
        };
        _tagRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(expectedTags);

        // Act
        var result = await _sut.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("Лекція", result[0].Title);
        _tagRepoMock.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WithValidData_ReturnsSuccessAndPersistsNormalizedColor()
    {
        // Arrange
        _tagRepoMock.Setup(r => r.GetByTitleAsync("Семінар")).ReturnsAsync((Tag?)null);

        // Act
        var result = await _sut.CreateAsync("  Семінар  ", "#a855f7");

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Equal("Семінар", result.Data!.Title);
        Assert.Equal("#A855F7", result.Data.HexColor);
        _tagRepoMock.Verify(r => r.AddAsync(It.Is<Tag>(t => t.Title == "Семінар" && t.HexColor == "#A855F7")), Times.Once);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateAsync_WithEmptyTitle_ReturnsFailure(string invalidTitle)
    {
        // Arrange & Act
        var result = await _sut.CreateAsync(invalidTitle, "#3B82F6");

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("порожньою", result.ErrorMessage);
        _tagRepoMock.Verify(r => r.AddAsync(It.IsAny<Tag>()), Times.Never);
    }

    [Theory]
    [InlineData("blue")]
    [InlineData("#12345")]
    [InlineData("3B82F6")]
    [InlineData("#GGGGGG")]
    public async Task CreateAsync_WithInvalidHexColor_ReturnsFailure(string invalidColor)
    {
        // Arrange & Act
        var result = await _sut.CreateAsync("Факультатив", invalidColor);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("#RRGGBB", result.ErrorMessage);
        _tagRepoMock.Verify(r => r.AddAsync(It.IsAny<Tag>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WhenDuplicateTitleExists_ReturnsFailure()
    {
        // Arrange
        var existingTag = new Tag { Id = 1, Title = "Лекція", HexColor = "#3B82F6" };
        _tagRepoMock.Setup(r => r.GetByTitleAsync("Лекція")).ReturnsAsync(existingTag);

        // Act
        var result = await _sut.CreateAsync("Лекція", "#EF4444");

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("вже існує", result.ErrorMessage);
        _tagRepoMock.Verify(r => r.AddAsync(It.IsAny<Tag>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WithValidChanges_UpdatesTagSuccessfully()
    {
        // Arrange
        var existingTag = new Tag { Id = 5, Title = "Лабораторна", HexColor = "#F59E0B" };
        _tagRepoMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(existingTag);
        _tagRepoMock.Setup(r => r.GetByTitleAsync("Лабораторна робота")).ReturnsAsync((Tag?)null);

        // Act
        var result = await _sut.UpdateAsync(5, "Лабораторна робота", "#10b981");

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("Лабораторна робота", existingTag.Title);
        Assert.Equal("#10B981", existingTag.HexColor);
        _tagRepoMock.Verify(r => r.UpdateAsync(existingTag), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenTagNotFound_ReturnsFailure()
    {
        // Arrange
        _tagRepoMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Tag?)null);

        // Act
        var result = await _sut.UpdateAsync(999, "Нова назва", "#3B82F6");

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Тег не знайдено.", result.ErrorMessage);
        _tagRepoMock.Verify(r => r.UpdateAsync(It.IsAny<Tag>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WhenTitleConflictsWithAnotherTag_ReturnsFailure()
    {
        // Arrange
        var currentTag = new Tag { Id = 2, Title = "Практика", HexColor = "#10B981" };
        var otherTag = new Tag { Id = 1, Title = "Лекція", HexColor = "#3B82F6" };
        _tagRepoMock.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(currentTag);
        _tagRepoMock.Setup(r => r.GetByTitleAsync("Лекція")).ReturnsAsync(otherTag);

        // Act
        var result = await _sut.UpdateAsync(2, "Лекція", "#10B981");

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("вже використовується", result.ErrorMessage);
        _tagRepoMock.Verify(r => r.UpdateAsync(It.IsAny<Tag>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_WhenTagExists_DeletesAndReturnsSuccess()
    {
        // Arrange
        var existingTag = new Tag { Id = 3, Title = "Консультація", HexColor = "#6366F1" };
        _tagRepoMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(existingTag);

        // Act
        var result = await _sut.DeleteAsync(3);

        // Assert
        Assert.True(result.IsSuccess);
        _tagRepoMock.Verify(r => r.DeleteAsync(existingTag), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenTagNotFound_ReturnsFailure()
    {
        // Arrange
        _tagRepoMock.Setup(r => r.GetByIdAsync(404)).ReturnsAsync((Tag?)null);

        // Act
        var result = await _sut.DeleteAsync(404);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Тег не знайдено.", result.ErrorMessage);
        _tagRepoMock.Verify(r => r.DeleteAsync(It.IsAny<Tag>()), Times.Never);
    }
}
