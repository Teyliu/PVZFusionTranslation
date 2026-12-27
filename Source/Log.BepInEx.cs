#if BEPINEX
using BepInEx.Logging;

namespace PvZ_Fusion_Translator;

internal static partial class Log
{
    private static Queue<(object Text, LogLevel Level)> s_backlog;

    public static void LogDebug(object txt) => Do(txt, LogLevel.Debug);

    public static void LogDebug(string txt) => Do(txt, LogLevel.Debug);

    public static void LogDebug(string txt, params object[] args) => Do(string.Format(txt, args), LogLevel.Debug);

    public static void LogInfo(object txt) => Do(txt, LogLevel.Info);

    public static void LogInfo(string txt) => Do(txt, LogLevel.Info);

    public static void LogInfo(string txt, params object[] args) => Do(string.Format(txt, args), LogLevel.Info);

    public static void LogWarning(object txt) => Do(txt, LogLevel.Warning);

    public static void LogWarning(string txt) => Do(txt, LogLevel.Warning);

    public static void LogWarning(string txt, params object[] args) => Do(string.Format(txt, args), LogLevel.Warning);

    public static void LogError(object txt) => Do(txt, LogLevel.Error);

    public static void LogError(string txt) => Do(txt, LogLevel.Error);

    public static void LogError(string txt, params object[] args) => Do(string.Format(txt, args), LogLevel.Error);

    private static void Do(object txt, LogLevel lvl)
    {
        if (Core.Instance?.Log is not { } log)
        {
            (s_backlog ?? new()).Enqueue((txt, lvl));
            return;
        }

        while (s_backlog is { } backlog && backlog.TryDequeue(out var tup))
            Do(tup.Text, tup.Level);

        // Lets GC remove queue, negligibly saving on memory.
        s_backlog = null;
        log.Log(lvl, txt);
    }
}
#endif
