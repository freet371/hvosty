using Hvosty;
using Xunit;

namespace Hvosty.Tests;

public class SchedulerAndBinTests
{
    [Theory]
    [InlineData(17, 59, false)]
    [InlineData(18, 0, true)]
    [InlineData(19, 30, true)] // пропущенное время — ПК был выключен в 18:00
    [InlineData(23, 59, true)]
    [InlineData(0, 30, false)] // после полуночи вчерашний обзор не показываем
    public void ShouldShowNow_MatchesDailyReviewWindow(int hour, int minute, bool expected)
    {
        var scheduler = new Scheduler("18:00");
        var now = new DateTime(2026, 12, 16, hour, minute, 0, DateTimeKind.Local);

        Assert.Equal(expected, scheduler.ShouldShowNow(now, lastShownLocalDate: null));
    }

    [Fact]
    public void ShouldShowNow_AlreadyShownToday_ReturnsFalse()
    {
        var scheduler = new Scheduler("18:00");
        var today = new DateTime(2026, 12, 16, 19, 0, 0, DateTimeKind.Local);

        Assert.False(scheduler.ShouldShowNow(today, today.Date));
    }

    [Fact]
    public void NextReviewUtc_BeforeReviewTime_SchedulesToday()
    {
        var scheduler = new Scheduler("18:00");
        var nowLocal = new DateTime(2026, 12, 16, 14, 0, 0, DateTimeKind.Local);

        var nextUtc = scheduler.NextReviewUtc(nowLocal);

        Assert.Equal(new DateTime(2026, 12, 16, 18, 0, 0, DateTimeKind.Local).ToUniversalTime(), nextUtc);
    }

    [Fact]
    public void NextReviewUtc_AfterReviewTime_SchedulesTomorrow()
    {
        var scheduler = new Scheduler("18:00");
        var nowLocal = new DateTime(2026, 12, 16, 18, 5, 0, DateTimeKind.Local);

        var nextUtc = scheduler.NextReviewUtc(nowLocal);

        Assert.Equal(new DateTime(2026, 12, 17, 18, 0, 0, DateTimeKind.Local).ToUniversalTime(), nextUtc);
    }

    [Fact]
    public void RecycleBin_Send_MissingFile_ReturnsFalse()
    {
        var missing = Path.Combine(Path.GetTempPath(), $"hvosty-missing-{Guid.NewGuid():N}.tmp");

        Assert.False(RecycleBin.Send(missing));
    }

    [Fact]
    public void RecycleBin_Send_RealTempFile_MovesOutOfDiskWithoutCrash()
    {
        var tempFile = Path.Combine(Path.GetTempPath(), $"hvosty-bin-test-{Guid.NewGuid():N}.txt");
        File.WriteAllText(tempFile, "hvosty recycle bin test");
        Assert.True(File.Exists(tempFile));

        try
        {
            var sent = RecycleBin.Send(tempFile);

            Assert.True(sent);
            Assert.False(File.Exists(tempFile));
        }
        finally
        {
            if (File.Exists(tempFile)) File.Delete(tempFile);
        }
    }
}
