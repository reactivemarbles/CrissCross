// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using System.Windows.Input;
using CrissCross.Avalonia.UI.Gallery.ViewModels;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the commands of the gallery's feature playground page.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class GalleryFeaturePlaygroundTests
{
    /// <summary>The text searched for.</summary>
    private const string PressureField = "pressure";

    /// <summary>The longest time to wait for the import to stop.</summary>
    private const int OperationTimeoutSeconds = 5;

    /// <summary>Verifies gallery filter commands persist through subsequent query changes.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [Test]
    public async Task GalleryFilters_RemainRemovedWhenSearchTextChanges()
    {
        using var model = new FeaturePlaygroundPageViewModel();
        var token = model.SearchState.ActiveFilters[0];
        ((ICommand)model.RemoveFilterCommand).Execute(token);
        await Assert.That(model.SearchState.ActiveFilterCount).IsEqualTo(1);
        model.SearchText = PressureField;
        await Assert.That(model.SearchState.ActiveFilterCount).IsEqualTo(1);
        ((ICommand)model.ClearFiltersCommand).Execute(null);
        await Assert.That(model.SearchState.ActiveFilterCount).IsEqualTo(0);
        await Assert.That(model.SearchText).IsEqualTo(PressureField);
        model.SearchText = "pump";
        await Assert.That(model.SearchState.ActiveFilterCount).IsEqualTo(0);
    }

    /// <summary>Verifies cancellation stops the import and leaves the query untouched.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [Test]
    public async Task GalleryImport_CancelPreservesSearchAndClearsBusyState()
    {
        using var model = new FeaturePlaygroundPageViewModel();
        var originalQuery = model.SearchText;
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        void OnPropertyChanged(object? _, PropertyChangedEventArgs args)
        {
            if (args.PropertyName != nameof(model.CurrentOperation) || model.CurrentOperation is not null)
            {
                return;
            }

            completion.SetResult();
        }

        model.PropertyChanged += OnPropertyChanged;
        try
        {
            ((ICommand)model.RunImportCommand).Execute(null);
            await Assert.That(model.CurrentOperation).IsNotNull();
            model.CurrentOperation!.CancelCommand!.Execute(null);
            await completion.Task.WaitAsync(TimeSpan.FromSeconds(OperationTimeoutSeconds));
            await Assert.That(model.CurrentOperation).IsNull();
            await Assert.That(model.CommandState).IsEqualTo(CommandButtonState.Cancelled);
            await Assert.That(model.SearchText).IsEqualTo(originalQuery);
        }
        finally
        {
            model.PropertyChanged -= OnPropertyChanged;
        }
    }
}
