using AutoSportManager.UiTests.Infrastructure;

namespace AutoSportManager.UiTests.Tests;

/// <summary>
/// FR-5, NFR-3: changing someone else's data and access without login.
/// A browser cannot send an arbitrary POST by clicking, so these tests open a page with a form
/// (to get the antiforgery token and the auth cookie) and send the POST with fetch() through
/// ((IJavaScriptExecutor)Driver).ExecuteAsyncScript(...), then check the response status.
/// </summary>
public class SecurityTests : UiTestBase
{
    [Fact(Skip = "TODO")]
    public void TC09a_TeamEditsOtherTeamsDriver_Forbidden()
    {
        // Arrange: logged in as team_a; open the edit form of its own driver (to take the token).
        // Act: POST /Team/EditDriver/{id of driver C} with valid fields and the token.
        // Assert: status 403; driver C is unchanged on the drivers page.
    }

    [Fact(Skip = "TODO")]
    public void TC09b_OtherAdminSavesResults_Forbidden()
    {
        // Arrange: logged in as admin2 (owner of Championship B only).
        // Act: POST /Stages/Results/{id of Stage A}.
        // Assert: status 403; Stage A results are unchanged.
    }

    [Fact(Skip = "TODO")]
    public void TC09c_GuestCreatesStage_RedirectedToLogin()
    {
        // Arrange: guest.
        // Act: POST /Stages/Create for Championship A.
        // Assert: redirected to the login page; the calendar is unchanged.
    }
}
