using AutoSportManager.UnitTests.Helpers;
using AutoSportManager.Web.Data.Entities;
using AutoSportManager.Web.Domain;

namespace AutoSportManager.UnitTests.Domain;

public class StageResultsSorterTests
{
    [Fact]
    public void Sort_MixedStatuses_FinishedByPositionThenDnfThenDq()
    {
        var data = new TestPlanData();
        var dq = TestPlanData.NewResult(data.A, ResultStatus.DQ, null, "Reason B");
        var second = TestPlanData.NewResult(data.B, ResultStatus.Finished, 2);
        var dnf = TestPlanData.NewResult(data.C, ResultStatus.DNF, null);
        var first = TestPlanData.NewResult(data.D, ResultStatus.Finished, 1);

        var sorted = StageResultsSorter.Sort([dq, second, dnf, first]);

        Assert.Equal([first, second, dnf, dq], sorted);
    }

    [Fact]
    public void Sort_SeveralDnf_OrderedBySurname()
    {
        var data = new TestPlanData();
        var dnfE = TestPlanData.NewResult(data.E, ResultStatus.DNF, null);
        var dnfB = TestPlanData.NewResult(data.B, ResultStatus.DNF, null);

        var sorted = StageResultsSorter.Sort([dnfE, dnfB]);

        Assert.Equal([dnfB, dnfE], sorted);
    }

    [Fact]
    public void Sort_EmptyList_ReturnsEmpty()
    {
        var sorted = StageResultsSorter.Sort([]);

        Assert.Empty(sorted);
    }
}
