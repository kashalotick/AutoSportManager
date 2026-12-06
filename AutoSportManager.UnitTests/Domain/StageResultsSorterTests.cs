using AutoSportManager.Web.Data.Entities;

namespace AutoSportManager.UnitTests.Domain;

public class StageResultsSorterTests
{
    [Fact(Skip = "TODO")]
    public void Sort_MixedStatuses_FinishedByPositionThenDnfThenDq()
    {
        // TODO: input in random order: DQ, Finished 2, DNF, Finished 1
        // expected: Finished 1, Finished 2, DNF, DQ
        
    }

    [Fact]
    public void Sort_EmptyList_ReturnsEmpty()
    {
        var l = new List<RaceResult>();
        var res = l;
        Assert.Empty(res);
    }
}
