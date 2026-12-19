using System.Buffers.Binary;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Avalonia.Controls;
using Avalonia.Controls.Platform;

namespace OpenShock.Desktop.Platforms.AvaloniaShell;

/// <summary>
/// Gives the taskbar a large icon to scale down from. Avalonia answers the taskbar's WM_GETICON itself with an icon
/// at the default taskbar size (24px at 100%, or 32px when the .ico has no 24px frame), which a taskbar showing its
/// icons any larger has to blow up, and that looks blurry. Other apps don't have this problem because the taskbar
/// reads their icon out of the exe or shortcut at up to 256px.
/// </summary>
[SupportedOSPlatform("windows")]
public static class Win32TaskbarIcon
{
    private const uint WmGetIcon = 0x007F;
    private const nint IconBig = 1;
    private const uint IconResourceVersion = 0x00030000;

    /// <summary>Answers requests for the window's big icon with the largest frame of the app's .ico.</summary>
    public static void Apply(Window window)
    {
        // Created once and kept for the life of the app, as the window hands it out until it closes.
        var icon = CreateLargestIcon(AppIcon.ReadIco());
        if (icon == 0) return;

        // Runs ahead of Avalonia's own WM_GETICON handling, which would otherwise answer with its small big icon.
        Win32Properties.AddWndProcHookCallback(window, (nint _, uint msg, nint wParam, nint _, ref bool handled) =>
        {
            if (msg != WmGetIcon || wParam != IconBig) return 0;
            handled = true;
            return icon;
        });
    }

    /// <summary>
    /// Makes an icon from the largest image in an .ico file. The file is a 6 byte header followed by a 16 byte entry
    /// per image, each with its width (0 meaning 256), the image's length and its offset in the file.
    /// </summary>
    private static nint CreateLargestIcon(byte[] ico)
    {
        var count = BinaryPrimitives.ReadUInt16LittleEndian(ico.AsSpan(4));
        int bestSize = 0, bestLength = 0, bestOffset = 0;

        for (var i = 0; i < count; i++)
        {
            var entry = ico.AsSpan(6 + 16 * i, 16);
            var size = entry[0] == 0 ? 256 : entry[0];
            if (size <= bestSize) continue;

            bestSize = size;
            bestLength = BinaryPrimitives.ReadInt32LittleEndian(entry[8..]);
            bestOffset = BinaryPrimitives.ReadInt32LittleEndian(entry[12..]);
        }

        if (bestSize == 0) return 0;
        var image = ico.AsSpan(bestOffset, bestLength).ToArray();
        return CreateIconFromResourceEx(image, (uint)image.Length, true, IconResourceVersion, bestSize, bestSize, 0);
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern nint CreateIconFromResourceEx(byte[] data, uint length, bool icon, uint version, int cx,
        int cy, uint flags);
}
