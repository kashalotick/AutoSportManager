using AutoSportManager.UiTests.Infrastructure;

namespace AutoSportManager.UiTests.Tests;

/// <summary>FR-4, FR-6: championships and stages (UC-1).</summary>
public class ChampionshipTests : UiTestBase
{
    [Fact(Skip = "TODO")]
    public void TC05_UC1_CreateChampionshipAndStages_CalendarSortedByDate()
    {
        // Arrange: logged in as admin1, admin panel.
        // Act: "Create championship" -> "Championship C" -> Create;
        //      "Add stage": Stage 2, Track 2, 20.02.2027, 90 -> Create;
        //      "Add stage": Stage 1, Track 1, 10.01.2027, 60 -> Create.
        // Assert: "Championship C" is in the admin panel;
        //         the calendar lists "Stage 1", then "Stage 2".
    }

    [Theory(Skip = "TODO")]
    [InlineData("DurationMinutes", "9")]   // a)
    [InlineData("DurationMinutes", "1441")]// b)
    [InlineData("Date", "31.02.2027")]     // c) no such date
    [InlineData("Name", "stage a")]        // d) taken, case-insensitive
    [InlineData("Date", "15.03.2027")]     // e) the date of Stage A
    public void TC06_AddStage_InvalidField_StageNotCreated(string field, string value)
    {
        // Arrange: logged in as admin1; open "Add stage" for Championship A;
        //          valid data with one field replaced by `value`.
        // Act: Create.
        // Assert: still on the form; error-{field} has a message;
        //         the Championship A calendar still has only Stage A and Stage B.
    }
}
