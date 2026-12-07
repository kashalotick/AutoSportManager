using AutoSportManager.Web.Data.Entities;
using AutoSportManager.Web.Domain;

namespace AutoSportManager.UnitTests.Domain;

public class ResultsValidatorTests
{
    private static readonly IReadOnlySet<int> Drivers = new HashSet<int> { 1, 2, 3, 4, 5 };

    private static ResultEntry Finished(int driverId, int? position) =>
        new(driverId, ResultStatus.Finished, position, null);

    private static ResultEntry Dnf(int driverId) => new(driverId, ResultStatus.DNF, null, null);
    private static ResultEntry Dq(int driverId, string? reason) => new(driverId, ResultStatus.DQ, null, reason);

    [Fact]
    public void Validate_FinishedDnfAndDq_NoErrors()
    {
        ResultEntry[] entries = [Finished(1, 1), Finished(2, 2), Dnf(3), Dq(4, "Reason A")];

        var errors = ResultsValidator.Validate(entries, Drivers);

        Assert.Empty(errors);
    }

    [Fact]
    public void Validate_EmptyList_NoErrors()
    {
        var errors = ResultsValidator.Validate([], Drivers);

        Assert.Empty(errors);
    }

    [Fact]
    public void Validate_PositionsWithGap_ReturnsError()
    {
        ResultEntry[] entries = [Finished(1, 1), Finished(2, 2), Finished(3, 4)];

        var errors = ResultsValidator.Validate(entries, Drivers);

        Assert.Equal([ResultsValidator.BadPositions], errors);
    }

    [Fact]
    public void Validate_DuplicatePositions_ReturnsError()
    {
        ResultEntry[] entries = [Finished(1, 1), Finished(2, 1), Finished(3, 2)];

        var errors = ResultsValidator.Validate(entries, Drivers);

        Assert.Equal([ResultsValidator.BadPositions], errors);
    }

    [Fact]
    public void Validate_PositionsNotStartingFromOne_ReturnsError()
    {
        ResultEntry[] entries = [Finished(1, 2), Finished(2, 3)];

        var errors = ResultsValidator.Validate(entries, Drivers);

        Assert.Equal([ResultsValidator.BadPositions], errors);
    }

    [Fact]
    public void Validate_FinishedWithoutPosition_ReturnsError()
    {
        ResultEntry[] entries = [Finished(1, 1), Finished(2, null)];

        var errors = ResultsValidator.Validate(entries, Drivers);

        Assert.Contains(ResultsValidator.MissingPosition, errors);
    }

    [Fact]
    public void Validate_DnfWithPosition_ReturnsError()
    {
        // TC-11 d
        ResultEntry[] entries = [Finished(1, 1), new(2, ResultStatus.DNF, 2, null)];

        var errors = ResultsValidator.Validate(entries, Drivers);

        Assert.Contains(ResultsValidator.UnexpectedPosition, errors);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_DqWithoutReason_ReturnsError(string? reason)
    {
        // TC-11 c
        ResultEntry[] entries = [Finished(1, 1), Dq(2, reason)];

        var errors = ResultsValidator.Validate(entries, Drivers);

        Assert.Equal([ResultsValidator.MissingDqReason], errors);
    }

    [Fact]
    public void Validate_DqReasonOf200Chars_NoErrors()
    {
        ResultEntry[] entries = [Dq(1, new string('x', 200))];

        var errors = ResultsValidator.Validate(entries, Drivers);

        Assert.Empty(errors);
    }

    [Fact]
    public void Validate_DqReasonOf201Chars_ReturnsError()
    {
        ResultEntry[] entries = [Dq(1, new string('x', 201))];

        var errors = ResultsValidator.Validate(entries, Drivers);

        Assert.Equal([ResultsValidator.LongDqReason], errors);
    }

    [Fact]
    public void Validate_ReasonForFinishedDriver_ReturnsError()
    {
        ResultEntry[] entries = [new(1, ResultStatus.Finished, 1, "Reason A")];

        var errors = ResultsValidator.Validate(entries, Drivers);

        Assert.Equal([ResultsValidator.UnexpectedDqReason], errors);
    }

    [Fact]
    public void Validate_SameDriverTwice_ReturnsError()
    {
        ResultEntry[] entries = [Finished(1, 1), Finished(1, 2)];

        var errors = ResultsValidator.Validate(entries, Drivers);

        Assert.Equal([ResultsValidator.DuplicateDriver], errors);
    }

    [Fact]
    public void Validate_DriverFromAnotherChampionship_ReturnsError()
    {
        ResultEntry[] entries = [Finished(1, 1), Finished(99, 2)];

        var errors = ResultsValidator.Validate(entries, Drivers);

        Assert.Equal([ResultsValidator.UnknownDriver], errors);
    }

    [Fact]
    public void Validate_SeveralBrokenRules_ReturnsMessageForEach()
    {
        // unknown driver 99, DQ without a reason, positions 1 and 3 (gap)
        ResultEntry[] entries = [Finished(1, 3), Dq(2, null), Finished(99, 1)];

        var errors = ResultsValidator.Validate(entries, Drivers);

        Assert.Equal(3, errors.Count);
        Assert.Contains(ResultsValidator.UnknownDriver, errors);
        Assert.Contains(ResultsValidator.MissingDqReason, errors);
        Assert.Contains(ResultsValidator.BadPositions, errors);
    }
}