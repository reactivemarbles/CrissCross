// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Describes a test view model with a customer navigation scope.</summary>
public interface ICustomerPageViewModel
{
    /// <summary>Gets the customer scope.</summary>
    string CustomerScope { get; }
}
