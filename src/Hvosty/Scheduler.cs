namespace Hvosty;

/// <summary>Вечерний обзор: раз в день в настроенное время.</summary>
public sealed class Scheduler
{
    public TimeSpan ReviewTime { get; }

    public Scheduler(string reviewTime)
    {
        ReviewTime = TimeSpan.TryParseExact(reviewTime, @"hh\:mm", null, out var parsed)
            ? parsed
            : new TimeSpan(18, 0, 0);
    }

    /// <summary>Пора ли показывать обзор: сегодня ещё не показывали и время пришло (даже если пропустили).</summary>
    public bool ShouldShowNow(DateTime nowLocal, DateTime? lastShownLocalDate)
    {
        if (lastShownLocalDate.HasValue && lastShownLocalDate.Value == nowLocal.Date) return false;
        return nowLocal.TimeOfDay >= ReviewTime;
    }

    /// <summary>Ближайший обзор в будущем (для «отложить на завтра»).</summary>
    public DateTime NextReviewUtc(DateTime nowLocal)
    {
        var next = nowLocal.Date + ReviewTime;
        if (next <= nowLocal) next = next.AddDays(1);
        return next.ToUniversalTime();
    }
}
