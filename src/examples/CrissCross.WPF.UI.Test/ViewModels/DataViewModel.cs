// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media;
using CrissCross.WPF.UI.Test.Models;
using ReactiveUI;

namespace CrissCross.WPF.UI.Test.ViewModels;

/// <summary>Supplies the data page with a set of randomly generated color swatches.</summary>
/// <seealso cref="RxObject" />
/// <seealso cref="INavigationAware" />
[System.Diagnostics.DebuggerDisplay("DataViewModel: {Colors}")]
public class DataViewModel : RxObject, INavigationAware
{
    /// <summary>The number of colors generated for the sample.</summary>
    private const int GeneratedColorCount = 8192;

    /// <summary>The alpha channel used by generated colors.</summary>
    private const byte GeneratedColorAlpha = 200;

    /// <summary>The exclusive upper bound for generated color channels.</summary>
    private const int GeneratedChannelUpperBound = 250;

    /// <summary>Tracks whether sample data has been generated.</summary>
    private bool _isInitialized;

    /// <summary>Gets or sets the swatches shown on the data page.</summary>
    /// <value>Null by default. The first visit to the page replaces this value with 8,192 samples.</value>
    public IEnumerable<DataColor>? Colors
    {
        get => field;
        set => this.RaiseAndSetIfChanged(ref field, value);
    }

    /// <summary>Generates the sample colors on the first visit. Later visits keep the existing colors.</summary>
    public void OnNavigatedTo()
    {
        if (_isInitialized)
        {
            return;
        }

        InitializeViewModel();
    }

    /// <summary>Leaves the color swatches in place when the user navigates away.</summary>
    public void OnNavigatedFrom() { }

    /// <summary>Creates 8,192 swatches with alpha 200 and random red, green, and blue values from 0 to 249.</summary>
    private void InitializeViewModel()
    {
        using var rng = System.Security.Cryptography.RandomNumberGenerator.Create();
        var colorCollection = new List<DataColor>();

        byte GetRandomByte(int min, int max)
        {
            // Generate a random byte in [min, max)
            var buffer = new byte[4];
            rng.GetBytes(buffer);
            var value = BitConverter.ToInt32(buffer, 0) & int.MaxValue;
            return (byte)(min + (value % (max - min)));
        }

        for (var i = 0; i < GeneratedColorCount; i++)
        {
            colorCollection.Add(
                new DataColor
                {
                    Color = new SolidColorBrush(
                        Color.FromArgb(
                            GeneratedColorAlpha,
                            GetRandomByte(0, GeneratedChannelUpperBound),
                            GetRandomByte(0, GeneratedChannelUpperBound),
                            GetRandomByte(0, GeneratedChannelUpperBound))),
                });
        }

        Colors = colorCollection;

        _isInitialized = true;
    }
}
