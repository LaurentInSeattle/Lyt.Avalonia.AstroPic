namespace Lyt.Avalonia.AstroPic.Desktop;

using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

using Lyt.Avalonia.AstroPic.Desktop.Windows;
using Lyt.Avalonia.AstroPic.Interfaces;
using Lyt.Avalonia.AstroPic.Windows;

public static class ImplementationsProvider
{
    public static IAutoStartService AutoStartService()
    {
        try
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux) || RuntimeInformation.IsOSPlatform(OSPlatform.FreeBSD))
            {
                // OSPlatform.Linux is NOT supported, at least for now, no way to test it here
                throw new ArgumentException("Unsupported platform: " + RuntimeInformation.OSDescription);
            }

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                return new AutoStartService();
            }

            throw new ArgumentException("Unknown platform: No OSDescription");
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex.ToString());
            throw;
        }
    }

    public static IWallpaperService WallpaperService()
    {
        try
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux) || RuntimeInformation.IsOSPlatform(OSPlatform.FreeBSD))
            {
                // OSPlatform.Linux is NOT supported, at least for now, no way to test it here
                throw new ArgumentException("Unsupported platform: " + RuntimeInformation.OSDescription);
            }

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                return new WallpaperService();
            }

            throw new ArgumentException("Unknown platform: No OSDescription");
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex.ToString());
            throw;
        }
    }

    public static IGraphicsDiagnosticsService GraphicsDiagnosticsService()
    {
        try
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux) || RuntimeInformation.IsOSPlatform(OSPlatform.FreeBSD))
            {
                // OSPlatform.Linux is NOT supported, at least for now, no way to test it here
                throw new ArgumentException("Unsupported platform: " + RuntimeInformation.OSDescription);
            }

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                return new GraphicsDiagnosticsService();
            }

            throw new ArgumentException("Unknown platform: No OSDescription");
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex.ToString());
            throw;
        }
    }
}