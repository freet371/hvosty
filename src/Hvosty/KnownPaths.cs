using System.Runtime.InteropServices;

namespace Hvosty;

/// <summary>Пути Windows-папок. «Загрузки» берём через Known Folder API: её могли перенести.</summary>
public static class KnownPaths
{
    // FOLDERID_Downloads
    private static readonly Guid s_downloadsFolder = new("374DE290-123F-4565-9164-39C4925E467B");

    public static string GetDownloads()
    {
        var folderId = s_downloadsFolder; // ref-параметр не принимает readonly-поле
        if (SHGetKnownFolderPath(ref folderId, 0, IntPtr.Zero, out var pathPointer) == 0)
        {
            try
            {
                var path = Marshal.PtrToStringUni(pathPointer);
                if (!string.IsNullOrWhiteSpace(path)) return path;
            }
            finally
            {
                Marshal.FreeCoTaskMem(pathPointer);
            }
        }

        return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
    }

    [DllImport("shell32.dll", ExactSpelling = true)]
    private static extern int SHGetKnownFolderPath(ref Guid folderId, uint flags, IntPtr token, out IntPtr pathPointer);
}
