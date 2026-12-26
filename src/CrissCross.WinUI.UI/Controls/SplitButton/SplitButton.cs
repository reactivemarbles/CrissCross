// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using FlyoutBase = Microsoft.UI.Xaml.Controls.Primitives.FlyoutBase;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A button with a second part that opens a flyout.</summary>
[TemplatePart(Name = TemplateElementToggleButton, Type = typeof(ToggleButton))]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class SplitButton : Button, IDisposable
{
    /// <summary>Property for <see cref="Flyout"/>.</summary>
    public static new readonly DependencyProperty FlyoutProperty = DependencyProperty.Register(
        nameof(Flyout),
        typeof(FlyoutBase),
        typeof(SplitButton),
        new(null, static (d, e) => ((SplitButton)d).OnFlyoutChangedCallback(e.NewValue)));

    /// <summary>Property for <see cref="IsDropDownOpen"/>.</summary>
    public static readonly DependencyProperty IsDropDownOpenProperty = DependencyProperty.Register(
        nameof(IsDropDownOpen),
        typeof(bool),
        typeof(SplitButton),
        new(false, static (d, e) => ((SplitButton)d).HandleIsDropDownOpenChanged((bool)e.NewValue)));

    /// <summary>The name of the part that opens the flyout.</summary>
    private const string TemplateElementToggleButton = "ToggleButton";

    /// <summary>Opens the flyout.</summary>
    private DropDownFlyout? _dropDown;

    /// <summary>Holds 1 after disposal.</summary>
    private int _disposedValue;

    /// <summary>Initializes a new instance of the <see cref="SplitButton"/> class.</summary>
    public SplitButton() => DefaultStyleKey = typeof(SplitButton);

    /// <summary>Gets or sets the flyout of this button, such as a <see cref="Microsoft.UI.Xaml.Controls.MenuFlyout"/>.</summary>
    /// <remarks>It hides the flyout of the base class, which would open at its own position.</remarks>
    [Bindable(true)]
    public new FlyoutBase? Flyout
    {
        get => (FlyoutBase?)GetValue(FlyoutProperty);
        set => SetValue(FlyoutProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the drop-down is open.</summary>
    /// <value>The open state of the flyout. Assigning it opens or closes the flyout.</value>
    [Bindable(true)]
    [Browsable(false)]
    [Category("Appearance")]
    public bool IsDropDownOpen
    {
        get => (bool)GetValue(IsDropDownOpenProperty);
        set => SetValue(IsDropDownOpenProperty, value);
    }

    /// <summary>Gets or sets the part that opens the flyout. It is null until the template is applied.</summary>
    protected ToggleButton? SplitButtonToggleButton { get; set; }

    /// <summary>Gets the helper that opens the flyout.</summary>
    private DropDownFlyout DropDown => _dropDown ??= new(this, OnContextMenuOpened, OnContextMenuClosed);

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Releases the template part and the flyout.</summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Attaches the open action to the toggle button in the template.</summary>
    /// <exception cref="InvalidOperationException">The template does not contain the required toggle button.</exception>
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        ReleaseTemplateResources();
        SplitButtonToggleButton = GetTemplateChild(TemplateElementToggleButton) as ToggleButton
            ?? throw new InvalidOperationException(
                $"Element {TemplateElementToggleButton} of type {typeof(ToggleButton)} not found in {typeof(SplitButton)}");
        SplitButtonToggleButton.Click += OnSplitButtonToggleButtonOnClick;
        SplitButtonToggleButton.IsChecked = IsDropDownOpen;
    }

    /// <summary>Tracks the open and close events of a new flyout.</summary>
    /// <param name="value">The new flyout. It can be null.</param>
    protected virtual void OnFlyoutChangedCallback(object? value) => DropDown.Attach(value);

    /// <summary>Marks the drop-down as closed when the flyout closes.</summary>
    /// <param name="sender">The flyout that closed.</param>
    /// <param name="e">Not used.</param>
    protected virtual void OnContextMenuClosed(object? sender, object e) => IsDropDownOpen = false;

    /// <summary>Marks the drop-down as open when the flyout opens.</summary>
    /// <param name="sender">The flyout that opened.</param>
    /// <param name="e">Not used.</param>
    protected virtual void OnContextMenuOpened(object? sender, object e) => IsDropDownOpen = true;

    /// <summary>Lets subclasses respond to an open-state change. The base method takes no action.</summary>
    /// <param name="currentValue">The new open state.</param>
    protected virtual void OnIsDropDownOpenChanged(bool currentValue) { }

    /// <summary>Detaches the click handler from the template toggle button.</summary>
    protected virtual void ReleaseTemplateResources()
    {
        if (SplitButtonToggleButton is null)
        {
            return;
        }

        SplitButtonToggleButton.Click -= OnSplitButtonToggleButtonOnClick;
    }

    /// <summary>Releases the template part and the flyout once.</summary>
    /// <param name="disposing">True to release them; otherwise, false.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (Interlocked.Exchange(ref _disposedValue, 1) != 0 || !disposing)
        {
            return;
        }

        ReleaseTemplateResources();
        DropDown.Attach(null);
    }

    /// <summary>Opens or closes the flyout to match the new state.</summary>
    /// <param name="isOpen">The new open state.</param>
    private void HandleIsDropDownOpenChanged(bool isOpen)
    {
        SplitButtonToggleButton?.IsChecked = isOpen;
        DropDown.SetIsOpen(isOpen);
        OnIsDropDownOpenChanged(isOpen);
    }

    /// <summary>Opens the flyout below the control.</summary>
    /// <param name="sender">The template toggle button.</param>
    /// <param name="e">The click event data.</param>
    private void OnSplitButtonToggleButtonOnClick(object sender, RoutedEventArgs e)
    {
        DropDown.SetIsOpen(true);

        // The click toggled the part, also when there was nothing to open.
        SplitButtonToggleButton?.IsChecked = IsDropDownOpen;
    }
}
