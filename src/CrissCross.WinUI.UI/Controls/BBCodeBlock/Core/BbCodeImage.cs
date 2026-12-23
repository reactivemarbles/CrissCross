// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.BBCode;
#else
namespace CrissCross.WinUI.UI.Controls.BBCode;
#endif

/// <summary>The picture that an image tag asks for.</summary>
/// <param name="Address">The address of the picture, or null when it is not allowed.</param>
/// <param name="Caption">The text below the picture, or null for no text.</param>
/// <param name="Width">The width, or not a number to use the width of the picture.</param>
/// <param name="Height">The height, or not a number to use the height of the picture.</param>
internal readonly record struct BbCodeImage(Uri? Address, string? Caption, double Width, double Height)
{
    /// <summary>The largest width or height.</summary>
    private const double MaximumDimension = 4096D;

    /// <summary>The start of an address in the application package.</summary>
    private const string PackageRoot = "ms-appx:///";

    /// <summary>The start of a WPF address in the application.</summary>
    private const string PackRoot = "pack://application:,,,/";

    /// <summary>The text between the assembly name and the path in a WPF address.</summary>
    private const string ComponentMarker = ";component/";

    /// <summary>Reads an image tag.</summary>
    /// <param name="node">The image tag. Its value is a size, or an address followed by comma-separated attributes.</param>
    /// <returns>The picture.</returns>
    internal static BbCodeImage Read(BbCodeNode node)
    {
        var parts = (node.Value ?? string.Empty).Split(',');
        var isAddress = LooksLikeAddress(parts[0]);
        Dictionary<string, string> attributes = new(node.Attributes, StringComparer.OrdinalIgnoreCase);
        if (isAddress)
        {
            AddListedAttributes(attributes, parts);
        }
        else
        {
            AddSize(attributes, parts[0]);
        }

        var text = node.GetText().Trim();
        var ownAddress = attributes.TryGetValue("src", out var source) ? source : text;
        var address = isAddress ? parts[0] : ownAddress;

        if (!attributes.TryGetValue("alt", out var caption) && !attributes.TryGetValue("title", out caption))
        {
            caption = isAddress && text.Length > 0 ? text : null;
        }

        return new(GetAddress(address), caption, GetDimension(attributes, "width"), GetDimension(attributes, "height"));
    }

    /// <summary>Checks whether text starts as an address does.</summary>
    /// <param name="value">The text.</param>
    /// <returns><c>true</c> for web, package and WPF addresses, or a leading slash; otherwise, <c>false</c>.</returns>
    internal static bool LooksLikeAddress(string value) =>
        value.StartsWith("http:", StringComparison.OrdinalIgnoreCase)
        || value.StartsWith("https:", StringComparison.OrdinalIgnoreCase)
        || value.StartsWith("ms-appx:", StringComparison.OrdinalIgnoreCase)
        || value.StartsWith("pack:", StringComparison.OrdinalIgnoreCase)
        || value.StartsWith('/');

    /// <summary>Gets the address of a picture. A relative address and a WPF address point into the application package.</summary>
    /// <param name="value">The text of the address.</param>
    /// <returns>The address, or null when it is empty or points anywhere else, such as a file on the computer.</returns>
    internal static Uri? GetAddress(string value)
    {
        if (value.Length == 0 || IsNetworkPath(value))
        {
            return null;
        }

        var isPack = value.StartsWith(PackRoot, StringComparison.OrdinalIgnoreCase);
        var address = isPack ? value[PackRoot.Length..] : value;
        if (!isPack && !address.StartsWith('/') && Uri.TryCreate(address, UriKind.Absolute, out var uri))
        {
            return uri.Scheme is "http" or "https" or "ms-appx" ? uri : null;
        }

        var path = address.TrimStart('/').Replace(ComponentMarker, "/", StringComparison.OrdinalIgnoreCase);
        _ = Uri.TryCreate(PackageRoot + path, UriKind.Absolute, out uri);
        return uri;
    }

    /// <summary>Checks whether an address is a path on the computer or the network.</summary>
    /// <param name="value">The address.</param>
    /// <returns><c>true</c> when the address starts with two slashes or has a backslash; otherwise, <c>false</c>.</returns>
    private static bool IsNetworkPath(string value) => value.StartsWith("//", StringComparison.Ordinal) || value.Contains('\\');

    /// <summary>Adds the attributes that follow an address.</summary>
    /// <param name="attributes">The attributes to change.</param>
    /// <param name="parts">The address and the attributes, such as <c>width=100</c>. Text without an equals sign is ignored.</param>
    private static void AddListedAttributes(Dictionary<string, string> attributes, string[] parts)
    {
        for (var index = 1; index < parts.Length; index++)
        {
            var part = parts[index];
            var separator = part.IndexOf('=', StringComparison.Ordinal);
            if (separator < 0)
            {
                continue;
            }

            attributes[part[..separator].Trim()] = part[(separator + 1)..].Trim();
        }
    }

    /// <summary>Adds a size such as <c>100</c> or <c>100x50</c>.</summary>
    /// <param name="attributes">The attributes to change.</param>
    /// <param name="size">The size. The first number is the width.</param>
    private static void AddSize(Dictionary<string, string> attributes, string size)
    {
        var separator = size.IndexOf('x', StringComparison.OrdinalIgnoreCase);
        var width = separator < 0 ? size : size[..separator];
        if (!double.TryParse(width, NumberStyles.Float, CultureInfo.InvariantCulture, out _))
        {
            return;
        }

        attributes["width"] = width;
        if (separator < 0)
        {
            return;
        }

        attributes["height"] = size[(separator + 1)..];
    }

    /// <summary>Reads a width or a height.</summary>
    /// <param name="attributes">The attributes.</param>
    /// <param name="name">The name of the attribute.</param>
    /// <returns>The size up to the maximum, or not a number when the attribute is missing or is not a positive number.</returns>
    private static double GetDimension(Dictionary<string, string> attributes, string name) =>
        attributes.TryGetValue(name, out var text)
        && double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
        && value > 0D
            ? Math.Min(value, MaximumDimension)
            : double.NaN;
}
