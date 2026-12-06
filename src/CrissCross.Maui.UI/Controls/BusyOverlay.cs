// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls.Shapes;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#else
namespace CrissCross.Maui.UI.Controls;
#endif

/// <summary>Shows a busy layer over part of a page while work runs. The content underneath keeps its layout.</summary>
[System.Diagnostics.DebuggerDisplay("BusyOverlay: {Operation}")]
public class BusyOverlay : ContentView
{
    /// <summary>Bindable property for <see cref="Operation"/>.</summary>
    public static readonly BindableProperty OperationProperty = BindableProperty.Create(
        nameof(Operation),
        typeof(BusyOperation),
        typeof(BusyOverlay),
        propertyChanged: static (bindable, _, newValue) => OnOperationChanged(bindable, newValue));

    /// <summary>Bindable property for <see cref="IsBusy"/>.</summary>
    public static readonly BindableProperty IsBusyProperty = BindableProperty.Create(
        nameof(IsBusy),
        typeof(bool),
        typeof(BusyOverlay),
        propertyChanged: static (bindable, _, _) => ((BusyOverlay)bindable).RefreshAccessibility());

    /// <summary>The space between items inside the busy card.</summary>
    private const double CardSpacing = 8;

    /// <summary>The largest width of the busy card.</summary>
    private const double CardMaximumWidth = 420;

    /// <summary>The space inside the edges of the busy card.</summary>
    private const double CardPadding = 20;

    /// <summary>The corner radius of the busy card.</summary>
    private const double CardCornerRadius = 12;

    /// <summary>The space between the overlay edges and the busy card.</summary>
    private const double OverlayPadding = 16;

    /// <summary>The width and height of the activity indicator.</summary>
    private const double ActivitySize = 44;

    /// <summary>The font size of the operation title.</summary>
    private const double TitleFontSize = 16;

    /// <summary>The smallest width of the cancel button.</summary>
    private const double CancelButtonMinimumWidth = 96;

    /// <summary>The accessibility text used when the control is not busy.</summary>
    private const string IdleDescription = "Idle";

    /// <summary>The title used when the operation has no title.</summary>
    private const string FallbackTitle = "Working";

    /// <summary>The resource key for the accent color.</summary>
    private const string AccentColorResourceKey = "CrissCrossAccentColor";

    /// <summary>The resource key for the color of text on accent surfaces.</summary>
    private const string AccentTextColorResourceKey = "CrissCrossAccentTextColor";

    /// <summary>The resource key for the muted text color.</summary>
    private const string MutedTextColorResourceKey = "CrissCrossMutedTextColor";

    /// <summary>The resource key for the color of the layer that dims the covered content.</summary>
    private const string OverlayColorResourceKey = "CrissCrossOverlayColor";

    /// <summary>The resource key for the card background color.</summary>
    private const string SurfaceColorResourceKey = "CrissCrossSurfaceColor";

    /// <summary>The resource key for the main text color.</summary>
    private const string TextColorResourceKey = "CrissCrossTextColor";

    /// <summary>The activity indicator of the default template, or <see langword="null"/> before the template is created.</summary>
    private ActivityIndicator? _activity;

    /// <summary>Initializes a new instance of the <see cref="BusyOverlay"/> class.</summary>
    public BusyOverlay()
    {
        ControlTemplate = new(CreateDefaultTemplate);
        RefreshAccessibility();
    }

