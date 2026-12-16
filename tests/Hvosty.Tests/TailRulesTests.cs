using Hvosty;
using Xunit;

namespace Hvosty.Tests;

public class TailRulesTests
{
    private static readonly DateTime Now = new(2026, 12, 16, 12, 0, 0, DateTimeKind.Utc);

    private static RuleOptions Options(bool reliable = true) =>
        new(Now, MinAgeHours: 24, SizeStableHours: 1, AccessTrackingReliable: reliable);

    private static FileRecord Record(DateTime firstSeen, DateTime baseline,
        bool wasOpened = false, bool ignored = false, DateTime? snoozeUntilUtc = null) => new()
    {
        Path = @"C:\Downloads\file",
        Size = 1024,
        FirstSeenUtc = firstSeen,
        BaselineAccessUtc = baseline,
        BaselineWriteUtc = baseline,
        SizeStableSinceUtc = baseline,
        WasOpened = wasOpened,
        Ignored = ignored,
        SnoozeUntilUtc = snoozeUntilUtc,
    };

    private static FileSnapshot Snapshot(string name, long size = 1024, bool hidden = false, bool system = false,
        bool reparse = false, bool cloud = false) =>
        new(name, size, hidden, system, reparse, cloud);

    [Fact]
    public void OldUntouchedFile_IsTail()
    {
        var baseline = Now.AddHours(-48);
        var decision = TailRules.Evaluate(Record(baseline, baseline), Snapshot("report.pdf"), Options());

        Assert.Equal(TailDecisionKind.IsTail, decision.Kind);
    }

    [Theory]
    [InlineData(23.9)]
    [InlineData(1)]
    public void FreshFile_Skipped(double ageHours)
    {
        var firstSeen = Now.AddHours(-ageHours);
        var decision = TailRules.Evaluate(Record(firstSeen, firstSeen), Snapshot("report.pdf"), Options());

        Assert.Equal(TailDecisionKind.Skip, decision.Kind);
    }

    [Fact]
    public void SizeRecentlyChanged_Skipped()
    {
        var firstSeen = Now.AddHours(-48);
        var record = Record(firstSeen, firstSeen);
        record.SizeStableSinceUtc = Now.AddMinutes(-30);

        var decision = TailRules.Evaluate(record, Snapshot("report.pdf"), Options());

        Assert.Equal(TailDecisionKind.Skip, decision.Kind);
    }

    [Fact]
    public void OpenedFile_Skipped()
    {
        var baseline = Now.AddHours(-48);
        var decision = TailRules.Evaluate(Record(baseline, baseline, wasOpened: true), Snapshot("report.pdf"), Options());

        Assert.Equal(TailDecisionKind.Skip, decision.Kind);
    }

    [Theory]
    [InlineData("setup.crdownload")]
    [InlineData("movie.part")]
    [InlineData("doc.tmp")]
    [InlineData("torrent.!qB")]
    [InlineData("video.opdownload")]
    public void PartialDownloads_Skipped(string name)
    {
        var baseline = Now.AddHours(-48);
        var decision = TailRules.Evaluate(Record(baseline, baseline), Snapshot(name), Options());

        Assert.Equal(TailDecisionKind.Skip, decision.Kind);
    }

    [Fact]
    public void MultiPartArchive_IsTail()
    {
        // .part1.rar — это часть многотомного архива, а не незавершённая загрузка
        var baseline = Now.AddHours(-48);
        var decision = TailRules.Evaluate(Record(baseline, baseline), Snapshot("archive.part1.rar"), Options());

        Assert.Equal(TailDecisionKind.IsTail, decision.Kind);
    }

    [Theory]
    [InlineData("Unconfirmed 482913.crdownload")]
    [InlineData("~$document.docx")]
    [InlineData("report.docx.~lock")]
    public void TempFiles_Skipped(string name)
    {
        var baseline = Now.AddHours(-48);
        var decision = TailRules.Evaluate(Record(baseline, baseline), Snapshot(name), Options());

        Assert.Equal(TailDecisionKind.Skip, decision.Kind);
    }

    [Theory]
    [InlineData("desktop.ini")]
    [InlineData("Thumbs.db")]
    public void JunkNames_Skipped(string name)
    {
        var baseline = Now.AddHours(-48);
        var decision = TailRules.Evaluate(Record(baseline, baseline), Snapshot(name), Options());

        Assert.Equal(TailDecisionKind.Skip, decision.Kind);
    }

    [Theory]
    [InlineData("installer.lnk")]
    [InlineData("site.url")]
    [InlineData("page.website")]
    public void Shortcuts_Skipped(string name)
    {
        var baseline = Now.AddHours(-48);
        var decision = TailRules.Evaluate(Record(baseline, baseline), Snapshot(name), Options());

        Assert.Equal(TailDecisionKind.Skip, decision.Kind);
    }

    [Fact]
    public void ZeroSize_Skipped()
    {
        var baseline = Now.AddHours(-48);
        var decision = TailRules.Evaluate(Record(baseline, baseline), Snapshot("empty.txt", size: 0), Options());

        Assert.Equal(TailDecisionKind.Skip, decision.Kind);
    }

