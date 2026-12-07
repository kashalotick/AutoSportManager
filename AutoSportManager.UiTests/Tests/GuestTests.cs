using AutoSportManager.UiTests.Infrastructure;

namespace AutoSportManager.UiTests.Tests;

/// <summary>FR-9, FR-10: viewing as a guest, search and filter.</summary>
public class GuestTests : UiTestBase
{
    [Fact(Skip = "TODO")]
    public void TC13_GuestViewsAllPages_NoEditButtons()
    {
        // Act: home -> Championship A (calendar) -> Stage B -> teams -> standings.
        // Assert: every page opens without login; in Stage B driver A is DNF;
        //         no edit buttons (add-stage, edit-stage, enter-results, ...).
    }

    [Theory(Skip = "TODO")]
    [InlineData("SURNAME C", null, new[] { "Name C Surname C" })]                                   // a)
    [InlineData(null, "Team A", new[] { "Name A Surname A", "Name B Surname B", "Name F Surname F" })] // b)
    [InlineData("zzz", null, new string[0])]                                                       // c) "Nothing found"
    public void TC13_SearchAndFilterDrivers(string? query, string? team, string[] expectedNames)
    {
        // Arrange: guest; drivers page of Championship A.
        // Act: type `query` and/or choose `team`; Search.
        // Assert: the driver names equal `expectedNames`; for an empty result "Nothing found" is shown.
    }
}
