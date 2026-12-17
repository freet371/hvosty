using System.Diagnostics;
using Microsoft.Win32;

namespace Hvosty;

/// <summary>
/// Проверяет, обновляет ли том «Загрузок» NTFS-время доступа. Без этого сигнала
/// «файл открывали» неразличим — тогда хвосты не показываем вовсе (не гадаем).
/// Возвращает машиночитаемый код причины: текст подбирается локализацией (L10n.ProbeText).
/// </summary>
public static class AccessProbe
{
    public static (bool Reliable, string NoteCode) Check(string downloadsPath)
    {
        switch (QueryGlobalMode())
        {
            case Mode.Enabled:
                return (true, "enabled");

            case Mode.Disabled:
                return (false, "disabled_ntfs");

            case Mode.SystemManaged:
            {
                var volumeRoot = Path.GetPathRoot(Path.GetFullPath(downloadsPath))?.TrimEnd('\\', '/');
                var systemRoot = (Environment.GetEnvironmentVariable("SystemDrive") ?? "C:").TrimEnd('\\', '/');
                if (string.Equals(volumeRoot, systemRoot, StringComparison.OrdinalIgnoreCase))
                    return (true, "system_volume");

                return (false, "non_system_volume");
            }

            default:
                // самый частый случай — системный том с включённым доступом.
                // Ошибка в сторону «показать лишнее» маловероятна и поправима вручную
                return (true, "unknown");
        }
    }

    private enum Mode { Unknown, Enabled, Disabled, SystemManaged }

    private static Mode QueryGlobalMode()
    {
        try
        {
            using var fsutil = Process.Start(new ProcessStartInfo("fsutil", "behavior query disablelastaccess")
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
            });
            if (fsutil is not null)
            {
                var output = fsutil.StandardOutput.ReadToEnd();
                fsutil.WaitForExit(3000);

                var isSystemManaged = output.Contains("System Managed", StringComparison.OrdinalIgnoreCase);
                var isDisabled = output.Contains("Disabled", StringComparison.OrdinalIgnoreCase);
                var isEnabled = output.Contains("Enabled", StringComparison.OrdinalIgnoreCase);

                if (isSystemManaged && !isDisabled && !isEnabled) return Mode.SystemManaged;
                if (isDisabled) return Mode.Disabled;
                if (isEnabled) return Mode.Enabled;
            }
        }
        catch
        {
            // fsutil недоступен — пробуем реестр
        }

        try
        {
            if (Registry.GetValue(@"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Control\FileSystem",
                    "NtfsDisableLastAccessUpdate", null) is int value)
            {
                return value switch
                {
                    0 or 2 => Mode.Enabled,
                    1 or 3 => Mode.Disabled,
                    _ => Mode.SystemManaged, // 0x80000003 — Windows решает по тому
                };
            }
        }
        catch
        {
            // нет доступа к реестру — остаёмся в Unknown
        }

        return Mode.Unknown;
    }
}
