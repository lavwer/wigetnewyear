namespace NewYearCountdownM3;

internal readonly record struct CountdownSnapshot(
    bool IsNewYearDay,
    int TargetYear,
    int CurrentYear,
    DateTime TargetDate,
    int Days,
    int Hours,
    int Minutes,
    int Seconds,
    float ProgressRatio,
    int ProgressPermille,
    double ProgressPercent,
    string Headline,
    string CozyPhrase);

internal static class CountdownHelper
{
    private static readonly string[] CozyPhrases =
    [
        "Скоро мандарины, тёплый плед и огоньки",
        "Время загадывать самые добрые желания",
        "Пусть впереди будет много света и уюта",
        "Самое тёплое ожидание в году",
        "Гирлянды уже ждут своего часа",
        "Каждый день приближает маленькое чудо"
    ];

    public static CountdownSnapshot GetSnapshot(DateTime now)
    {
        bool isNewYearDay = now.Month == 1 && now.Day == 1;
        int targetYear = now.Year + 1;
        DateTime nextNewYear = new(targetYear, 1, 1, 0, 0, 0, now.Kind);
        DateTime yearStart = new(now.Year, 1, 1, 0, 0, 0, now.Kind);

        double totalYearSeconds = (nextNewYear - yearStart).TotalSeconds;
        double elapsedYearSeconds = Math.Clamp((now - yearStart).TotalSeconds, 0, totalYearSeconds);
        double ratio = totalYearSeconds > 0 ? elapsedYearSeconds / totalYearSeconds : 0;

        float ratioF = isNewYearDay ? 1f : (float)Math.Clamp(ratio, 0.0, 1.0);
        int progressPermille = isNewYearDay ? 1000 : (int)Math.Round(ratio * 1000.0);
        double progressPercent = isNewYearDay ? 100.0 : ratio * 100.0;

        TimeSpan remaining = nextNewYear - now;
        if (remaining < TimeSpan.Zero)
        {
            remaining = TimeSpan.Zero;
        }

        string headline = isNewYearDay
            ? $"С Новым {now.Year} годом!"
            : $"До Нового {targetYear} года";

        string phrase = isNewYearDay
            ? "Пусть этот год будет светлым, тёплым и счастливым!"
            : CozyPhrases[Math.Abs(now.DayOfYear) % CozyPhrases.Length];

        return new CountdownSnapshot(
            IsNewYearDay: isNewYearDay,
            TargetYear: targetYear,
            CurrentYear: now.Year,
            TargetDate: nextNewYear,
            Days: remaining.Days,
            Hours: remaining.Hours,
            Minutes: remaining.Minutes,
            Seconds: remaining.Seconds,
            ProgressRatio: ratioF,
            ProgressPermille: Math.Clamp(progressPermille, 0, 1000),
            ProgressPercent: Math.Clamp(progressPercent, 0.0, 100.0),
            Headline: headline,
            CozyPhrase: phrase);
    }

    public static string PluralDays(int value) => PluralRu(value, "день", "дня", "дней");
    public static string PluralHours(int value) => PluralRu(value, "час", "часа", "часов");
    public static string PluralMinutes(int value) => PluralRu(value, "минута", "минуты", "минут");
    public static string PluralSeconds(int value) => PluralRu(value, "секунда", "секунды", "секунд");

    private static string PluralRu(int value, string one, string few, string many)
    {
        int n = Math.Abs(value) % 100;
        int n1 = n % 10;
        if (n > 10 && n < 20) return many;
        if (n1 > 1 && n1 < 5) return few;
        if (n1 == 1) return one;
        return many;
    }
}
