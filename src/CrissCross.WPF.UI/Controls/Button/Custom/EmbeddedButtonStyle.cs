// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Markup;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Loads the button styles that are embedded in this assembly.</summary>
internal static class EmbeddedButtonStyle
{
    /// <summary>Loads a style. A style that cannot be read is written to the trace output.</summary>
    /// <param name="styleName">The manifest resource name, without the .xaml extension.</param>
    /// <returns>The style, or <see langword="null"/> if the resource is missing or cannot be read.</returns>
    internal static Style? Load(string styleName)
    {
        using var stream = typeof(EmbeddedButtonStyle).Assembly.GetManifestResourceStream($"{styleName}.xaml");
        if (stream is null)
        {
            return null;
        }

        try
        {
            return XamlReader.Load(stream) as Style;
        }
        catch (XamlParseException exception)
        {
            Trace.TraceError(exception.ToString());
            return null;
        }
    }
}