    [Theory]
    [InlineData(true, false, false, false)] // скрытый
    [InlineData(false, true, false, false)] // системный
    [InlineData(false, false, true, false)] // reparse point
    [InlineData(false, false, false, true)] // облачный плейсхолдер
    public void ServiceAttributes_Skipped(bool hidden, bool system, bool reparse, bool cloud)
    {
        var baseline = Now.AddHours(-48);
        var snapshot = Snapshot("file.bin", hidden: hidden, system: system, reparse: reparse, cloud: cloud);

        var decision = TailRules.Evaluate(Record(baseline, baseline), snapshot, Options());

        Assert.Equal(TailDecisionKind.Skip, decision.Kind);
    }

    [Fact]
    public void Ignored_Skipped()
    {
        var baseline = Now.AddHours(-48);
        var decision = TailRules.Evaluate(Record(baseline, baseline, ignored: true), Snapshot("report.pdf"), Options());

        Assert.Equal(TailDecisionKind.Skip, decision.Kind);
    }

    [Fact]
    public void SnoozedActive_Skipped()
    {
        var baseline = Now.AddHours(-48);
        var decision = TailRules.Evaluate(
            Record(baseline, baseline, snoozeUntilUtc: Now.AddHours(20)), Snapshot("report.pdf"), Options());

        Assert.Equal(TailDecisionKind.Skip, decision.Kind);
    }

    [Fact]
    public void SnoozeExpired_IsTail()
    {
        var baseline = Now.AddHours(-48);
        var decision = TailRules.Evaluate(
            Record(baseline, baseline, snoozeUntilUtc: Now.AddHours(-1)), Snapshot("report.pdf"), Options());

        Assert.Equal(TailDecisionKind.IsTail, decision.Kind);
    }

    [Fact]
    public void AccessTrackingUnreliable_Skipped()
    {
        // осторожный режим: без сигнала «открывали» хвосты не показываем вовсе
        var baseline = Now.AddHours(-48);
        var decision = TailRules.Evaluate(Record(baseline, baseline), Snapshot("report.pdf"), Options(reliable: false));

        Assert.Equal(TailDecisionKind.Skip, decision.Kind);
    }
}

public class ScannerLogicTests
{
    private static readonly DateTime Now = new(2026, 12, 16, 12, 0, 0, DateTimeKind.Utc);
    private static readonly TimeSpan Tolerance = TimeSpan.FromMinutes(2);

    [Fact]
    public void CreateRecord_TakesNewerStampAsBaseline()
    {
        // антивирус коснулся файла через минуту после скачивания — это не «открыли»
        var avTouch = Now.AddMinutes(-1);
        var observation = new Observation(10, avTouch, Now.AddMinutes(-5));

        var record = ScannerLogic.CreateRecord(@"C:\Downloads\file", observation, Now);

        Assert.False(record.WasOpened);
        Assert.Equal(Now, record.BaselineAccessUtc);
        Assert.Equal(Now, record.BaselineWriteUtc);
        Assert.Equal(Now, record.FirstSeenUtc);
    }

    [Fact]
    public void AccessAfterBaseline_MarksOpened()
    {
        var baseline = Now.AddHours(-48);
        var record = ScannerLogic.CreateRecord(@"C:\Downloads\file", new Observation(10, baseline, baseline), baseline);

        ScannerLogic.ApplyObservation(record, new Observation(10, Now.AddMinutes(-30), baseline), Now, Tolerance);

        Assert.True(record.WasOpened);
        Assert.Equal(Now.AddMinutes(-30), record.BaselineAccessUtc);
    }

    [Fact]
    public void SmallAccessJitter_DoesNotMarkOpened()
    {
        var baseline = Now.AddHours(-48);
        var record = ScannerLogic.CreateRecord(@"C:\Downloads\file", new Observation(10, baseline, baseline), baseline);

        ScannerLogic.ApplyObservation(record, new Observation(10, baseline.AddSeconds(90), baseline), Now, Tolerance);

        Assert.False(record.WasOpened);
    }

    [Fact]
    public void SizeChange_ResetsStability()
    {
        var baseline = Now.AddHours(-48);
        var record = ScannerLogic.CreateRecord(@"C:\Downloads\file", new Observation(10, baseline, baseline), baseline);

        ScannerLogic.ApplyObservation(record, new Observation(20, Now.AddMinutes(-5), Now.AddMinutes(-5)), Now, Tolerance);

        Assert.Equal(20, record.Size);
        Assert.Equal(Now, record.SizeStableSinceUtc);
    }

    [Fact]
    public void WriteAfterBaseline_MarksOpenedAndResetsStability()
    {
        var baseline = Now.AddHours(-48);
        var record = ScannerLogic.CreateRecord(@"C:\Downloads\file", new Observation(10, baseline, baseline), baseline);

        ScannerLogic.ApplyObservation(record, new Observation(10, baseline, Now.AddMinutes(-10)), Now, Tolerance);

        Assert.True(record.WasOpened);
        Assert.Equal(Now, record.SizeStableSinceUtc);
    }
}
