namespace Hvosty;

internal static class Program
{
    private const string MutexName = @"Local\Hvosty.SingleInstance";

    [STAThread]
    private static int Main(string[] args)
    {
        var forceReview = false;
        string? settingsPath = null;

        for (var i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--review":
                    forceReview = true;
                    break;

                case "--settings" when i + 1 < args.Length:
                    settingsPath = args[++i];
                    break;
            }
        }

        // второй экземпляр только дублировал бы иконку в трее — тихо выходим
        using var mutex = new Mutex(true, MutexName, out var isFirstInstance);
        if (!isFirstInstance) return 0;

        ApplicationConfiguration.Initialize();

        var settings = AppSettings.Load(settingsPath);
        L10n.Init(settings.Language);
        using var context = new AppContext(settings);
        context.Start(forceReview);
        Application.Run();

        return 0;
    }
}
