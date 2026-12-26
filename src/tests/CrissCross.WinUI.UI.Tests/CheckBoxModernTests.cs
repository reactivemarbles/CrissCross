// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Shapes;
using Grid = Microsoft.UI.Xaml.Controls.Grid;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <see cref="CheckBoxModern"/>.</summary>
public sealed class CheckBoxModernTests
{
    /// <summary>The OriginalFontSize test value.</summary>
    private const double OriginalFontSize = 18;

    /// <summary>The InitialBoxSize test value.</summary>
    private const double InitialBoxSize = 50;

    /// <summary>The InitialAutoFontSize test value.</summary>
    private const double InitialAutoFontSize = 30;

    /// <summary>The UpdatedBoxSize test value.</summary>
    private const double UpdatedBoxSize = 60;

    /// <summary>The UpdatedAutoFontSize test value.</summary>
    private const double UpdatedAutoFontSize = 36;

    /// <summary>The LastGridPosition test value.</summary>
    private const int LastGridPosition = 2;

    /// <summary>A check wins over the disabled state, and the disabled state wins over the pointer.</summary>
    /// <param name="isChecked">Whether the box is checked.</param>
    /// <param name="isEnabled">Whether the box accepts input.</param>
    /// <param name="isPointerOver">Whether the pointer is over the box.</param>
    /// <param name="expected">The expected state.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(false, true, false, "Normal")]
    [Arguments(false, true, true, "PointerOver")]
    [Arguments(false, false, false, "Disabled")]
    [Arguments(false, false, true, "Disabled")]
    [Arguments(true, true, false, "Checked")]
    [Arguments(true, true, true, "Checked")]
    [Arguments(true, false, true, "Checked")]
    public async Task GetState_FitsTheBox(bool isChecked, bool isEnabled, bool isPointerOver, string expected) =>
        await Assert.That(CheckBoxModern.GetState(isChecked, isEnabled, isPointerOver)).IsEqualTo(expected);

    /// <summary>Every icon has its own character.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GetIcon_IsDifferentForEveryIcon()
    {
        var characters = Array.FindAll(Array.ConvertAll(Enum.GetValues<Icons>(), CheckBoxModern.GetIcon), static character => character.Length > 0);

        await Assert.That(characters.Length).IsGreaterThan(0);
        await Assert.That(new HashSet<string>(characters).Count).IsEqualTo(characters.Length);
    }

    /// <summary>The common icons have the characters of the Wingdings 2 font.</summary>
    /// <param name="icon">The icon.</param>
    /// <param name="expected">The expected character.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(Icons.Tick, "P")]
    [Arguments(Icons.Cross, "O")]
    [Arguments((Icons)(-1), "")]
    public async Task GetIcon_ReturnsTheFontCharacter(Icons icon, string expected) => await Assert.That(CheckBoxModern.GetIcon(icon)).IsEqualTo(expected);

    /// <summary>Changing the size and automatic sizing updates the label and symbol and restores the original label size.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task AutoTextFontSize_TracksBoxAndRestoresFontSize()
    {
        var finalValue = 0D;
        await WinUiThread.Run(async () =>
        {
            using var control = new CheckBoxModern { FontSize = OriginalFontSize };
            control.BoxSize = InitialBoxSize;
            await Assert.That(control.CheckBoxTickFontSize).IsEqualTo(InitialBoxSize);
            await Assert.That(control.FontSize).IsEqualTo(OriginalFontSize);

            control.AutoTextFontSize = true;
            await Assert.That(control.FontSize).IsEqualTo(InitialAutoFontSize);
            control.BoxSize = UpdatedBoxSize;
            await Assert.That(control.CheckBoxTickFontSize).IsEqualTo(UpdatedBoxSize);
            await Assert.That(control.FontSize).IsEqualTo(UpdatedAutoFontSize);
            control.AutoTextFontSize = false;
            await Assert.That(control.FontSize).IsEqualTo(OriginalFontSize);
            finalValue = control.FontSize;
        });

        await Assert.That(finalValue).IsEqualTo(OriginalFontSize);
    }

    /// <summary>The symbol and the template follow the checked state, indicator shape, and dock side.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Template_ReflectsIndicatorAndDockChanges()
    {
        var finalValue = 0;
        await WinUiThread.Run(async () =>
        {
            using var control = new CheckBoxModern { UncheckedSymbol = Icons.Cross, CheckedSymbol = Icons.Tick };
            await TestWindow.Show(control, async () =>
            {
                var square = TestWindow.Find<Rectangle>(control, "CheckIconPresenter")!;
                var round = TestWindow.Find<Ellipse>(control, "RadioIconPresenter")!;
                var box = TestWindow.Find<Grid>(control, "Box")!;
                await Assert.That(square).IsNotNull();
                await Assert.That(round).IsNotNull();
                await Assert.That(box).IsNotNull();
                await Assert.That(control.TickText).IsEqualTo("O");

                control.Checked = true;
                control.RadioButtonStyle = true;
                control.DockSide = Dock.Right;
                await Assert.That(control.TickText).IsEqualTo("P");
                await Assert.That(square.Visibility).IsEqualTo(Visibility.Collapsed);
                await Assert.That(round.Visibility).IsEqualTo(Visibility.Visible);
                await Assert.That(Grid.GetColumn(box)).IsEqualTo(LastGridPosition);

                control.CheckedSymbol = Icons.StopSign;
                await Assert.That(control.TickText).IsEqualTo("X");
                control.Checked = false;
                control.RadioButtonStyle = false;
                control.DockSide = Dock.Bottom;
                await Assert.That(control.TickText).IsEqualTo("O");
                await Assert.That(square.Visibility).IsEqualTo(Visibility.Visible);
                await Assert.That(round.Visibility).IsEqualTo(Visibility.Collapsed);
                await Assert.That(Grid.GetRow(box)).IsEqualTo(LastGridPosition);
                finalValue = Grid.GetColumn(box);
                await Assert.That(finalValue).IsEqualTo(1);
            });
        });

        await Assert.That(finalValue).IsEqualTo(1);
    }

