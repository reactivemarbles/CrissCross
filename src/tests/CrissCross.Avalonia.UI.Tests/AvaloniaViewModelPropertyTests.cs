// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if REACTIVELIST_REACTIVE
using IViewFor = ReactiveUI.Binding.Reactive.IViewFor;
using NavigationControl = CrissCross.Reactive.Avalonia.NavigationUserControl;
#else
using IViewFor = ReactiveUI.Binding.IViewFor;
using NavigationControl = CrissCross.Avalonia.NavigationUserControl;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Verifies XAML property ownership is shared across closed generic navigation types.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class AvaloniaViewModelPropertyTests
{
    /// <summary>Verifies independent generic controls share one non-generic property registration.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [Test]
    public async Task GenericControlsUseNonGenericPropertyOwner()
    {
        var first = new NavigationUserControl<FirstViewModel>();
        var second = new NavigationUserControl<SecondViewModel>();
        var firstModel = new FirstViewModel();
        var secondModel = new SecondViewModel();
        first.ViewModel = firstModel;
        _ = second.SetValue(NavigationControl.ViewModelProperty, secondModel);

        await Assert.That(NavigationControl.ViewModelProperty.OwnerType).IsEqualTo(typeof(NavigationControl));
        await Assert.That(ReferenceEquals(first.GetValue(NavigationControl.ViewModelProperty), firstModel)).IsTrue();
        await Assert.That(ReferenceEquals(second.ViewModel, secondModel)).IsTrue();
        await Assert.That(ReferenceEquals(((IViewFor)first).ViewModel, firstModel)).IsTrue();
        ((IViewFor)first).ViewModel = null;
        await Assert.That(first.ViewModel).IsNull();
        await Assert.That(ReferenceEquals(second.ViewModel, secondModel)).IsTrue();
    }

    /// <summary>Verifies different generic window types register one XAML-addressable property.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GenericWindowsUseNonGenericPropertyOwner() => AvaloniaTestUiThread.RunAsync(static async () =>
    {
        var first = new NavigationWindow<FirstViewModel>();
        var second = new NavigationWindow<SecondViewModel>();
        var firstModel = new FirstViewModel();
        var secondModel = new SecondViewModel();
        first.ViewModel = firstModel;
        _ = second.SetValue(NavigationWindow.ViewModelProperty, secondModel);

        await Assert.That(NavigationWindow.ViewModelProperty.OwnerType).IsEqualTo(typeof(NavigationWindow));
        await Assert.That(ReferenceEquals(first.GetValue(NavigationWindow.ViewModelProperty), firstModel)).IsTrue();
        await Assert.That(ReferenceEquals(second.ViewModel, secondModel)).IsTrue();
        await Assert.That(ReferenceEquals(((IViewFor)first).ViewModel, firstModel)).IsTrue();
        ((IViewFor)first).ViewModel = null;
        await Assert.That(first.ViewModel).IsNull();
        first.Close();
        second.Close();
    });

    /// <summary>Provides the first strongly typed navigation model.</summary>
    public sealed class FirstViewModel : RxObject;

    /// <summary>Provides the second strongly typed navigation model.</summary>
    public sealed class SecondViewModel : RxObject;
}
