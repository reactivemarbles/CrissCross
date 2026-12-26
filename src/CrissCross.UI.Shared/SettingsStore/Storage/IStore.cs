// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Storage;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Storage;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Storage;
#else
namespace CrissCross.WPF.UI.Storage;
#endif

/// <summary>Stores named values for tracked objects, identified by ID.</summary>
public interface IStore
{
    /// <summary>Lists the IDs with saved state.</summary>
    /// <returns>The saved IDs.</returns>
    IEnumerable<string> ListIds();

    /// <summary>Saves the named values for a tracked object.</summary>
    /// <param name="id">The ID of the tracked object.</param>
    /// <param name="values">The values to save, keyed by name.</param>
    void SetData(string id, IDictionary<string, object?> values);

    /// <summary>Loads the saved values for a tracked object.</summary>
    /// <param name="id">The ID of the tracked object.</param>
    /// <returns>The saved values, keyed by name.</returns>
    IDictionary<string, object?> GetData(string id);

    /// <summary>Removes the saved values for a tracked object.</summary>
    /// <param name="id">The ID of the tracked object.</param>
    void ClearData(string id);

    /// <summary>Removes the saved values for every tracked object in this store.</summary>
    void ClearAll();
}
