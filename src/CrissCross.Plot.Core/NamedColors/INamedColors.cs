// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.NamedColors;

/// <summary>Provides access to colors declared by a named-color type.</summary>
internal interface INamedColors
{
    /// <summary>Gets all colors declared by the implementing type.</summary>
    /// <returns>An array containing the declared colors.</returns>
    Color[] GetAllColors();
}
