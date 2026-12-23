// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Runtime.CompilerServices;
using CrissCross.Plot;
using Microsoft.Maui.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#else
namespace CrissCross.Maui.Plot;
#endif

/// <summary>Provides plot context-menu actions for the native MAUI control.</summary>
[System.Diagnostics.DebuggerDisplay("MauiPlotMenu: {ContextMenuItems}")]
public class MauiPlotMenu : IPlotMenu
{
    /// <summary>The zoom multiplier for the zoom-in action.</summary>
    private const double ZoomInFactor = 1.5;

    /// <summary>The zoom multiplier for the zoom-out action.</summary>
    private const double ZoomOutFactor = 0.5;

    /// <summary>The plot control that owns this menu.</summary>
    private readonly MauiPlot _control;

    /// <summary>The time provider used to generate default image names.</summary>
    private readonly TimeProvider _timeProvider;

    /// <summary>Initializes a new instance of the <see cref="MauiPlotMenu"/> class using the system clock.</summary>
    /// <param name="plot">The plot control that owns this menu.</param>
    public MauiPlotMenu(MauiPlot plot)
        : this(plot, TimeProvider.System)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="MauiPlotMenu"/> class.</summary>
    /// <param name="plot">The plot control that owns this menu.</param>
    /// <param name="timeProvider">The time provider used for default image names.</param>
    public MauiPlotMenu(MauiPlot plot, TimeProvider timeProvider)
    {
        ArgumentExceptionHelper.ThrowIfNull(plot);
        ArgumentExceptionHelper.ThrowIfNull(timeProvider);
        _control = plot;
        _timeProvider = timeProvider;
        Reset();
    }

    /// <summary>Gets or sets the context-menu items displayed by this menu.</summary>
    public List<ContextMenuItem> ContextMenuItems { get; set; } = [];

