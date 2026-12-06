using AutoSportManager.Web.Data.Entities;
using AutoSportManager.Web.Domain;

namespace AutoSportManager.UnitTests.Domain;

// Helpers for building entries: Finished(1, 1) = driver 1 finished first, etc.
public class ResultsValidatorTests
{
    private static readonly IReadOnlySet<int> Drivers = new HashSet<int> { 1, 2, 3, 4, 5 };

    private static ResultEntry Finished(int driverId, int? position) => new(driverId, ResultStatus.Finished, position, null);
    private static ResultEntry Dnf(int driverId) => new(driverId, ResultStatus.DNF, null, null);
    private static ResultEntry Dq(int driverId, string? reason) => new(driverId, ResultStatus.DQ, null, reason);

    [Fact(Skip = "TODO")]
    public void Validate_FinishedDnfAndDq_NoErrors()
    {
        // TODO: Finished(1,1), Finished(2,2), Dnf(3), Dq(4, "Reason A") -> empty errors
    }

    [Fact(Skip = "TODO")]
    public void Validate_EmptyList_NoErrors()
    {
        // TODO: decide: is saving zero results allowed? (SRS does not forbid it)
    }

    [Fact(Skip = "TODO")]
    public void Validate_PositionsWithGap_ReturnsError()
    {
        // TODO: positions 1, 2, 4  (TC-11 a)
    }

    [Fact(Skip = "TODO")]
    public void Validate_DuplicatePositions_ReturnsError()
    {
        // TODO: positions 1, 1, 2  (TC-11 b)
    }

    [Fact(Skip = "TODO")]
    public void Validate_PositionsNotStartingFromOne_ReturnsError()
    {
        // TODO: positions 2, 3
    }

    [Fact(Skip = "TODO")]
    public void Validate_FinishedWithoutPosition_ReturnsError()
    {
        // TODO
    }

    [Fact(Skip = "TODO")]
    public void Validate_DnfWithPosition_ReturnsError()
    {
        // TODO: (TC-11 d)
    }

    [Theory(Skip = "TODO")]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_DqWithoutReason_ReturnsError(string? reason)
    {
        // TODO: (TC-11 c)
    }

    [Fact(Skip = "TODO")]
    public void Validate_DqReasonOf200Chars_NoErrors()
    {
        // TODO: new string('x', 200)
    }

    [Fact(Skip = "TODO")]
    public void Validate_DqReasonOf201Chars_ReturnsError()
    {
        // TODO
    }

    [Fact(Skip = "TODO")]
    public void Validate_ReasonForFinishedDriver_ReturnsError()
    {
        // TODO
    }

    [Fact(Skip = "TODO")]
    public void Validate_SameDriverTwice_ReturnsError()
    {
        // TODO
    }

    [Fact(Skip = "TODO")]
    public void Validate_DriverFromAnotherChampionship_ReturnsError()
    {
        // TODO: driver id 99 is not in Drivers
    }
}
