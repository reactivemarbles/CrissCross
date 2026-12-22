// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Describes a test view with a customer navigation scope.</summary>
public interface ICustomerPageView
{
    /// <summary>Gets the view scope.</summary>
    string ViewScope { get; }
}