    /// <inheritdoc/>
    public void Reset()
    {
        Clear();
        ContextMenuItems.AddRange(GetDefaultContextMenuItems());
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Clear() => ContextMenuItems.Clear();

    /// <inheritdoc/>
    public void Add(string label, Action<PlotModel> action)
    {
        ArgumentExceptionHelper.ThrowIfNull(action);
        ContextMenuItems.Add(new() { Label = label, OnInvoke = action });
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AddSeparator() => ContextMenuItems.Add(new() { IsSeparator = true });

    /// <inheritdoc/>
    public void ShowContextMenu(Pixel pixel)
    {
        var plot = _control.GetPlotAtPixel(pixel);
        if (plot is null || ContextMenuItems.Count == 0)
        {
            return;
        }

        FlyoutBase.SetContextFlyout(_control, GetContextMenu(plot));
    }

    /// <summary>Creates the default context-menu items.</summary>
    /// <returns>The default context-menu items.</returns>
    public ContextMenuItem[] GetDefaultContextMenuItems()
    {
        ContextMenuItem saveImage = new() { Label = "Save Image", OnInvoke = SaveImageDialog };
        ContextMenuItem autoscale = new() { Label = "Autoscale", OnInvoke = Autoscale };
        ContextMenuItem zoomIn = new() { Label = "Zoom In", OnInvoke = ZoomIn };
        ContextMenuItem zoomOut = new() { Label = "Zoom Out", OnInvoke = ZoomOut };

        return [saveImage, new() { IsSeparator = true }, autoscale, zoomIn, zoomOut];
    }

    /// <summary>Creates a MAUI flyout for the specified plot.</summary>
    /// <param name="plot">The plot targeted by menu actions.</param>
    /// <returns>The context-menu flyout.</returns>
    public MenuFlyout GetContextMenu(PlotModel plot)
    {
        MenuFlyout flyout = [];

        foreach (var item in ContextMenuItems)
        {
            if (item.IsSeparator)
            {
                flyout.Add(new MenuFlyoutSeparator());
            }
            else
            {
                MenuFlyoutItem menuItem = new() { Text = item.Label };
                menuItem.Clicked += (_, _) => item.OnInvoke(plot);
                flyout.Add(menuItem);
            }
        }

        return flyout;
    }

    /// <summary>Autoscales the target plot and refreshes the control.</summary>
    /// <param name="plot">The plot to autoscale.</param>
    public void Autoscale(PlotModel plot)
    {
        plot.Axes.AutoScale();
        _control.Refresh();
    }

    /// <summary>Zooms the target plot in and refreshes the control.</summary>
    /// <param name="plot">The plot to zoom.</param>
    public void ZoomIn(PlotModel plot)
    {
        plot.Axes.Zoom(ZoomInFactor, ZoomInFactor);
        _control.Refresh();
    }

    /// <summary>Zooms the target plot out and refreshes the control.</summary>
    /// <param name="plot">The plot to zoom.</param>
    public void ZoomOut(PlotModel plot)
    {
        plot.Axes.Zoom(ZoomOutFactor, ZoomOutFactor);
        _control.Refresh();
    }

    /// <summary>Starts the asynchronous image-save dialog for a menu action.</summary>
    /// <param name="plot">The plot to save.</param>
    public void SaveImageDialog(PlotModel plot)
    {
        if (Application.Current is not { Windows.Count: > 0 } application || application.Windows[0].Page is not { } page)
        {
            return;
        }

        _ = ShowSaveDialogsAsync(plot, page, $"Plot_{_timeProvider.GetLocalNow():yyyyMMdd_HHmmss}");
    }

    /// <summary>Gets the file name for a picture.</summary>
    /// <param name="requestedName">The name that the user typed.</param>
    /// <param name="defaultName">The name to use when the user typed none.</param>
    /// <param name="extension">The extension of the chosen format, with its dot.</param>
    /// <returns>The file name.</returns>
    internal static string GetFileName(string? requestedName, string defaultName, string extension)
    {
        var name = Path.GetFileName(requestedName);
        if (string.IsNullOrWhiteSpace(name))
        {
            return defaultName + extension;
        }

        // Only the extension of a picture is replaced, because a name such as "Results 1.5" has a dot of its own.
        return Path.GetExtension(name).ToUpperInvariant() is ".PNG" or ".JPG" or ".JPEG" or ".BMP" or ".WEBP" or ".SVG"
            ? Path.ChangeExtension(name, extension)
            : name + extension;
    }

    /// <summary>Saves a picture of a plot, at the size it was last drawn, in the format of the file's extension.</summary>
    /// <param name="plot">The plot to save.</param>
    /// <param name="folder">The folder, which is created when it is missing.</param>
    /// <param name="fileName">The file name.</param>
    /// <returns>The title and text of the message to show.</returns>
    internal static (string Title, string Message) SaveImage(PlotModel plot, string folder, string fileName)
    {
        var filePath = Path.Combine(folder, fileName);
        var renderSize = plot.RenderManager.LastRender.FigureRect.Size;
        try
        {
            _ = Directory.CreateDirectory(folder);
            _ = plot.Save(filePath, (int)renderSize.Width, (int)renderSize.Height);
            return ("Success", $"Image saved to {filePath}");
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or NotSupportedException or ArgumentException)
        {
            return ("Error", $"Image save failed: {exception.Message}");
        }
    }

    /// <summary>Asks for an image format and file name, then saves the plot.</summary>
    /// <param name="plot">The plot to save.</param>
    /// <param name="page">The page that displays dialogs.</param>
    /// <param name="defaultName">The file name to use when the user types none.</param>
    /// <returns>A task that completes after the dialogs are closed.</returns>
    [ExcludeFromCodeCoverage(Justification = "MAUI only answers these dialogs when a real platform window shows them.")]
    private static async Task ShowSaveDialogsAsync(PlotModel plot, Page page, string defaultName)
    {
        string[] formats = ["PNG Files .png", "JPEG Files .jpg", "BMP Files .bmp", "WebP Files .webp", "SVG Files .svg"];
        var selectedFormat = await page.DisplayActionSheetAsync("Select a format", null, null, formats);
        if (string.IsNullOrWhiteSpace(selectedFormat))
        {
            return;
        }

        var requestedName = await page.DisplayPromptAsync("File name", "Enter the file name", placeholder: defaultName);
        if (requestedName is null)
        {
            return;
        }

        var folder = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
        var (title, message) = SaveImage(plot, folder, GetFileName(requestedName, defaultName, Path.GetExtension(selectedFormat)));
        await page.DisplayAlertAsync(title, message, "OK");
    }
}