    /// <summary>Gets or sets the busy operation that the overlay shows, or <see langword="null"/> for none.</summary>
    /// <remarks>Setting this property also sets <see cref="IsBusy"/> to match whether the new operation is active. A null operation clears it.</remarks>
    public BusyOperation? Operation
    {
        get => (BusyOperation?)GetValue(OperationProperty);
        set => SetValue(OperationProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the busy layer is visible. The layer blocks input to the content underneath.</summary>
    public bool IsBusy
    {
        get => (bool)GetValue(IsBusyProperty);
        set => SetValue(IsBusyProperty, value);
    }

    /// <summary>Updates the busy state and accessibility text when the operation changes.</summary>
    /// <param name="bindable">The control whose operation changed. Other object types are ignored.</param>
    /// <param name="newValue">The new operation, which may be null.</param>
    private static void OnOperationChanged(BindableObject bindable, object newValue)
    {
        if (bindable is not BusyOverlay overlay)
        {
            return;
        }

        overlay.SetValue(IsBusyProperty, newValue is BusyOperation { IsActive: true });
        overlay.RefreshAccessibility();
    }

    /// <summary>Creates the centered card that shows the busy details.</summary>
    /// <param name="activity">The activity indicator.</param>
    /// <param name="progress">The progress bar.</param>
    /// <param name="title">The title label.</param>
    /// <param name="message">The message label.</param>
    /// <param name="cancelButton">The cancel button.</param>
    /// <returns>The busy card.</returns>
    private static Border CreateBusyCard(
        ActivityIndicator activity,
        ProgressBar progress,
        Label title,
        Label message,
        Button cancelButton)
    {
        var content = new VerticalStackLayout { Spacing = CardSpacing };
        content.Children.Add(activity);
        content.Children.Add(progress);
        content.Children.Add(title);
        content.Children.Add(message);
        content.Children.Add(cancelButton);

        var shape = new RoundRectangle { CornerRadius = new(CardCornerRadius) };

        var card = new Border { HorizontalOptions = LayoutOptions.Center };
        card.MaximumWidthRequest = CardMaximumWidth;
        card.Padding = new(CardPadding);
        card.StrokeShape = shape;
        card.VerticalOptions = LayoutOptions.Center;
        card.Content = content;
        card.SetDynamicResource(VisualElement.BackgroundColorProperty, SurfaceColorResourceKey);
        return card;
    }

    /// <summary>Creates the default template, which shows the content with a blocking layer on top while busy.</summary>
    /// <returns>The root layout of the template.</returns>
    private Grid CreateDefaultTemplate()
    {
        var operation = Operation;
        var isDeterminate = operation?.IsDeterminate == true;
        var isCancellable = operation?.IsCancellable == true;
        var message = operation?.Message ?? string.Empty;
        var title = string.IsNullOrWhiteSpace(operation?.Title) ? FallbackTitle : operation!.Title;
        var presenter = new ContentPresenter();
        var activity = CreateActivityIndicator(isDeterminate);
        var progress = CreateProgressBar(operation, isDeterminate);
        var titleLabel = CreateTitleLabel(title);
        var messageLabel = CreateMessageLabel(message);
        var cancelButton = CreateCancelButton(operation, isCancellable);
        var card = CreateBusyCard(activity, progress, titleLabel, messageLabel, cancelButton);
        var root = new Grid();
        root.Children.Add(presenter);
        root.Children.Add(CreateBlockingOverlay(card));
        return root;
    }

    /// <summary>Creates the spinning activity indicator, used when the amount of progress is unknown.</summary>
    /// <param name="isDeterminate"><see langword="true"/> when the operation reports how much is done; otherwise, <see langword="false"/>.</param>
    /// <returns>The activity indicator.</returns>
    private ActivityIndicator CreateActivityIndicator(bool isDeterminate)
    {
        var activity = new ActivityIndicator { HeightRequest = ActivitySize };
        activity.HorizontalOptions = LayoutOptions.Center;
        activity.IsRunning = IsBusy && !isDeterminate;
        activity.IsVisible = !isDeterminate;
        activity.WidthRequest = ActivitySize;
        activity.SetDynamicResource(ActivityIndicator.ColorProperty, AccentColorResourceKey);
        activity.SetBinding(
            ActivityIndicator.IsVisibleProperty,
            new Binding(
                $"{nameof(Operation)}.{nameof(BusyOperation.IsDeterminate)}",
                converter: InvertedBooleanConverter.Instance,
                source: this));
        _activity = activity;
        return activity;
    }

    /// <summary>Creates the progress bar, used when the operation reports how much is done.</summary>
    /// <param name="operation">The current operation, or <see langword="null"/>.</param>
    /// <param name="isDeterminate"><see langword="true"/> to show the progress bar at first; otherwise, <see langword="false"/>.</param>
    /// <returns>The progress bar.</returns>
    private ProgressBar CreateProgressBar(BusyOperation? operation, bool isDeterminate)
    {
        var progress = new ProgressBar { HorizontalOptions = LayoutOptions.Fill };
        progress.IsVisible = isDeterminate;
        progress.Progress = operation?.Progress ?? 0D;
        progress.SetDynamicResource(ProgressBar.ProgressColorProperty, AccentColorResourceKey);
        progress.SetBinding(
            ProgressBar.IsVisibleProperty,
            new Binding($"{nameof(Operation)}.{nameof(BusyOperation.IsDeterminate)}", source: this));

        var progressBinding = new Binding($"{nameof(Operation)}.{nameof(BusyOperation.Progress)}", source: this);
        progressBinding.FallbackValue = 0D;
        progressBinding.TargetNullValue = 0D;
        progress.SetBinding(ProgressBar.ProgressProperty, progressBinding);
        return progress;
    }

    /// <summary>Creates the operation title label.</summary>
    /// <param name="title">The initial operation title.</param>
    /// <returns>The title label.</returns>
    private Label CreateTitleLabel(string title)
    {
        var label = new Label { FontAttributes = FontAttributes.Bold };
        label.FontSize = TitleFontSize;
        label.HorizontalTextAlignment = TextAlignment.Center;
        label.Text = title;
        label.SetDynamicResource(Label.TextColorProperty, TextColorResourceKey);

        var textBinding = new Binding($"{nameof(Operation)}.{nameof(BusyOperation.Title)}", source: this);
        textBinding.FallbackValue = FallbackTitle;
        textBinding.TargetNullValue = FallbackTitle;
        label.SetBinding(Label.TextProperty, textBinding);
        return label;
    }

    /// <summary>Creates the optional operation message label.</summary>
    /// <param name="message">The initial operation message.</param>
    /// <returns>The message label.</returns>
    private Label CreateMessageLabel(string message)
    {
        var label = new Label { HorizontalTextAlignment = TextAlignment.Center };
        label.IsVisible = !string.IsNullOrWhiteSpace(message);
        label.Text = message;
        label.SetDynamicResource(Label.TextColorProperty, MutedTextColorResourceKey);

        var messageBinding = new Binding($"{nameof(Operation)}.{nameof(BusyOperation.Message)}", source: this);
        messageBinding.FallbackValue = string.Empty;
        messageBinding.TargetNullValue = string.Empty;
        label.SetBinding(Label.TextProperty, messageBinding);
        var visibilityBinding = new Binding(
            $"{nameof(Operation)}.{nameof(BusyOperation.Message)}",
            converter: HasTextConverter.Instance,
            source: this);
        label.SetBinding(
            Label.IsVisibleProperty,
            visibilityBinding);
        return label;
    }

    /// <summary>Creates the optional operation cancel button.</summary>
    /// <param name="operation">The current operation, or <see langword="null"/>.</param>
    /// <param name="isCancellable"><see langword="true"/> to show the button at first; otherwise, <see langword="false"/>.</param>
    /// <returns>The cancel button.</returns>
    private Button CreateCancelButton(BusyOperation? operation, bool isCancellable)
    {
        var button = new Button { Command = operation?.CancelCommand };
        button.HorizontalOptions = LayoutOptions.Center;
        button.IsVisible = isCancellable;
        button.MinimumWidthRequest = CancelButtonMinimumWidth;
        button.Text = "Cancel";
        button.SetDynamicResource(Button.BackgroundColorProperty, AccentColorResourceKey);
        button.SetDynamicResource(Button.TextColorProperty, AccentTextColorResourceKey);
        button.SetBinding(
            Button.CommandProperty,
            new Binding($"{nameof(Operation)}.{nameof(BusyOperation.CancelCommand)}", source: this));
        button.SetBinding(
            Button.IsVisibleProperty,
            new Binding($"{nameof(Operation)}.{nameof(BusyOperation.IsCancellable)}", source: this));
        return button;
    }

    /// <summary>Creates the overlay layer that blocks covered content while busy.</summary>
    /// <param name="card">The busy card.</param>
    /// <returns>The blocking overlay layer.</returns>
    private Grid CreateBlockingOverlay(Border card)
    {
        var overlay = new Grid { HorizontalOptions = LayoutOptions.Fill };
        overlay.InputTransparent = false;
        overlay.IsVisible = IsBusy;
        overlay.Padding = new(OverlayPadding);
        overlay.VerticalOptions = LayoutOptions.Fill;
        overlay.Children.Add(card);
        overlay.SetDynamicResource(VisualElement.BackgroundColorProperty, OverlayColorResourceKey);
        overlay.SetBinding(IsVisibleProperty, new Binding(nameof(IsBusy), source: this));
        return overlay;
    }

    /// <summary>Updates the activity indicator and the accessibility description to match the busy state.</summary>
    private void RefreshAccessibility()
    {
        if (_activity is not null)
        {
            _activity.IsRunning = IsBusy && Operation?.IsDeterminate != true;
        }

        if (!IsBusy)
        {
            SemanticProperties.SetDescription(this, IdleDescription);
            return;
        }

        var operation = Operation;
        var title = string.IsNullOrWhiteSpace(operation?.Title) ? FallbackTitle : operation!.Title;
        var message = operation?.Message;
        var description = string.IsNullOrWhiteSpace(message) ? title : $"{title} {message}";
        SemanticProperties.SetDescription(this, description);
    }

    /// <summary>Converts text to a visibility value that is <see langword="true"/> when the text is not blank.</summary>
    private sealed class HasTextConverter : IValueConverter
    {
        /// <summary>Gets the shared converter instance.</summary>
        internal static readonly HasTextConverter Instance = new();

        /// <inheritdoc />
        public object Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture) =>
            !string.IsNullOrWhiteSpace(value as string);

        /// <inheritdoc />
        public object ConvertBack(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture) =>
            throw new NotSupportedException();
    }

    /// <summary>Converts <see langword="true"/> to <see langword="false"/> and any other value to <see langword="true"/>.</summary>
    private sealed class InvertedBooleanConverter : IValueConverter
    {
        /// <summary>Gets the shared converter instance.</summary>
        internal static readonly InvertedBooleanConverter Instance = new();

        /// <inheritdoc />
        public object Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture) =>
            value is not true;

        /// <inheritdoc />
        public object ConvertBack(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture) =>
            throw new NotSupportedException();
    }
}
