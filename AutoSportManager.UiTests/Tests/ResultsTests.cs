using AutoSportManager.UiTests.Infrastructure;

namespace AutoSportManager.UiTests.Tests;

/// <summary>FR-7, FR-8: stage results and standings (UC-3).</summary>
public class ResultsTests : UiTestBase
{
    [Fact(Skip = "TODO")]
    public void TC10_UC3_EnterResults_PointsAndOrder()
    {
        // Arrange: a championship with 13 drivers P1–P13 and a stage without results.
        //          The seed does not have it: create it in the test through the UI
        //          (admin creates championship + stage; teams register and add drivers).
        // Act: logged in as the owner, "Enter results": P1–P11 Finished 1–11, P12 DNF,
        //      P13 DQ with reason "Reason A" -> Save.
        // Assert: points 25, 18, 15, 12, 10, 8, 6, 4, 2, 1, 0 for P1–P11; 0 for P12, P13;
        //         order P1…P11, P12 (DNF), P13 (DQ) with the reason.
    }

    [Fact(Skip = "TODO")]
    public void TC11a_PositionsWithGap_Rejected()
    {
        // Arrange: admin1; Stage A results form; positions 1, 2, 4.
        // Act: Save. Assert: error message; Stage A results unchanged.
    }

    [Fact(Skip = "TODO")]
    public void TC11b_DuplicatePositions_Rejected()
    {
        // positions 1, 1, 2 -> error; results unchanged.
    }

    [Fact(Skip = "TODO")]
    public void TC11c_DqWithoutReason_Rejected()
    {
        // DQ with an empty reason -> error; results unchanged.
        // Note: results-form.js clears the reason field when the status is not DQ.
    }

    [Fact(Skip = "TODO")]
    public void TC11d_DnfWithPosition_Rejected()
    {
        // DNF with position 3 -> error; results unchanged.
        // Note: results-form.js disables the position field for DNF in the browser,
        //       so this case needs the field enabled via JavaScript or a direct POST.
    }

    [Fact(Skip = "TODO")]
    public void TC12_ResaveResults_StandingsRecalculated()
    {
        // Act 1: open the standings of Championship A.
        // Assert: drivers C 43, D 33, A 25 (1 win), B 25 (0), E 24, F 0; teams Team B 100, Team A 50.
        // Act 2: admin1 changes Stage A: A DQ "Reason B", C 1, D 2, E 3, B 4 -> Save.
        // Act 3: open the standings again.
        // Assert: drivers C 50, D 36, B 27 and E 27, A 0, F 0; teams Team B 113, Team A 27.
    }
}
