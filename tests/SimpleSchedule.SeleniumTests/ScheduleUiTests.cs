using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace SimpleSchedule.SeleniumTests;

[Collection("Selenium UI Collection")]
public class ScheduleUiTests
{
    private readonly SeleniumFixture _fixture;
    private IWebDriver Driver => _fixture.Driver;

    public ScheduleUiTests(SeleniumFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public void T01_HomePage_LoadsSuccessfully_DisplaysWeeklyGridAndSeededSlots()
    {
        // Arrange & Act
        Driver.Navigate().GoToUrl($"{_fixture.BaseUrl}/");
        var wait = CreateWait();
        var heading = wait.Until(d => d.FindElement(By.Id("schedule-heading")));

        _fixture.SaveScreenshotIfConfigured("01_schedule_home.png");

        // Assert
        Assert.Contains("Тижневий розклад занять", heading.Text);
        var dayColumns = Driver.FindElements(By.CssSelector("[data-testid^='day-column-']"));
        Assert.Equal(7, dayColumns.Count);

        var slotCards = Driver.FindElements(By.CssSelector("[data-testid='slot-card']"));
        Assert.True(slotCards.Count >= 6, "Очікувалося щонайменше 6 початкових занять у розкладі.");
    }

    [Fact]
    public void T02_CreateTag_PositiveScenario_AddsNewTagToList()
    {
        // Arrange
        var uniqueTagTitle = $"Семінар-{Guid.NewGuid().ToString("N")[..5]}";
        Driver.Navigate().GoToUrl($"{_fixture.BaseUrl}/Tags/Create");
        var wait = CreateWait();

        // Act
        var titleInput = wait.Until(d => d.FindElement(By.Id("input-tag-title")));
        titleInput.Clear();
        titleInput.SendKeys(uniqueTagTitle);

        var colorInput = Driver.FindElement(By.Id("input-tag-color"));
        colorInput.Clear();
        colorInput.SendKeys("#8B5CF6");

        Driver.FindElement(By.Id("btn-submit-tag")).Click();

        // Assert
        wait.Until(d => d.Url.Contains("/Tags"));
        _fixture.SaveScreenshotIfConfigured("02_tags_list.png");

        var matchingRows = Driver.FindElements(By.CssSelector($"[data-tag-title='{uniqueTagTitle}']"));
        Assert.Single(matchingRows);
    }

    [Fact]
    public void T03_CreateTag_NegativeDuplicateTitle_DisplaysValidationAlert()
    {
        // Arrange: "Лекція" вже існує у початкових даних БД
        Driver.Navigate().GoToUrl($"{_fixture.BaseUrl}/Tags/Create");
        var wait = CreateWait();

        // Act
        var titleInput = wait.Until(d => d.FindElement(By.Id("input-tag-title")));
        titleInput.Clear();
        titleInput.SendKeys("Лекція");

        var colorInput = Driver.FindElement(By.Id("input-tag-color"));
        colorInput.Clear();
        colorInput.SendKeys("#EF4444");

        Driver.FindElement(By.Id("btn-submit-tag")).Click();

        // Assert
        var alert = wait.Until(d => d.FindElement(By.CssSelector("[data-testid='validation-alert']")));
        _fixture.SaveScreenshotIfConfigured("05_negative_duplicate_tag_error.png");
        Assert.Contains("вже існує", alert.Text);
    }

    [Fact]
    public void T04_CreateTag_NegativeInvalidHexColor_DisplaysFormatError()
    {
        // Arrange
        Driver.Navigate().GoToUrl($"{_fixture.BaseUrl}/Tags/Create");
        var wait = CreateWait();

        // Act
        var titleInput = wait.Until(d => d.FindElement(By.Id("input-tag-title")));
        titleInput.Clear();
        titleInput.SendKeys("ТестовийКолір");

        var colorInput = Driver.FindElement(By.Id("input-tag-color"));
        colorInput.Clear();
        colorInput.SendKeys("NOT_A_HEX");

        Driver.FindElement(By.Id("btn-submit-tag")).Click();

        // Assert
        var alert = wait.Until(d => d.FindElement(By.CssSelector("[data-testid='validation-alert']")));
        Assert.Contains("#RRGGBB", alert.Text);
    }

    [Fact]
    public void T05_CreateSlot_PositiveScenario_CreatesAndRendersSlotInSaturdayColumn()
    {
        // Arrange
        var activityName = $"Факультатив з DevOps {Guid.NewGuid().ToString("N")[..4]}";
        Driver.Navigate().GoToUrl($"{_fixture.BaseUrl}/Schedule/Create");
        var wait = CreateWait();

        // Act
        var activityInput = wait.Until(d => d.FindElement(By.Id("input-activity")));
        activityInput.Clear();
        activityInput.SendKeys(activityName);

        var daySelect = new SelectElement(Driver.FindElement(By.Id("select-day")));
        daySelect.SelectByValue("Saturday");

        var startInput = Driver.FindElement(By.Id("input-start-time"));
        startInput.Clear();
        startInput.SendKeys("11:00");

        var endInput = Driver.FindElement(By.Id("input-end-time"));
        endInput.Clear();
        endInput.SendKeys("12:35");

        _fixture.SaveScreenshotIfConfigured("03_create_slot_form.png");
        Driver.FindElement(By.Id("btn-submit-slot")).Click();

        // Assert
        wait.Until(d => d.FindElements(By.Id("schedule-grid")).Count > 0);
        var saturdayCol = Driver.FindElement(By.CssSelector("[data-testid='day-column-Saturday']"));
        Assert.Contains(activityName, saturdayCol.Text);
        Assert.Contains("11:00 – 12:35", saturdayCol.Text);
    }

    [Fact]
    public void T06_CreateSlot_NegativeInvalidTimeRange_DisplaysValidationError()
    {
        // Arrange
        Driver.Navigate().GoToUrl($"{_fixture.BaseUrl}/Schedule/Create");
        var wait = CreateWait();

        // Act
        var activityInput = wait.Until(d => d.FindElement(By.Id("input-activity")));
        activityInput.Clear();
        activityInput.SendKeys("Некоректний час заняття");

        var daySelect = new SelectElement(Driver.FindElement(By.Id("select-day")));
        daySelect.SelectByValue("Sunday");

        var startInput = Driver.FindElement(By.Id("input-start-time"));
        startInput.Clear();
        startInput.SendKeys("15:00");

        var endInput = Driver.FindElement(By.Id("input-end-time"));
        endInput.Clear();
        endInput.SendKeys("13:30");

        Driver.FindElement(By.Id("btn-submit-slot")).Click();

        // Assert
        var alert = wait.Until(d => d.FindElement(By.CssSelector("[data-testid='validation-alert']")));
        Assert.Contains("Час початку має бути меншим", alert.Text);
    }

    [Fact]
    public void T07_CreateSlot_NegativeOverlappingSlot_DisplaysScheduleConflictError()
    {
        // Arrange: Понеділок 08:30–10:05 вже зайнято лекцією у початкових даних
        Driver.Navigate().GoToUrl($"{_fixture.BaseUrl}/Schedule/Create");
        var wait = CreateWait();

        // Act
        var activityInput = wait.Until(d => d.FindElement(By.Id("input-activity")));
        activityInput.Clear();
        activityInput.SendKeys("Накладка у понеділок");

        var daySelect = new SelectElement(Driver.FindElement(By.Id("select-day")));
        daySelect.SelectByValue("Monday");

        var startInput = Driver.FindElement(By.Id("input-start-time"));
        startInput.Clear();
        startInput.SendKeys("09:00");

        var endInput = Driver.FindElement(By.Id("input-end-time"));
        endInput.Clear();
        endInput.SendKeys("10:00");

        Driver.FindElement(By.Id("btn-submit-slot")).Click();

        // Assert
        var alert = wait.Until(d => d.FindElement(By.CssSelector("[data-testid='validation-alert']")));
        _fixture.SaveScreenshotIfConfigured("04_negative_overlap_error.png");
        Assert.Contains("перетинається", alert.Text);
    }

    [Fact]
    public void T08_EditAndDeleteSlot_PositiveCrudLifecycle_UpdatesAndRemovesSlot()
    {
        // Arrange: створюємо окремий слот у неділю для редагування та видалення
        var initialTitle = $"Консультація ПЗ {Guid.NewGuid().ToString("N")[..4]}";
        var updatedTitle = $"{initialTitle} (Оновлено)";

        Driver.Navigate().GoToUrl($"{_fixture.BaseUrl}/Schedule/Create");
        var wait = CreateWait();

        wait.Until(d => d.FindElement(By.Id("input-activity"))).SendKeys(initialTitle);
        new SelectElement(Driver.FindElement(By.Id("select-day"))).SelectByValue("Sunday");

        var startInput = Driver.FindElement(By.Id("input-start-time"));
        startInput.Clear();
        startInput.SendKeys("16:00");

        var endInput = Driver.FindElement(By.Id("input-end-time"));
        endInput.Clear();
        endInput.SendKeys("17:20");

        Driver.FindElement(By.Id("btn-submit-slot")).Click();
        wait.Until(d => d.FindElements(By.Id("schedule-grid")).Count > 0);

        // Act 1: Редагування створеного заняття
        var card = Driver.FindElement(By.CssSelector($"[data-slot-activity='{initialTitle}']"));
        card.FindElement(By.CssSelector("[data-testid='edit-slot-btn']")).Click();

        var editActivityInput = wait.Until(d => d.FindElement(By.Id("input-activity")));
        editActivityInput.Clear();
        editActivityInput.SendKeys(updatedTitle);
        Driver.FindElement(By.Id("btn-submit-slot")).Click();

        // Assert 1: Перевірка оновленої назви
        wait.Until(d => d.FindElements(By.Id("schedule-grid")).Count > 0);
        var updatedCards = Driver.FindElements(By.CssSelector($"[data-slot-activity='{updatedTitle}']"));
        Assert.Single(updatedCards);

        // Act 2: Видалення заняття
        updatedCards[0].FindElement(By.CssSelector("[data-testid='delete-slot-btn']")).Click();

        // Assert 2: Заняття видалено з DOM
        wait.Until(d => d.FindElements(By.CssSelector($"[data-slot-activity='{updatedTitle}']")).Count == 0);
        Assert.Empty(Driver.FindElements(By.CssSelector($"[data-slot-activity='{updatedTitle}']")));
    }

    [Fact]
    public void T09_FilterScheduleByTag_DisplaysOnlyMatchingCategorySlots()
    {
        // Arrange
        Driver.Navigate().GoToUrl($"{_fixture.BaseUrl}/");
        var wait = CreateWait();

        // Act
        var lectureFilter = wait.Until(d => d.FindElement(By.CssSelector("[data-testid='filter-tag-Лекція']")));
        lectureFilter.Click();

        // Assert
        wait.Until(d => d.Url.Contains("tagId="));
        var visibleCards = Driver.FindElements(By.CssSelector("[data-testid='slot-card']"));
        Assert.NotEmpty(visibleCards);
        Assert.All(visibleCards, card => Assert.Contains("Лекція", card.Text));
    }

    private WebDriverWait CreateWait() => new(Driver, TimeSpan.FromSeconds(15));
}
