using Avalonia.Controls;
using Avalonia.Platform;

namespace OpenShock.Desktop.Platforms.AvaloniaShell;

/// <summary>The app's icon, for its windows and the tray, from the embedded assets.</summary>
public static class AppIcon
{
    private static readonly Uri IcoUri = new("avares://OpenShock.Desktop/Assets/Images/openshock-icon.ico");
    private static readonly Uri PngUri = new("avares://OpenShock.Desktop/Assets/Images/Icon512.png");

    /// <summary>The .ico on Windows, which has a frame for each size it is shown at, the 512px PNG elsewhere.</summary>
    public static WindowIcon Create()
    {
        using var stream = AssetLoader.Open(OperatingSystem.IsWindows() ? IcoUri : PngUri);
        return new WindowIcon(stream);
    }

    /// <summary>The raw .ico file.</summary>
    public static byte[] ReadIco()
    {
        using var stream = AssetLoader.Open(IcoUri);
        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        return buffer.ToArray();
    }
}