    /// <summary>A disabled command requests the configured state, publishes the result, and is detached when replaced or unloaded.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task DisabledCommand_RequestsConfiguredStateAndDetaches()
    {
        var finalValue = 0;
        await WinUiThread.Run(async () =>
        {
            var first = new TestCommand();
            var second = new TestCommand();
            using var control = new CheckBoxModern { Command = first, DisabledState = DisabledState.Checked };
            var host = new Grid();
            host.Children.Add(control);
            CheckBoxResultEventArgs? result = null;
            control.ValueChanged += (_, args) => result = args;
            await TestWindow.Show(host, async () =>
            {
                await Assert.That(first.SubscriberCount).IsEqualTo(1);
                control.Command = second;
                await Assert.That(first.SubscriberCount).IsEqualTo(0);
                await Assert.That(second.SubscriberCount).IsEqualTo(1);
                second.SetCanExecute(false);
                await Assert.That(await TestWindow.WaitUntil(() => result is not null)).IsTrue();
                await Assert.That(control.Checked).IsTrue();
                await Assert.That(result!.Checked).IsTrue();
                await Assert.That(result.UserClicked).IsFalse();
                await Assert.That(second.ExecutionCount).IsEqualTo(0);
                host.Children.Clear();
                await Assert.That(await TestWindow.WaitUntil(() => second.SubscriberCount == 0)).IsTrue();
            });
            finalValue = second.SubscriberCount;
        });

        await Assert.That(finalValue).IsEqualTo(0);
    }

    /// <summary>A disabled control still runs an available command with its parameter while trigger-disabled keeps it unchecked.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task DisabledState_UsesCommandParameterAndRespectsTriggerDisabled()
    {
        var finalValue = 0;
        await WinUiThread.Run(async () =>
        {
            var command = new TestCommand();
            var parameter = new object();
            using var control = new CheckBoxModern { Command = command, CommandParameter = parameter, DisabledState = DisabledState.Checked, TriggerDisabled = true };
            CheckBoxResultEventArgs? result = null;
            control.ValueChanged += (_, args) => result = args;
            await TestWindow.Show(control, async () =>
            {
                control.IsEnabled = false;
                await Assert.That(await TestWindow.WaitUntil(() => result is not null)).IsTrue();
                await Assert.That(control.Checked).IsFalse();
                await Assert.That(result!.Checked).IsTrue();
                await Assert.That(result.UserClicked).IsFalse();
                await Assert.That(command.ExecutionCount).IsEqualTo(1);
                await Assert.That(command.LastParameter).IsSameReferenceAs(parameter);
            });
            finalValue = command.ExecutionCount;
        });

        await Assert.That(finalValue).IsEqualTo(1);
    }

    /// <summary>Loading publishes the initial checked state to observers, and disposal is idempotent.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Loading_PublishesInitialCheckedState()
    {
        var finalValue = false;
        await WinUiThread.Run(async () =>
        {
            var control = new CheckBoxModern { Checked = true };
            var observer = new CheckObserver();
            using var subscription = control.IsChecked.Subscribe(observer);
            await TestWindow.Show(control, async () =>
            {
                await Assert.That(observer.LastResult).IsNotNull();
                await Assert.That(observer.LastResult!.Checked).IsTrue();
                await Assert.That(observer.LastResult.UserClicked).IsFalse();
                finalValue = observer.LastResult.Checked;
            });
            control.Dispose();
            control.Dispose();
        });

        await Assert.That(finalValue).IsTrue();
    }

    /// <summary>Records the most recently published checkbox result.</summary>
    private sealed class CheckObserver : IObserver<CheckBoxResultEventArgs>
    {
        /// <summary>Gets the most recently published result.</summary>
        public CheckBoxResultEventArgs? LastResult { get; private set; }

        /// <inheritdoc />
        public void OnCompleted() => LastResult = null;

        /// <inheritdoc />
        public void OnError(Exception error) => throw new InvalidOperationException("The check result stream failed.", error);

        /// <inheritdoc />
        public void OnNext(CheckBoxResultEventArgs value) => LastResult = value;
    }

    /// <summary>A command whose availability and subscriptions can be observed.</summary>
    private sealed class TestCommand : ICommand
    {
        /// <summary>The command's availability.</summary>
        private bool _canExecute = true;

        /// <summary>The registered availability listeners.</summary>
        private EventHandler? _canExecuteChanged;

        /// <inheritdoc />
        public event EventHandler? CanExecuteChanged
        {
            add
            {
                _canExecuteChanged += value;
                SubscriberCount++;
            }

            remove
            {
                _canExecuteChanged -= value;
                SubscriberCount--;
            }
        }

        /// <summary>Gets the number of registered listeners.</summary>
        public int SubscriberCount { get; private set; }

        /// <summary>Gets the number of executions.</summary>
        public int ExecutionCount { get; private set; }

        /// <summary>Gets the argument passed on the last execution.</summary>
        public object? LastParameter { get; private set; }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => _canExecute;

        /// <inheritdoc />
        public void Execute(object? parameter)
        {
            ExecutionCount++;
            LastParameter = parameter;
        }

        /// <summary>Changes availability and informs listeners.</summary>
        /// <param name="value">The new availability.</param>
        public void SetCanExecute(bool value)
        {
            _canExecute = value;
            _canExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
