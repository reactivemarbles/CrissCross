// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinForms;
#else
namespace CrissCross.WinForms;
#endif

/// <summary>Hosts WinForms navigation content.</summary>
/// <seealso cref="Form" />
/// <seealso cref="ISetNavigation" />
/// <seealso cref="IUseNavigation" />
[System.Diagnostics.DebuggerDisplay("NavigationForm: {NavigateBackIsEnabled}")]
public partial class NavigationForm : Form, ISetNavigation, IUseNavigation
{
    /// <summary>Stores the logical name used to route requests to this form.</summary>
    private string? _navigationHostName;

    /// <summary>Stores how the navigation frame fills or attaches to the form.</summary>
    private DockStyle _navigationFrameDock = DockStyle.Fill;

    /// <summary>Stores whether the form lets the user go back.</summary>
    private bool _navigateBackIsEnabled = true;

    /// <summary>Initializes a new instance of the <see cref="NavigationForm"/> class.</summary>
    public NavigationForm() => InitializeComponent();

    /// <summary>Gets or sets a value indicating whether the navigation frame accepts back requests.</summary>
    /// <value><see langword="true"/> to allow back requests, the default; otherwise, <see langword="false"/>.</value>
    [Category("CrissCross")]
    [Description("A value indicating if Navigating back is enabled.")]
    [Bindable(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [Localizable(true)]
    public bool NavigateBackIsEnabled
    {
        get => _navigateBackIsEnabled;
        set
        {
            _navigateBackIsEnabled = value;
            NavigationFrame.NavigateBackIsEnabled = _navigateBackIsEnabled;
        }
    }

    /// <summary>Gets or sets how the navigation frame docks inside the form.</summary>
    /// <value>The docking style. The default fills the form.</value>
    [Category("CrissCross")]
    [Description("A value indicating the dock style.")]
    [Bindable(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [Localizable(true)]
    public DockStyle NavigationFrameDock
    {
        get => _navigationFrameDock;
        set
        {
            _navigationFrameDock = value;
            NavigationFrame.Dock = _navigationFrameDock;
        }
    }

    /// <summary>Gets a stream that reports when the frame has an earlier entry in its navigation history.</summary>
    /// <value>The stream maps a null frame status to false. It does not report whether back navigation is enabled.</value>
    public IObservable<bool> CanNavigateBack => NavigationFrame.CanNavigateBackObservable.Select(static x => x == true);

    /// <summary>Gets or sets the stable routed navigation host name.</summary>
    /// <value>The name used to target this form. A blank name falls back to the form's control name.</value>
    [Category("CrissCross")]
    [Description("The logical navigation host name.")]
    [Bindable(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [Localizable(true)]
    public string? HostName
    {
        get => _navigationHostName ?? Name;
        set
        {
            _navigationHostName = string.IsNullOrWhiteSpace(value) ? null : value;
            NavigationFrame.HostName = ResolveNavigationHostName();
        }
    }

    /// <summary>Gets the frame that displays the active view and tracks the form's navigation history.</summary>
    public ViewModelRoutedViewHost NavigationFrame { get; } = new();

    /// <inheritdoc/>
    string? ISetNavigation.Name => HostName;

    /// <inheritdoc/>
    string? IUseNavigation.Name => HostName;

    /// <summary>Configures and attaches the navigation frame before raising the form's load event.</summary>
    /// <param name="e">The load event arguments.</param>
    protected override void OnLoad(EventArgs e)
    {
        SuspendLayout();
        var hostName = ResolveNavigationHostName();
        _navigationHostName = hostName;
        NavigationFrame.HostName = hostName;
        if (string.IsNullOrWhiteSpace(NavigationFrame.Name))
        {
            NavigationFrame.Name = hostName;
        }

        if (!DesignMode)
        {
            this.SetMainNavigationHost(NavigationFrame);
        }

        NavigationFrame.NavigateBackIsEnabled = NavigateBackIsEnabled;
        NavigationFrame.Dock = NavigationFrameDock;
        Controls.Add(NavigationFrame);
        ResumeLayout();
        base.OnLoad(e);
    }

    /// <summary>Chooses the configured name, the form name, or a generated name for this instance.</summary>
    /// <returns>A nonblank name for the navigation host.</returns>
    private string ResolveNavigationHostName()
    {
        if (!string.IsNullOrWhiteSpace(_navigationHostName))
        {
            return _navigationHostName!;
        }

        return !string.IsNullOrWhiteSpace(Name)
            ? Name
            : $"__crisscross_navhost_{nameof(NavigationForm)}_{RuntimeHelpers.GetHashCode(this):X8}";
    }
}
