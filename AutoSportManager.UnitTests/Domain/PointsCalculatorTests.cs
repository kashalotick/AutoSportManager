using AutoSportManager.Web.Data.Entities;
using AutoSportManager.Web.Domain;

namespace AutoSportManager.UnitTests.Domain;

public class PointsCalculatorTests
{
    [Theory]
    [InlineData(1, 25)]
    [InlineData(2, 18)]
    [InlineData(3, 15)]
    [InlineData(4, 12)]
    [InlineData(5, 10)]
    [InlineData(6, 8)]
    [InlineData(7, 6)]
    [InlineData(8, 4)]
    [InlineData(9, 2)]
    [InlineData(10, 1)]
    public void For_FinishedInTopTen_ReturnsPointsFromTable(int position, int expected)
    {
        var points = PointsCalculator.For(ResultStatus.Finished, position);
        Assert.Equal(expected, points);
    }

    [Theory]
    [InlineData(11)]
    [InlineData(20)]
    public void For_FinishedBelowTenth_ReturnsZero(int position)
    {
        var points = PointsCalculator.For(ResultStatus.Finished, position);
        Assert.Equal(0, points);
    }

    [Theory]
    [InlineData(ResultStatus.DNF)]
    [InlineData(ResultStatus.DQ)]
    public void For_NotFinished_ReturnsZero(ResultStatus status)
    {
        var points = PointsCalculator.For(status, null);
        Assert.Equal(0, points);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void For_PositionBelowOne_Throws(int position)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => PointsCalculator.For(ResultStatus.Finished, position));
    }
}
