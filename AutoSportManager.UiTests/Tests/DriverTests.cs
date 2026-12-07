using AutoSportManager.UiTests.Infrastructure;

namespace AutoSportManager.UiTests.Tests;

/// <summary>FR-5: drivers of a team (UC-2).</summary>
public class DriverTests : UiTestBase
{
    [Fact(Skip = "TODO")]
    public void TC07_UC2_AddEditDeleteDriver()
    {
        // Arrange: logged in as team_a, team profile.
        // Act 1: "Add driver": Name G, Surname G, Country A, 77 -> Save. Assert: driver in the list with number 77.
        // Act 2: edit the driver, number 999 -> Save.                   Assert: number 999.
        // Act 3: delete the driver.                                      Assert: the driver is gone.
    }

    [Theory(Skip = "TODO")]
    [InlineData("0")]    // a) out of range
    [InlineData("1000")] // b) out of range
    [InlineData("5")]    // c) taken by driver E (Team B)
    public void TC08_AddDriver_InvalidRaceNumber_ShowsError(string raceNumber)
    {
        // Arrange: logged in as team_a; "Add driver" with valid names and `raceNumber`.
        // Act: Save.
        // Assert: error-RaceNumber has a message; the team list is unchanged.
    }

    [Fact(Skip = "TODO")]
    public void TC08d_DeleteDriverWithResults_Refused()
    {
        // Arrange: logged in as team_a.
        // Act: delete driver A (has results).
        // Assert: flash error; driver A is still in the list.
    }
}
