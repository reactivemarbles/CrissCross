// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Drawing;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Shows search suggestions as the user types into a text box.</summary>
/// <remarks>
/// Supply <see cref="OriginalItemsSource"/> to use the built-in filter.
/// Handle <see cref="TextChanged"/> to supply suggestions yourself.
/// </remarks>
/// <example>
/// <code lang="xml">
/// &lt;ui:AutoSuggestBox x:Name="AutoSuggestBox" PlaceholderText="Search"&gt;
///     &lt;ui:AutoSuggestBox.Icon&gt;
///         &lt;ui:IconSourceElement&gt;
///             &lt;ui:SymbolIconSource Symbol="Search24" /&gt;
///         &lt;/ui:IconSourceElement&gt;
///     &lt;/ui:AutoSuggestBox.Icon&gt;
/// &lt;/ui:AutoSuggestBox&gt;
/// </code>
/// </example>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(AutoSuggestBox), "AutoSuggestBox.bmp")]
[TemplatePart(Name = ElementTextBox, Type = typeof(TextBox))]
[TemplatePart(Name = ElementSuggestionsPopup, Type = typeof(Popup))]
[TemplatePart(Name = ElementSuggestionsList, Type = typeof(ListView))]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class AutoSuggestBox : ItemsControl, IIconControl
{
    /// <summary>Property for <see cref="OriginalItemsSource"/>.</summary>
    public static readonly DependencyProperty OriginalItemsSourceProperty = DependencyProperty.Register(
        nameof(OriginalItemsSource),
        typeof(IList),
        typeof(AutoSuggestBox),
        new(Array.Empty<object>()));

    /// <summary>Property for <see cref="IsSuggestionListOpen"/>.</summary>
    public static readonly DependencyProperty IsSuggestionListOpenProperty = DependencyProperty.Register(
        nameof(IsSuggestionListOpen),
        typeof(bool),
        typeof(AutoSuggestBox),
        new(false));

    /// <summary>Property for <see cref="Text"/>.</summary>
    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text),
        typeof(string),
        typeof(AutoSuggestBox),
        new(string.Empty, TextPropertyChangedCallback));

    /// <summary>Property for <see cref="PlaceholderText"/>.</summary>
    public static readonly DependencyProperty PlaceholderTextProperty = DependencyProperty.Register(
        nameof(PlaceholderText),
        typeof(string),
        typeof(AutoSuggestBox),
        new(string.Empty));

    /// <summary>Property for <see cref="UpdateTextOnSelect"/>.</summary>
    public static readonly DependencyProperty UpdateTextOnSelectProperty = DependencyProperty.Register(
        nameof(UpdateTextOnSelect),
        typeof(bool),
        typeof(AutoSuggestBox),
        new(true));

    /// <summary>Property for <see cref="MaxSuggestionListHeight"/>.</summary>
    public static readonly DependencyProperty MaxSuggestionListHeightProperty = DependencyProperty.Register(
        nameof(MaxSuggestionListHeight),
        typeof(double),
        typeof(AutoSuggestBox),
        new(0D));

    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(IconElement),
        typeof(AutoSuggestBox),
        new(null));

    /// <summary>Property for <see cref="FocusCommand"/>.</summary>
    public static readonly DependencyProperty FocusCommandProperty = DependencyProperty.Register(
        nameof(FocusCommand),
        typeof(ICommand),
        typeof(AutoSuggestBox),
        new(null));

    /// <summary>Routed event for <see cref="QuerySubmitted"/>.</summary>
    public static readonly RoutedEvent QuerySubmittedEvent = EventManager.RegisterRoutedEvent(
        nameof(QuerySubmitted),
        RoutingStrategy.Bubble,
        typeof(EventHandler<AutoSuggestBoxQuerySubmittedEventArgs>),
        typeof(AutoSuggestBox));

    /// <summary>Routed event for <see cref="SuggestionChosen"/>.</summary>
    public static readonly RoutedEvent SuggestionChosenEvent = EventManager.RegisterRoutedEvent(
        nameof(SuggestionChosen),
        RoutingStrategy.Bubble,
        typeof(EventHandler<AutoSuggestBoxSuggestionChosenEventArgs>),
        typeof(AutoSuggestBox));

    /// <summary>Routed event for <see cref="TextChanged"/>.</summary>
    public static readonly RoutedEvent TextChangedEvent = EventManager.RegisterRoutedEvent(
        nameof(TextChanged),
        RoutingStrategy.Bubble,
        typeof(EventHandler<AutoSuggestBoxTextChangedEventArgs>),
        typeof(AutoSuggestBox));

    /// <summary>The template part name for the editable text box.</summary>
    private const string ElementTextBox = "PART_TextBox";

    /// <summary>The template part name for the popup that contains suggestions.</summary>
    private const string ElementSuggestionsPopup = "PART_SuggestionsPopup";

    /// <summary>The template part name for the list of available suggestions.</summary>
    private const string ElementSuggestionsList = "PART_SuggestionsList";

    /// <summary>Marks a text change that came from selecting a suggestion.</summary>
    private bool _changingTextAfterSuggestionChosen;

    /// <summary>Marks a text change that came from setting the dependency property in code.</summary>
    private bool _isChangedTextOutSideOfTextBox;

    /// <summary>The most recent selection, retained if the list clears its selection.</summary>
    private object? _selectedItem;

    /// <summary>Tracks the native message listener. A null value means the template has not been applied.</summary>
    private bool? _isHwndHookSubscribed;

    /// <summary>Initializes a new instance of the <see cref="AutoSuggestBox"/> class.</summary>
    public AutoSuggestBox()
    {
        Loaded += static (sender, _) =>
        {
            ((AutoSuggestBox)sender).AcquireTemplateResources();
        };

        Unloaded += static (sender, _) =>
        {
            ((AutoSuggestBox)sender).ReleaseTemplateResources();
        };

        SetValue(FocusCommandProperty, ReactiveCommand.Create(Focus));
    }

    /// <summary>Occurs when the user presses Enter in the text box to submit the current query.</summary>
    public event EventHandler<AutoSuggestBoxQuerySubmittedEventArgs> QuerySubmitted
    {
        add => AddHandler(QuerySubmittedEvent, value);
        remove => RemoveHandler(QuerySubmittedEvent, value);
    }

    /// <summary>Occurs when a list action chooses a suggestion, before the control can copy it into the text box.</summary>
    public event EventHandler<AutoSuggestBoxSuggestionChosenEventArgs> SuggestionChosen
    {
        add => AddHandler(SuggestionChosenEvent, value);
        remove => RemoveHandler(SuggestionChosenEvent, value);
    }

    /// <summary>Occurs when the editable text changes. The event reports what caused the change.</summary>
    public event EventHandler<AutoSuggestBoxTextChangedEventArgs> TextChanged
    {
        add => AddHandler(TextChangedEvent, value);
        remove => RemoveHandler(TextChangedEvent, value);
    }

    /// <summary>Gets or sets the unfiltered suggestions for the built-in text search.</summary>
    /// <value>The source list. The default is an empty list.</value>
    public IList OriginalItemsSource
    {
        get => (IList)GetValue(OriginalItemsSourceProperty);
        set => SetValue(OriginalItemsSourceProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the suggestions popup is open.</summary>
    public bool IsSuggestionListOpen
    {
        get => (bool)GetValue(IsSuggestionListOpenProperty);
        set => SetValue(IsSuggestionListOpenProperty, value);
    }

    /// <summary>Gets or sets the editable text. The default template binds it in both directions.</summary>
    /// <value>The text shown in the default text box. The default is an empty string.</value>
    /// <remarks>
    /// This property is not typically set in XAML.
    /// </remarks>
    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    /// <summary>Gets or sets the hint shown when the text box is empty.</summary>
    /// <value>The hint to show. The default is an empty string.</value>
    public string PlaceholderText
    {
        get => (string)GetValue(PlaceholderTextProperty);
        set => SetValue(PlaceholderTextProperty, value);
    }

    /// <summary>Gets or sets the maximum suggestions list height in device-independent units.</summary>
    /// <value>The height limit. The default style sets it to 240.</value>
    public double MaxSuggestionListHeight
    {
        get => (double)GetValue(MaxSuggestionListHeightProperty);
        set => SetValue(MaxSuggestionListHeightProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether a chosen suggestion replaces the editable text.</summary>
    /// <value><c>true</c> to replace the text, the default. A handled selection event prevents the replacement.</value>
    public bool UpdateTextOnSelect
    {
        get => (bool)GetValue(UpdateTextOnSelectProperty);
        set => SetValue(UpdateTextOnSelectProperty, value);
    }

    /// <summary>Gets or sets the icon displayed beside the editable text.</summary>
    public IconElement? Icon
    {
        get => (IconElement?)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Gets the command that moves keyboard focus to the editable text box.</summary>
    public ICommand FocusCommand => (ICommand)GetValue(FocusCommandProperty);

    /// <summary>Gets or sets the editable text box supplied by the template.</summary>
    private TextBox? TextBox { get; set; }

    /// <summary>Gets or sets the list view supplied by the template.</summary>
    private ListView? SuggestionsList { get; set; }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Finds the required template parts and attaches their input handlers.</summary>
    /// <remarks>The template must supply a text box, a popup and a list view under their required part names.</remarks>
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        TextBox = GetTemplateChild(ElementTextBox, default(TextBox));
        _ = GetTemplateChild(ElementSuggestionsPopup, default(Popup));
        SuggestionsList = GetTemplateChild(ElementSuggestionsList, default(ListView));
        _isHwndHookSubscribed = false;

        AcquireTemplateResources();
    }

    /// <summary>Sets focus to the editable text box inside the control.</summary>
    /// <returns><c>true</c> when focus is applied to the inner text box; otherwise, <c>false</c>.</returns>
    public new bool Focus() => TextBox?.Focus() == true;

    /// <summary>Finds a named template part and verifies its type.</summary>
    /// <typeparam name="T">The expected type of the template part.</typeparam>
    /// <param name="name">The template part name to look up.</param>
    /// <param name="typeHint">A hint for inferring the type. The lookup does not read the value.</param>
    /// <returns>The matching template part.</returns>
    /// <exception cref="ArgumentNullException">The named part is missing or is not of type <typeparamref name="T"/>.</exception>
    protected T GetTemplateChild<T>(string name, T? typeHint)
        where T : DependencyObject
    {
        _ = typeHint;
        if (GetTemplateChild(name) is not T dependencyObject)
        {
            throw new ArgumentNullException(name);
        }

        return dependencyObject;
    }

    /// <summary>Attaches handlers to the loaded template parts and listens for native window changes.</summary>
    protected virtual void AcquireTemplateResources()
    {
        // Unsubscribe each handler before subscription, to prevent memory leak from double subscriptions.
        // Unsubscription is safe, even if event has never been subscribed to.
        if (TextBox is not null)
        {
            TextBox.PreviewKeyDown -= TextBoxOnPreviewKeyDown;
            TextBox.PreviewKeyDown += TextBoxOnPreviewKeyDown;
            TextBox.TextChanged -= TextBoxOnTextChanged;
            TextBox.TextChanged += TextBoxOnTextChanged;
            TextBox.LostKeyboardFocus -= TextBoxOnLostKeyboardFocus;
            TextBox.LostKeyboardFocus += TextBoxOnLostKeyboardFocus;
        }

        if (SuggestionsList is not null)
        {
            SuggestionsList.SelectionChanged -= SuggestionsListOnSelectionChanged;
            SuggestionsList.SelectionChanged += SuggestionsListOnSelectionChanged;
            SuggestionsList.PreviewKeyDown -= SuggestionsListOnPreviewKeyDown;
            SuggestionsList.PreviewKeyDown += SuggestionsListOnPreviewKeyDown;
            SuggestionsList.LostKeyboardFocus -= SuggestionsListOnLostKeyboardFocus;
            SuggestionsList.LostKeyboardFocus += SuggestionsListOnLostKeyboardFocus;
            SuggestionsList.PreviewMouseLeftButtonUp -= SuggestionsListOnPreviewMouseLeftButtonUp;
            SuggestionsList.PreviewMouseLeftButtonUp += SuggestionsListOnPreviewMouseLeftButtonUp;
        }

        if (_isHwndHookSubscribed != false)
        {
            return;
        }

        var hwnd = (HwndSource)PresentationSource.FromVisual(this)!;
        hwnd.AddHook(Hook);
        _isHwndHookSubscribed = true;
    }

    /// <summary>Detaches the input handlers and releases the native window listener.</summary>
    protected virtual void ReleaseTemplateResources()
    {
        if (TextBox is not null)
        {
            TextBox.PreviewKeyDown -= TextBoxOnPreviewKeyDown;
            TextBox.TextChanged -= TextBoxOnTextChanged;
            TextBox.LostKeyboardFocus -= TextBoxOnLostKeyboardFocus;
        }

        if (SuggestionsList is not null)
        {
            SuggestionsList.SelectionChanged -= SuggestionsListOnSelectionChanged;
            SuggestionsList.PreviewKeyDown -= SuggestionsListOnPreviewKeyDown;
            SuggestionsList.LostKeyboardFocus -= SuggestionsListOnLostKeyboardFocus;
            SuggestionsList.PreviewMouseLeftButtonUp -= SuggestionsListOnPreviewMouseLeftButtonUp;
        }

        if (_isHwndHookSubscribed != true || PresentationSource.FromVisual(this) is not HwndSource source)
        {
            return;
        }

        source.RemoveHook(Hook);
        _isHwndHookSubscribed = false;
    }

    /// <summary>Raises <see cref="QuerySubmitted"/> with the text to search for.</summary>
    /// <param name="queryText">The text the user submitted.</param>
    protected virtual void OnQuerySubmitted(string queryText)
    {
        var args = new AutoSuggestBoxQuerySubmittedEventArgs(QuerySubmittedEvent, this) { QueryText = queryText };

        RaiseEvent(args);
    }

    /// <summary>Raises <see cref="SuggestionChosen"/> and can copy the suggestion's display text into the text box.</summary>
    /// <param name="selectedItem">The suggestion the user chose.</param>
    /// <remarks>To keep the current text, handle the event or disable <see cref="UpdateTextOnSelect"/>.</remarks>
    protected virtual void OnSuggestionChosen(object selectedItem)
    {
        var args = new AutoSuggestBoxSuggestionChosenEventArgs(SuggestionChosenEvent, this) { SelectedItem = selectedItem, };

        RaiseEvent(args);

        if (!UpdateTextOnSelect || args.Handled)
        {
            return;
        }

        UpdateTexBoxTextAfterSelection(selectedItem);
    }

    /// <summary>Raises <see cref="TextChanged"/> and filters suggestions for unhandled changes from user input.</summary>
    /// <param name="reason">What caused the text to change.</param>
    /// <param name="text">The text after the change.</param>
    protected virtual void OnTextChanged(AutoSuggestionBoxTextChangeReason reason, string text)
    {
        var args = new AutoSuggestBoxTextChangedEventArgs(TextChangedEvent, this) { Reason = reason, Text = text };

        RaiseEvent(args);

        if (args.Handled || args.Reason != AutoSuggestionBoxTextChangeReason.UserInput)
        {
            return;
        }

        DefaultFiltering(text);
    }

    /// <summary>Copies a changed dependency property value into the template text box.</summary>
    /// <param name="d">The suggestion box whose text property changed.</param>
    /// <param name="e">The change data, including the new text.</param>
    private static void TextPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var self = (AutoSuggestBox)d;
        var newText = (string)e.NewValue;

        if (self.TextBox is null)
        {
            return;
        }

        if (self.TextBox.Text == newText)
        {
            return;
        }

        self._isChangedTextOutSideOfTextBox = true;

        self.TextBox.SetCurrentValue(System.Windows.Controls.TextBox.TextProperty, newText);

        self._isChangedTextOutSideOfTextBox = false;
    }

    /// <summary>Closes suggestions on Escape, submits on Enter, or focuses the open list on Down Arrow.</summary>
    /// <param name="sender">The editable text box that received the keystroke.</param>
    /// <param name="e">The key event data.</param>
    private void TextBoxOnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key is Key.Escape)
        {
            SetCurrentValue(IsSuggestionListOpenProperty, false);

            return;
        }

        if (e.Key is Key.Enter)
        {
            SetCurrentValue(IsSuggestionListOpenProperty, false);

            OnQuerySubmitted(TextBox!.Text);

            return;
        }

        if (e.Key is not Key.Down || !IsSuggestionListOpen)
        {
            return;
        }

        _ = SuggestionsList?.Focus();
    }

    /// <summary>Closes suggestions unless keyboard focus moves from the text box to a list view.</summary>
    /// <param name="sender">The editable text box that lost focus.</param>
    /// <param name="e">The focus change data, including the new target.</param>
    private void TextBoxOnLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (e.NewFocus is ListView)
        {
            return;
        }

        SetCurrentValue(IsSuggestionListOpenProperty, false);
    }

    /// <summary>Reports the change, clears the selected suggestion and opens the list for user input.</summary>
    /// <param name="sender">The editable text box whose content changed.</param>
    /// <param name="e">The text change event data.</param>
    private void TextBoxOnTextChanged(object sender, TextChangedEventArgs e)
    {
        var changeReason = AutoSuggestionBoxTextChangeReason.UserInput;

        if (_changingTextAfterSuggestionChosen)
        {
            changeReason = AutoSuggestionBoxTextChangeReason.SuggestionChosen;
        }

        if (_isChangedTextOutSideOfTextBox)
        {
            changeReason = AutoSuggestionBoxTextChangeReason.ProgrammaticChange;
        }

        OnTextChanged(changeReason, TextBox!.Text);

        SuggestionsList?.SetCurrentValue(Selector.SelectedItemProperty, null);

        if (changeReason is not AutoSuggestionBoxTextChangeReason.UserInput)
        {
            return;
        }

        SetCurrentValue(IsSuggestionListOpenProperty, true);
    }

    /// <summary>Closes the suggestions popup unless keyboard focus moves to a list item.</summary>
    /// <param name="sender">The suggestions list that lost focus.</param>
    /// <param name="e">The focus change data, including the new target.</param>
    private void SuggestionsListOnLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (e.NewFocus is ListViewItem)
        {
            return;
        }

        SetCurrentValue(IsSuggestionListOpenProperty, false);
    }

    /// <summary>Closes the popup and chooses the selected suggestion when the user presses Enter.</summary>
    /// <param name="sender">The suggestions list that received the keystroke.</param>
    /// <param name="e">The key event data.</param>
    private void SuggestionsListOnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key is not Key.Enter)
        {
            return;
        }

        SetCurrentValue(IsSuggestionListOpenProperty, false);

        OnSelectedChanged(SuggestionsList!.SelectedItem);
    }

    /// <summary>Closes the popup on mouse release if the list has cleared its selection, then uses the last selected item if present.</summary>
    /// <param name="sender">The suggestions list that received the mouse event.</param>
    /// <param name="e">The mouse button release event data.</param>
    private void SuggestionsListOnPreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (SuggestionsList?.SelectedItem is not null)
        {
            return;
        }

        SetCurrentValue(IsSuggestionListOpenProperty, false);

        if (_selectedItem is null)
        {
            return;
        }

        OnSuggestionChosen(_selectedItem);
    }

    /// <summary>Processes a new suggestion selection. Clearing the selection has no effect.</summary>
    /// <param name="sender">The suggestions list whose selection changed.</param>
    /// <param name="e">The selection change event data.</param>
    private void SuggestionsListOnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (SuggestionsList?.SelectedItem is null)
        {
            return;
        }

        OnSelectedChanged(SuggestionsList.SelectedItem);
    }

    /// <summary>Closes the suggestions popup when the native window changes position or activation state.</summary>
    /// <param name="hwnd">The native window handle. The callback ignores it.</param>
    /// <param name="msg">The Windows message identifier.</param>
    /// <param name="wparam">The first native message argument. The callback ignores it.</param>
    /// <param name="lparam">The second native message argument. The callback ignores it.</param>
    /// <param name="handled">The message's handled flag. The callback leaves it unchanged.</param>
    /// <returns>A zero native result.</returns>
    private IntPtr Hook(IntPtr hwnd, int msg, IntPtr wparam, IntPtr lparam, ref bool handled)
    {
        _ = hwnd;
        _ = wparam;
        _ = lparam;
        if (!IsSuggestionListOpen)
        {
            return IntPtr.Zero;
        }

        if (((User32.WM)msg) is User32.WM.NCACTIVATE or User32.WM.WINDOWPOSCHANGED)
        {
            SetCurrentValue(IsSuggestionListOpenProperty, false);
        }

        return IntPtr.Zero;
    }

    /// <summary>Raises the chosen event and remembers the item after the list clears its selection.</summary>
    /// <param name="selectedObj">The item selected in the suggestions list.</param>
    private void OnSelectedChanged(object selectedObj)
    {
        OnSuggestionChosen(selectedObj);

        _selectedItem = selectedObj;
    }

    /// <summary>Copies the suggestion's display text into the text box as a selection change.</summary>
    /// <param name="selectedObj">The suggestion whose text replaces the editable text.</param>
    private void UpdateTexBoxTextAfterSelection(object selectedObj)
    {
        _changingTextAfterSuggestionChosen = true;

        TextBox?.SetCurrentValue(System.Windows.Controls.TextBox.TextProperty, GetStringFromObj(selectedObj));

        _changingTextAfterSuggestionChosen = false;
    }

    /// <summary>Shows items whose display text contains every space-separated search term, ignoring case.</summary>
    /// <param name="text">The search text. Empty text restores the full source list.</param>
    private void DefaultFiltering(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            SetCurrentValue(ItemsSourceProperty, OriginalItemsSource);

            return;
        }

        var suitableItems = new List<object?>();
        var splitText = text.ToLower().Split(' ');

        for (var i = 0; i < OriginalItemsSource.Count; i++)
        {
            var item = OriginalItemsSource[i];
            var itemText = GetStringFromObj(item!);

            var found = System.Array.TrueForAll(splitText, key => itemText!.Contains(key, StringComparison.OrdinalIgnoreCase));

            if (found)
            {
                suitableItems?.Add(item);
            }
        }

        SetCurrentValue(ItemsSourceProperty, suitableItems);
    }

    /// <summary>Finds display text from the named display property or the item's string representation.</summary>
    /// <param name="obj">The suggestion to display or compare during filtering.</param>
    /// <returns>The display text, or <see langword="null"/> if the item provides no string representation.</returns>
    private string? GetStringFromObj(object obj)
    {
        var text = string.Empty;

        // Maybe it needs some optimization?
        if (
            !string.IsNullOrEmpty(DisplayMemberPath)
            && obj.GetType().GetProperty(DisplayMemberPath)?.GetValue(obj) is string value)
        {
            text = value;
        }

        if (string.IsNullOrEmpty(text))
        {
            text = (obj as string) ?? obj.ToString();
        }

        return text;
    }
}
