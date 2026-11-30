// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using AvaloniaControls = CrissCross.Avalonia.UI.Controls;
using WpfControls = CrissCross.WPF.UI.Controls;

namespace CrissCross.NavigationView.Tests;

/// <summary>Regression tests for platform navigation view journal moves.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public class NavigationViewJournalRegressionTests
{
    /// <summary>Verifies that WPF moves forward in history even if the target item is already on top of the stack.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task WpfGoForward_WhenRequestedJournalItemIsAlreadyStackTop_MovesJournalIndex()
    {
        var result = RunOnStaThread(static () =>
        {
            var item = new WpfControls.NavigationViewItem(typeof(System.Windows.Controls.UserControl));
            var navigationView = new TestWpfNavigationView();
            SeedWpfAlreadyCurrentJournalMove(navigationView, item, currentIndex: 0);
            var moved = navigationView.GoForward();
            return new JournalMoveResult(
                moved,
                navigationView.CanGoBack,
                navigationView.CanGoForward,
                navigationView.IsBackEnabled);
        });

        await Assert.That(result.Moved).IsTrue();
        await Assert.That(result.CanGoForward).IsFalse();
        await Assert.That(result.CanGoBack).IsTrue();
        await Assert.That(result.IsBackEnabled).IsTrue();
    }

    /// <summary>Verifies that WPF moves back in history even if the target item is already on top of the stack.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task WpfGoBack_WhenRequestedJournalItemIsAlreadyStackTop_MovesJournalIndex()
    {
        var result = RunOnStaThread(static () =>
        {
            var item = new WpfControls.NavigationViewItem(typeof(System.Windows.Controls.UserControl));
            var navigationView = new TestWpfNavigationView();
            SeedWpfAlreadyCurrentJournalMove(navigationView, item, currentIndex: 1);
            var moved = navigationView.GoBack();
            return new JournalMoveResult(
                moved,
                navigationView.CanGoBack,
                navigationView.CanGoForward,
                navigationView.IsBackEnabled);
        });

        await Assert.That(result.Moved).IsTrue();
        await Assert.That(result.CanGoForward).IsTrue();
        await Assert.That(result.CanGoBack).IsFalse();
        await Assert.That(result.IsBackEnabled).IsFalse();
    }

    /// <summary>Verifies the Avalonia forward journal move.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task AvaloniaGoForward_WhenRequestedJournalItemIsAlreadyStackTop_MovesJournalIndex()
    {
        var item = new AvaloniaControls.NavigationViewItem(typeof(AvaloniaTestPage));
        var navigationView = new TestAvaloniaNavigationView();
        SeedAvaloniaAlreadyCurrentJournalMove(navigationView, item, currentIndex: 0);

        var moved = navigationView.GoForward();

        await Assert.That(moved).IsTrue();
        await Assert.That(navigationView.CanGoForward).IsFalse();
        await Assert.That(navigationView.CanGoBack).IsTrue();
        await Assert.That(navigationView.IsBackEnabled).IsTrue();
    }

    /// <summary>Verifies the Avalonia backward journal move.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task AvaloniaGoBack_WhenRequestedJournalItemIsAlreadyStackTop_MovesJournalIndex()
    {
        var item = new AvaloniaControls.NavigationViewItem(typeof(AvaloniaTestPage));
        var navigationView = new TestAvaloniaNavigationView();
        SeedAvaloniaAlreadyCurrentJournalMove(navigationView, item, currentIndex: 1);

        var moved = navigationView.GoBack();

        await Assert.That(moved).IsTrue();
        await Assert.That(navigationView.CanGoForward).IsTrue();
        await Assert.That(navigationView.CanGoBack).IsFalse();
        await Assert.That(navigationView.IsBackEnabled).IsFalse();
    }

    /// <summary>Verifies that Avalonia navigation uses the configured AOT-safe page factory.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task AvaloniaNavigate_WhenPageFactoryIsConfigured_UsesFactory()
    {
        var factoryCalls = 0;
        var item = new AvaloniaControls.NavigationViewItem(
            "Test page",
            typeof(AvaloniaTestPage),
            () =>
            {
                factoryCalls++;
                return new AvaloniaTestPage();
            });
        var navigationView = new TestAvaloniaNavigationView();
        GetFieldValue<Dictionary<Type, AvaloniaControls.INavigationViewItem>>(
            navigationView,
            "_pageTypeNavigationViewsDictionary")[typeof(AvaloniaTestPage)] = item;

        var navigated = navigationView.Navigate(typeof(AvaloniaTestPage));

        await Assert.That(navigated).IsTrue();
        await Assert.That(factoryCalls).IsEqualTo(1);
    }

    /// <summary>Registers the WPF item and puts it at the top of the stack and in both history entries.</summary>
    /// <param name="navigationView">The WPF control whose navigation state to prepare.</param>
    /// <param name="item">The item shared by both history entries.</param>
    /// <param name="currentIndex">The zero-based index of the starting history entry.</param>
    private static void SeedWpfAlreadyCurrentJournalMove(
        WpfControls.NavigationView navigationView,
        WpfControls.NavigationViewItem item,
        int currentIndex)
    {
        GetFieldValue<Dictionary<string, WpfControls.INavigationViewItem>>(
            navigationView,
            "_pageIdOrTargetTagNavigationViewsDictionary")[item.Id] = item;
        GetFieldValue<ObservableCollection<WpfControls.INavigationViewItem>>(navigationView, "_navigationStack")
            .Add(item);
        SeedJournal(navigationView, item.Id, currentIndex);
    }

    /// <summary>Registers the Avalonia item and puts it at the top of the stack and in both history entries.</summary>
    /// <param name="navigationView">The Avalonia control whose navigation state to prepare.</param>
    /// <param name="item">The item shared by both history entries.</param>
    /// <param name="currentIndex">The zero-based index of the starting history entry.</param>
    private static void SeedAvaloniaAlreadyCurrentJournalMove(
        AvaloniaControls.NavigationView navigationView,
        AvaloniaControls.NavigationViewItem item,
        int currentIndex)
    {
        GetFieldValue<Dictionary<string, AvaloniaControls.INavigationViewItem>>(
            navigationView,
            "_pageIdOrTargetTagNavigationViewsDictionary")[item.Id] = item;
        GetFieldValue<ObservableCollection<AvaloniaControls.INavigationViewItem>>(navigationView, "_navigationStack")
            .Add(item);
        SeedJournal(navigationView, item.Id, currentIndex);
    }

    /// <summary>Adds two history entries for the same navigation item and sets the current history position.</summary>
    /// <param name="navigationView">The control whose history to prepare.</param>
    /// <param name="itemId">The identifier recorded in both entries.</param>
    /// <param name="currentIndex">The zero-based index of the starting history entry.</param>
    private static void SeedJournal(object navigationView, string itemId, int currentIndex)
    {
        var journal = GetFieldValue<List<string>>(navigationView, "_journal");
        journal.Add(itemId);
        journal.Add(itemId);
        SetCurrentIndex(navigationView, currentIndex);
    }

    /// <summary>Reads a named instance field on the test object or one of its base types.</summary>
    /// <typeparam name="T">The expected field value type.</typeparam>
    /// <param name="target">The object whose field to read.</param>
    /// <param name="fieldName">The exact name of the field to look up.</param>
    /// <returns>The field value.</returns>
    private static T GetFieldValue<T>(object target, string fieldName)
    {
        var field = FindField(target.GetType(), fieldName);
        return (T)field.GetValue(target)!;
    }

    /// <summary>Sets the navigation control's current history position through its private field.</summary>
    /// <param name="navigationView">The control whose current position to change.</param>
    /// <param name="currentIndex">The zero-based index to assign.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void SetCurrentIndex(object navigationView, int currentIndex) => FindField(navigationView.GetType(), "_currentIndexInJournal").SetValue(navigationView, currentIndex);

    /// <summary>Runs a WPF operation on a single-threaded apartment and rethrows any exception on the calling thread.</summary>
    /// <typeparam name="T">The type returned by the operation.</typeparam>
    /// <param name="action">The WPF operation to run on the new thread.</param>
    /// <returns>The value returned by the operation.</returns>
    private static T RunOnStaThread<T>(Func<T> action)
    {
        T? result = default;
        Exception? exception = null;
        var thread = new Thread(() =>
        {
            try
            {
                result = action();
            }
            catch (Exception ex)
            {
                exception = ex;
            }
        });

        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();

        if (exception is not null)
        {
            throw exception;
        }

        return result!;
    }

    /// <summary>Finds a named instance field by searching the type and its base types.</summary>
    /// <param name="type">The type at which to start the search.</param>
    /// <param name="fieldName">The exact name of the field to find.</param>
    /// <returns>The first matching instance field.</returns>
    /// <exception cref="MissingFieldException">Neither the type nor its base types declare the named field.</exception>
    private static FieldInfo FindField(Type type, string fieldName)
    {
        var current = type;
        while (current is not null)
        {
            foreach (var field in current.GetTypeInfo().DeclaredFields)
            {
                if (!field.IsStatic && field.Name == fieldName)
                {
                    return field;
                }
            }

            current = current.BaseType;
        }

        throw new MissingFieldException(type.FullName, fieldName);
    }

    /// <summary>Supplies a WPF navigation control for history tests.</summary>
    private sealed class TestWpfNavigationView : WpfControls.NavigationView;

    /// <summary>Supplies an Avalonia navigation control for history tests.</summary>
    private sealed class TestAvaloniaNavigationView : AvaloniaControls.NavigationView;

    /// <summary>Supplies the destination page for Avalonia navigation tests.</summary>
    private sealed class AvaloniaTestPage : global::Avalonia.Controls.UserControl;

    /// <summary>Captures whether a history move succeeded and which directions remain available.</summary>
    /// <param name="Moved">Whether the requested history move succeeded.</param>
    /// <param name="CanGoBack">Whether an earlier entry remains available.</param>
    /// <param name="CanGoForward">Whether a later entry remains available.</param>
    /// <param name="IsBackEnabled">Whether the control enables its back button.</param>
    private sealed record JournalMoveResult(bool Moved, bool CanGoBack, bool CanGoForward, bool IsBackEnabled);
}
