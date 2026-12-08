using AutoSportManager.UiTests.Infrastructure;
using AutoSportManager.UiTests.Pages;

namespace AutoSportManager.UiTests.Tests;

public class ChampionshipTests : UiTestBase
{
    [Fact]
    public void TC05_UC1_CreateChampionshipAndStages_CalendarSortedByDate()
    {
        LogInAs(TestData.Admin1);
        var adminPanel = new AdminPage(Driver);

        var championship = adminPanel.CreateChampionship("Championship C");
        championship.AddStage().Submit("Stage 2", "Track 2", "20.02.2027", "90");
        championship.AddStage().Submit("Stage 1", "Track 1", "10.01.2027", "60");

        Assert.Equal("Championship C", championship.Name);
        Assert.Equal(["Stage 1", "Stage 2"], championship.StageNames);

        Open(AdminPage.Path);
        Assert.Contains("Championship C", adminPanel.ChampionshipNames);
    }

    [Theory]
    [InlineData("DurationMinutes", "9")]    // below 10
    [InlineData("DurationMinutes", "1441")] // above 1440
    [InlineData("Date", "31.02.2027")]      // no such date
    [InlineData("Name", "stage a")]         // taken, case-insensitive
    [InlineData("Date", "15.03.2027")]      // the date of Stage A
    public void TC06_AddStage_InvalidField_StageNotCreated(string field, string value)
    {
        var data = new Dictionary<string, string>
        {
            ["Name"] = "Stage C",
            ["Track"] = "Track C",
            ["Date"] = "01.05.2027",
            ["DurationMinutes"] = "90",
        };
        data[field] = value;

        LogInAs(TestData.Admin1);
        var championship = new AdminPage(Driver).OpenChampionship(TestData.ChampionshipA);
        var championshipPath = championship.CurrentPath;
        var form = championship.AddStage();

        form.Submit(data["Name"], data["Track"], data["Date"], data["DurationMinutes"]);

        Assert.Equal(StageFormPage.CreatePath, form.CurrentPath);
        Assert.NotEmpty(form.FieldError(field));

        Open(championshipPath);
        Assert.Equal([TestData.StageA, TestData.StageB], championship.StageNames);
    }
}
