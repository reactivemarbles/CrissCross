// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Formats the contents of a numeric push button.</summary>
public static class NumericPushButtonExtensions
{
    /// <summary>Formats a button's displayed reading and units.</summary>
    /// <param name="this">The button to update, or null to leave everything unchanged.</param>
    extension(NumericPushButton? @this)
    {
        /// <summary>Displays the rounded value with its units on the configured line.</summary>
        /// <returns>The same button, or null if no button was supplied.</returns>
        public NumericPushButton? UpdateSpinButtonContent()
        {
            if (@this is not null)
            {
                var breakLine = @this.UnitsOnNewLine ? "\r\n" : " ";
                @this.Content = $"{Math.Round(@this.Value, @this.DecimalPlaces)}{breakLine}{@this.Units}";
            }

            return @this;
        }
    }
}
