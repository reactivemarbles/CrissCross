// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.UI.Test.Models;

/// <summary>AppConfig member.</summary>
[System.Diagnostics.DebuggerDisplay("AppConfig: {ConfigurationsFolder}")]
public class AppConfig
{
    /// <summary>Gets or sets the configurations folder.</summary>
    /// <value>
    /// The configurations folder.
    /// </value>
    public string? ConfigurationsFolder { get; set; }

    /// <summary>Gets or sets the name of the application properties file.</summary>
    /// <value>
    /// The name of the application properties file.
    /// </value>
    public string? AppPropertiesFileName { get; set; }
}
