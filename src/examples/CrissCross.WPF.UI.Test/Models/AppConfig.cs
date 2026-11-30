// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.UI.Test.Models;

/// <summary>Holds the demo's configuration folder and application properties file name.</summary>
[System.Diagnostics.DebuggerDisplay("AppConfig: {ConfigurationsFolder}")]
public class AppConfig
{
    /// <summary>Gets or sets the path to the folder for configuration files.</summary>
    /// <value>A folder path, or null when no path is configured.</value>
    public string? ConfigurationsFolder { get; set; }

    /// <summary>Gets or sets the name of the application properties file.</summary>
    /// <value>A file name, or null when no name is configured.</value>
    public string? AppPropertiesFileName { get; set; }
}
