// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Concurrent;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml.Linq;
using Microsoft.UI.Xaml.Markup;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Loads the embedded app bar icons.</summary>
/// <remarks>A WinUI geometry can belong to one element only, so the path data is cached and not the geometry.</remarks>
internal static class AppBarIconGeometry
{
    /// <summary>The prefix used for legacy app bar icons.</summary>
    private const string AppBarPrefix = "Ab_";

    /// <summary>The prefix used for Material Design icons.</summary>
    private const string MaterialDesignPrefix = "Md_";

    /// <summary>The prefix of every icon resource.</summary>
#if REACTIVELIST_REACTIVE
    private const string ResourcePrefix = "CrissCross.Reactive.WinUI.UI.Controls.AppBarButton.Assets";
#else
    private const string ResourcePrefix = "CrissCross.WinUI.UI.Controls.AppBarButton.Assets";
#endif

    /// <summary>The path data that was already read.</summary>
    private static readonly ConcurrentDictionary<AppBarIcons, string> PathData = new();

    /// <summary>Creates the geometry of an icon.</summary>
    /// <param name="icon">The icon.</param>
    /// <returns>A new geometry, or <see langword="null"/> when there is no icon.</returns>
    internal static Geometry? Create(AppBarIcons icon) =>
        icon == AppBarIcons.None ? null : (Geometry)XamlBindingHelper.ConvertValue(typeof(Geometry), GetPathData(icon));

    /// <summary>Gets the path data of an icon.</summary>
    /// <param name="icon">The icon.</param>
    /// <returns>The path data of all its shapes, filled as one figure.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string GetPathData(AppBarIcons icon) => PathData.GetOrAdd(icon, Load);

    /// <summary>Joins the shapes of an icon document in one path.</summary>
    /// <param name="document">The XAML or SVG document.</param>
    /// <returns>The path data, or an empty string when the document has no supported shape.</returns>
    internal static string ReadPathData(XDocument document)
    {
        var data = new StringBuilder();
        foreach (var element in document.Descendants())
        {
            var shape = element.Name.LocalName switch
            {
                "Path" => (string?)element.Attribute("Data"),
                "path" => (string?)element.Attribute("d"),
                "Ellipse" => CreateEllipse(element),
                "Rectangle" => CreateRectangle(element),
                _ => null,
            };

            if (string.IsNullOrWhiteSpace(shape))
            {
                continue;
            }

            _ = data.Append(data.Length == 0 ? "F1 " : " ").Append(RemoveFillRule(shape));
        }

        return data.ToString();
    }

    /// <summary>Reads the path data of an icon from its resource.</summary>
    /// <param name="icon">The icon.</param>
    /// <returns>The path data.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The icon has no resource.</exception>
    /// <exception cref="InvalidDataException">The resource has no supported shape.</exception>
    private static string Load(AppBarIcons icon)
    {
        var resourceName = GetResourceName(icon.ToString());
        using var stream = (resourceName is null ? null : typeof(AppBarIconGeometry).Assembly.GetManifestResourceStream(resourceName))
            ?? throw new ArgumentOutOfRangeException(nameof(icon), icon, "The icon has no embedded resource.");

        var data = ReadPathData(XDocument.Load(stream));
        return data.Length == 0
            ? throw new InvalidDataException($"The embedded icon resource '{resourceName}' does not contain supported geometry.")
            : data;
    }

    /// <summary>Gets the resource that holds an icon.</summary>
    /// <param name="iconName">The enum member name.</param>
    /// <returns>The resource name, or <see langword="null"/> when the prefix is unknown.</returns>
    private static string? GetResourceName(string iconName)
    {
        if (iconName.StartsWith(AppBarPrefix, StringComparison.Ordinal))
        {
            return $"{ResourcePrefix}.AppBar.appbar.{iconName[AppBarPrefix.Length..].Replace('_', '.')}.xaml";
        }

        return iconName.StartsWith(MaterialDesignPrefix, StringComparison.Ordinal)
            ? $"{ResourcePrefix}.svg.{iconName[MaterialDesignPrefix.Length..].Replace('_', '-')}.svg"
            : null;
    }

    /// <summary>Removes the fill rule, which may only start the joined path.</summary>
    /// <param name="data">The path data of one shape.</param>
    /// <returns>The path data without a fill rule.</returns>
    private static string RemoveFillRule(string data)
    {
        var trimmed = data.Trim();
        return trimmed.StartsWith("F0", StringComparison.OrdinalIgnoreCase) || trimmed.StartsWith("F1", StringComparison.OrdinalIgnoreCase)
            ? trimmed["F1".Length..].TrimStart()
            : trimmed;
    }

    /// <summary>Describes an ellipse as a path.</summary>
    /// <param name="element">The ellipse.</param>
    /// <returns>The path data.</returns>
    private static string CreateEllipse(XElement element)
    {
        const double half = 0.5D;
        var left = GetNumber(element, "Canvas.Left");
        var width = GetNumber(element, "Width");
        var radiusX = width * half;
        var radiusY = GetNumber(element, "Height") * half;
        var middle = GetNumber(element, "Canvas.Top") + radiusY;
        return string.Create(
            CultureInfo.InvariantCulture,
            $"M {left},{middle} A {radiusX},{radiusY} 0 1 1 {left + width},{middle} A {radiusX},{radiusY} 0 1 1 {left},{middle} Z");
    }

    /// <summary>Describes a rectangle as a path.</summary>
    /// <param name="element">The rectangle.</param>
    /// <returns>The path data.</returns>
    private static string CreateRectangle(XElement element)
    {
        var left = GetNumber(element, "Canvas.Left");
        var top = GetNumber(element, "Canvas.Top");
        return string.Create(
            CultureInfo.InvariantCulture,
            $"M {left},{top} H {left + GetNumber(element, "Width")} V {top + GetNumber(element, "Height")} H {left} Z");
    }

    /// <summary>Reads a numeric attribute.</summary>
    /// <param name="element">The element with the attribute.</param>
    /// <param name="attributeName">The attribute name.</param>
    /// <returns>The value, or zero when the attribute is absent.</returns>
    private static double GetNumber(XElement element, string attributeName) =>
        double.TryParse((string?)element.Attribute(attributeName), NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ? value : 0D;
}
