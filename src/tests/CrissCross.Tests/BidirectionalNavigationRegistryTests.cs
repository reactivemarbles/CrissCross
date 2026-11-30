// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests for the platform-neutral bidirectional navigation registry and resolver.</summary>
[System.Diagnostics.DebuggerDisplay("{DebuggerDisplay,nq}")]
public class BidirectionalNavigationRegistryTests
{
    /// <summary>The contract name that selects the summary pairing.</summary>
    private const string SummaryContract = "summary";

    /// <summary>The contract name that selects the detail pairing.</summary>
    private const string DetailContract = "detail";

    /// <summary>Gets a debugger-safe representation of this test fixture.</summary>
    [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Verifies that view-first navigation preserves a supplied view and its compatible view model.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task NavigateView_WithSuppliedView_PreservesViewAndCompatibleViewModel()
    {
        var expectedViewModel = new CustomerPageViewModel();
        var expectedView = new CustomerPageView { ViewModel = expectedViewModel };
        var registry = new NavigationRegistry();
        _ = registry.Register(
            static _ => new CustomerPageViewModel(),
            static _ => new CustomerPageView());

        var result = await registry
            .CreateNavigator()
            .NavigateView(new ViewNavigationRequest<CustomerPageViewModel, CustomerPageView> { View = expectedView })
            .FirstAsync();

        await Assert.That(ReferenceEquals(result.View, expectedView)).IsTrue();
        await Assert.That(ReferenceEquals(result.ViewModel, expectedViewModel)).IsTrue();
        await Assert.That(ReferenceEquals(result.View.ViewModel, expectedViewModel)).IsTrue();
    }

    /// <summary>Verifies that generic view navigation rejects a null navigator.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task NavigateView_WithNullNavigator_ThrowsArgumentNullException()
    {
        IBidirectionalNavigator? navigator = null;

        await Assert
            .That(() => navigator!.NavigateView(new NavigationKeyRequest<ICustomerPageView>()))
            .Throws<ArgumentNullException>();
    }

    /// <summary>Verifies that generic view model navigation rejects a null navigator.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task NavigateViewModel_WithNullNavigator_ThrowsArgumentNullException()
    {
        IBidirectionalNavigator? navigator = null;

        await Assert
            .That(() => navigator!.NavigateViewModel(new NavigationKeyRequest<ICustomerPageViewModel>()))
            .Throws<ArgumentNullException>();
    }

    /// <summary>Verifies that navigation by a registered view model type creates its paired view.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Register_ViewModelAndView_AllowsViewModelTypeNavigationToResolveView()
    {
        var registry = new NavigationRegistry();
        _ = registry.Register(
            static _ => new CustomerPageViewModel(),
            static _ => new CustomerPageView());

        var result = await registry
            .CreateNavigator()
            .NavigateViewModel(new ViewModelNavigationRequest<CustomerPageViewModel, CustomerPageView>())
            .FirstAsync();

        await Assert.That(result.ViewModel is CustomerPageViewModel).IsTrue();
        await Assert.That(result.View is CustomerPageView).IsTrue();
        await Assert.That(ReferenceEquals(result.View.ViewModel, result.ViewModel)).IsTrue();
    }

    /// <summary>Verifies that navigation with an existing view model binds that instance to its paired view.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Register_ViewModelAndView_AllowsViewModelInstanceNavigationToResolveView()
    {
        var expectedViewModel = new CustomerPageViewModel();
        var registry = new NavigationRegistry();
        _ = registry.Register(
            static _ => new CustomerPageViewModel(),
            static _ => new CustomerPageView());

        var result = await registry
            .CreateNavigator()
            .NavigateViewModel(
                new ViewModelNavigationRequest<CustomerPageViewModel, CustomerPageView> { ViewModel = expectedViewModel, })
            .FirstAsync();

        await Assert.That(ReferenceEquals(result.ViewModel, expectedViewModel)).IsTrue();
        await Assert.That(ReferenceEquals(result.View.ViewModel, expectedViewModel)).IsTrue();
    }

    /// <summary>Verifies that a registered view model interface resolves to its concrete view.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Register_InterfaceKeys_AllowsViewModelInterfaceNavigationToResolveConcreteView()
    {
        var registry = new NavigationRegistry();
        _ = registry.Register(
            new NavigationRegistration<
                ICustomerPageViewModel,
                CustomerPageViewModel,
                ICustomerPageView,
                CustomerPageView
            >(static _ => new CustomerPageViewModel(), static _ => new CustomerPageView()));

        var result = await registry
            .CreateNavigator()
            .NavigateViewModel(new NavigationKeyRequest<ICustomerPageViewModel>())
            .FirstAsync();

        await Assert.That(result.ViewModel is CustomerPageViewModel).IsTrue();
        await Assert.That(result.View is CustomerPageView).IsTrue();
        await Assert.That(ReferenceEquals(result.View.ViewModel, result.ViewModel)).IsTrue();
    }

    /// <summary>Verifies that interface-based navigation preserves the concrete objects, contract and request parameter.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Register_InterfaceKeys_PreservesConcreteIdentityContractAndParameter()
    {
        var expectedViewModel = new CustomerPageViewModel();
        var expectedView = new CustomerPageView();
        var expectedParameter = new NavigationRequestParameter("customer-42");
        var registry = new NavigationRegistry();
        _ = registry.Register(
            new NavigationRegistration<
                ICustomerPageViewModel,
                CustomerPageViewModel,
                ICustomerPageView,
                CustomerPageView
            >(_ => expectedViewModel, _ => expectedView)
            { Contract = DetailContract, });

        var result = await registry
            .CreateNavigator()
            .NavigateViewModel(
                new NavigationKeyRequest<ICustomerPageViewModel> { Options = new NavigationRequestOptions { Contract = DetailContract, Parameter = expectedParameter }, })
            .FirstAsync();

        await Assert.That(ReferenceEquals(result.ViewModel, expectedViewModel)).IsTrue();
        await Assert.That(ReferenceEquals(result.View, expectedView)).IsTrue();
        await Assert.That(result.View.GetType()).IsEqualTo(typeof(CustomerPageView));
        await Assert.That(ReferenceEquals(expectedView.ViewModel, expectedViewModel)).IsTrue();
        await Assert.That(result.Contract).IsEqualTo(DetailContract);
        await Assert.That(ReferenceEquals(result.Parameter, expectedParameter)).IsTrue();
    }

    /// <summary>Verifies that navigation by a registered view type creates its paired view model.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Register_ViewAndViewModel_AllowsViewTypeNavigationToResolveViewModel()
    {
        var registry = new NavigationRegistry();
        _ = registry.Register(
            static _ => new CustomerPageViewModel(),
            static _ => new CustomerPageView());

        var result = await registry
            .CreateNavigator()
            .NavigateView(new ViewNavigationRequest<CustomerPageViewModel, CustomerPageView>())
            .FirstAsync();

        await Assert.That(result.ViewModel is CustomerPageViewModel).IsTrue();
        await Assert.That(result.View is CustomerPageView).IsTrue();
        await Assert.That(ReferenceEquals(result.View.ViewModel, result.ViewModel)).IsTrue();
    }

    /// <summary>Verifies that a registered view interface resolves to its concrete view model.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Register_ViewInterfaceKey_AllowsViewInterfaceNavigationToResolveConcreteViewModel()
    {
        var registry = new NavigationRegistry();
        _ = registry.Register(
            new NavigationRegistration<
                ICustomerPageViewModel,
                CustomerPageViewModel,
                ICustomerPageView,
                CustomerPageView
            >(static _ => new CustomerPageViewModel(), static _ => new CustomerPageView()));

        var result = await registry
            .CreateNavigator()
            .NavigateView(new NavigationKeyRequest<ICustomerPageView>())
            .FirstAsync();

        await Assert.That(result.ViewModel is CustomerPageViewModel).IsTrue();
        await Assert.That(result.View is CustomerPageView).IsTrue();
        await Assert.That(ReferenceEquals(result.View.ViewModel, result.ViewModel)).IsTrue();
    }

    /// <summary>Verifies that a view interface supplied at runtime resolves to its concrete view and view model.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task NavigateView_RuntimeInterfaceKey_ResolvesConcreteViewAndViewModel()
    {
        var expectedViewModel = new CustomerPageViewModel();
        var expectedView = new CustomerPageView();
        var expectedParameter = new NavigationRequestParameter("runtime-view-key");
        var viewKey = typeof(ICustomerPageView);
        var registry = new NavigationRegistry();
        _ = registry.Register(
            new NavigationRegistration<
                ICustomerPageViewModel,
                CustomerPageViewModel,
                ICustomerPageView,
                CustomerPageView
            >(_ => expectedViewModel, _ => expectedView)
            { Contract = DetailContract, });

        var result = await registry
            .CreateNavigator()
            .NavigateView(
                viewKey,
                new NavigationRequestOptions { Contract = DetailContract, Parameter = expectedParameter })
            .FirstAsync();

        await Assert.That(ReferenceEquals(result.ViewModel, expectedViewModel)).IsTrue();
        await Assert.That(ReferenceEquals(result.View, expectedView)).IsTrue();
        await Assert.That(result.ViewModel.GetType()).IsEqualTo(typeof(CustomerPageViewModel));
        await Assert.That(result.View.GetType()).IsEqualTo(typeof(CustomerPageView));
        await Assert.That(result.Contract).IsEqualTo(DetailContract);
        await Assert.That(ReferenceEquals(result.Parameter, expectedParameter)).IsTrue();
    }

    /// <summary>Verifies that two contracts for the same view model can select different views.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Register_SameViewModelWithTwoContracts_ResolvesContractSpecificView()
    {
        var registry = new NavigationRegistry();
        _ = registry.Register(
            static _ => new CustomerPageViewModel(),
            static _ => new CustomerSummaryView(),
            SummaryContract);
        _ = registry.Register(
            static _ => new CustomerPageViewModel(),
            static _ => new CustomerDetailView(),
            DetailContract);

        var summary = await registry
            .CreateNavigator()
            .NavigateViewModel(
                new ViewModelNavigationRequest<CustomerPageViewModel, CustomerSummaryView> { Options = new NavigationRequestOptions { Contract = SummaryContract }, })
            .FirstAsync();
        var detail = await registry
            .CreateNavigator()
            .NavigateViewModel(
                new ViewModelNavigationRequest<CustomerPageViewModel, CustomerDetailView> { Options = new NavigationRequestOptions { Contract = DetailContract }, })
            .FirstAsync();

        await Assert.That(summary.View is CustomerSummaryView).IsTrue();
        await Assert.That(detail.View is CustomerDetailView).IsTrue();
    }

    /// <summary>Verifies that two contracts for the same view can select different view models.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Register_SameViewWithTwoContracts_ResolvesContractSpecificViewModel()
    {
        var registry = new NavigationRegistry();
        _ = registry.Register(
            static _ => new CustomerSummaryViewModel(),
            static _ => new CustomerSummaryView(),
            SummaryContract);
        _ = registry.Register(
            static _ => new CustomerReadOnlyViewModel(),
            static _ => new CustomerReadOnlyView(),
            DetailContract);

        var summary = await registry
            .CreateNavigator()
            .NavigateView(
                new ViewNavigationRequest<CustomerSummaryViewModel, CustomerSummaryView> { Options = new NavigationRequestOptions { Contract = SummaryContract }, })
            .FirstAsync();
        var detail = await registry
            .CreateNavigator()
            .NavigateView(
                new ViewNavigationRequest<CustomerReadOnlyViewModel, CustomerReadOnlyView> { Options = new NavigationRequestOptions { Contract = DetailContract }, })
            .FirstAsync();

        await Assert.That(summary.ViewModel is CustomerSummaryViewModel).IsTrue();
        await Assert.That(detail.ViewModel is CustomerReadOnlyViewModel).IsTrue();
    }

    /// <summary>Verifies that a view model key and contract cannot register a second pairing.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Register_DuplicateViewModelKeyAndContract_ThrowsNavigationRegistrationException()
    {
        var registry = new NavigationRegistry();
        _ = registry.Register(
            static _ => new CustomerPageViewModel(),
            static _ => new CustomerPageView());

        var exception = await CaptureNavigationRegistrationException(() =>
        {
            _ = registry.Register(
                static _ => new CustomerPageViewModel(),
                static _ => new AlternateCustomerPageView());
        });

        await Assert.That(exception.SourceKind).IsEqualTo(NavigationSourceKind.ViewModel);
        await Assert.That(exception.ServiceType).IsEqualTo(typeof(CustomerPageViewModel));
    }

    /// <summary>Verifies that an unknown contract reports a resolution error with the known contracts.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Navigate_WithUnknownContract_ThrowsNavigationResolutionExceptionWithKnownContracts()
    {
        var registry = new NavigationRegistry();
        _ = registry.Register(
            static _ => new CustomerPageViewModel(),
            static _ => new CustomerSummaryView(),
            SummaryContract);

        var exception = await CaptureNavigationResolutionException(() =>
            registry
                .CreateNavigator()
                .NavigateViewModel(
                    new ViewModelNavigationRequest<CustomerPageViewModel, CustomerSummaryView> { Options = new NavigationRequestOptions { Contract = DetailContract }, })
                .FirstAsync());

        await Assert.That(exception.SourceKind).IsEqualTo(NavigationSourceKind.ViewModel);
        await Assert.That(exception.SourceKey).IsEqualTo(typeof(CustomerPageViewModel));
        await Assert.That(exception.Contract).IsEqualTo(DetailContract);
        await Assert.That(ContainsContract(exception.KnownContracts, SummaryContract)).IsTrue();
    }

    /// <summary>Verifies that cancelling navigation before resolution prevents both factories from running.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Navigate_CancellationBeforeResolution_DoesNotInvokeFactories()
    {
        var viewModelFactoryCalls = 0;
        var viewFactoryCalls = 0;
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        var registry = new NavigationRegistry();
        _ = registry.Register(
            _ =>
            {
                viewModelFactoryCalls++;
                return new CustomerPageViewModel();
            },
            _ =>
            {
                viewFactoryCalls++;
                return new CustomerPageView();
            });

        var exception = await CaptureOperationCanceledException(() =>
            registry
                .CreateNavigator()
                .NavigateViewModel(
                    new ViewModelNavigationRequest<CustomerPageViewModel, CustomerPageView> { Options = new NavigationRequestOptions { CancellationToken = cancellation.Token }, })
                .FirstAsync());

        await Assert.That(exception.CancellationToken).IsEqualTo(cancellation.Token);
        await Assert.That(viewModelFactoryCalls).IsEqualTo(0);
        await Assert.That(viewFactoryCalls).IsEqualTo(0);
    }

    /// <summary>Runs a registration expected to fail and captures its diagnostic exception.</summary>
    /// <param name="action">The registration to attempt.</param>
    /// <returns>A completed task containing the registration exception.</returns>
    /// <exception cref="InvalidOperationException">The registration unexpectedly succeeds.</exception>
    private static Task<NavigationRegistrationException> CaptureNavigationRegistrationException(Action action)
    {
        try
        {
            action();
        }
        catch (NavigationRegistrationException exception)
        {
            return Task.FromResult(exception);
        }

        throw new InvalidOperationException("Expected a navigation registration exception.");
    }

    /// <summary>Awaits a navigation expected to fail during resolution and captures its diagnostic exception.</summary>
    /// <param name="action">The asynchronous navigation to attempt.</param>
    /// <returns>A task containing the resolution exception.</returns>
    /// <exception cref="InvalidOperationException">The navigation unexpectedly succeeds.</exception>
    private static async Task<NavigationResolutionException> CaptureNavigationResolutionException(
        Func<Task<NavigationResolution<CustomerPageViewModel, CustomerSummaryView>>> action)
    {
        try
        {
            _ = await action();
        }
        catch (NavigationResolutionException exception)
        {
            return exception;
        }

        throw new InvalidOperationException("Expected a navigation resolution exception.");
    }

    /// <summary>Awaits a navigation expected to cancel and captures its cancellation exception.</summary>
    /// <param name="action">The asynchronous navigation to attempt.</param>
    /// <returns>A task containing the cancellation exception.</returns>
    /// <exception cref="InvalidOperationException">The navigation unexpectedly succeeds.</exception>
    private static async Task<OperationCanceledException> CaptureOperationCanceledException(
        Func<Task<NavigationResolution<CustomerPageViewModel, CustomerPageView>>> action)
    {
        try
        {
            _ = await action();
        }
        catch (OperationCanceledException exception)
        {
            return exception;
        }

        throw new InvalidOperationException("Expected an operation canceled exception.");
    }

    /// <summary>Checks whether a navigation contract is present without an iterator allocation.</summary>
    /// <param name="contracts">The contracts to inspect.</param>
    /// <param name="expectedContract">The contract to find.</param>
    /// <returns><see langword="true"/> when the contract is present; otherwise <see langword="false"/>.</returns>
    private static bool ContainsContract(IEnumerable<string?> contracts, string expectedContract)
    {
        foreach (var contract in contracts)
        {
            if (string.Equals(contract, expectedContract, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Supplies the concrete view model used for customer page navigation.</summary>
    private sealed class CustomerPageViewModel : RxObject, ICustomerPageViewModel
    {
        /// <summary>Gets the customer scope.</summary>
        public string CustomerScope => "Customer";
    }

    /// <summary>Supplies an alternate view model for the customer summary view.</summary>
    private sealed class CustomerSummaryViewModel : RxObject;

    /// <summary>Supplies the view model used in the read-only customer registration.</summary>
    private sealed class CustomerReadOnlyViewModel : RxObject;

    /// <summary>Supplies the default customer page view for the navigation registry tests.</summary>
    private class CustomerPageView : ICustomerPageView, IViewFor<CustomerPageViewModel>
    {
        /// <summary>Gets the view scope.</summary>
        public string ViewScope => "Customer";

        /// <summary>Gets or sets the customer page view model bound to the view.</summary>
        public CustomerPageViewModel? ViewModel { get; set; }

        object? IViewFor.ViewModel
        {
            get => ViewModel;
            set => ViewModel = (CustomerPageViewModel?)value;
        }
    }

    /// <summary>Supplies a distinct customer page view type for registration tests.</summary>
    private sealed class AlternateCustomerPageView : CustomerPageView;

    /// <summary>Accepts either customer page or customer summary view models for contract tests.</summary>
    private sealed class CustomerSummaryView : IViewFor<CustomerPageViewModel>, IViewFor<CustomerSummaryViewModel>
    {
        /// <summary>Gets or sets the active view model through a slot shared by both supported types.</summary>
        public object? ViewModel { get; set; }

        CustomerPageViewModel? IViewFor<CustomerPageViewModel>.ViewModel
        {
            get => (CustomerPageViewModel?)ViewModel;
            set => ViewModel = value;
        }

        CustomerSummaryViewModel? IViewFor<CustomerSummaryViewModel>.ViewModel
        {
            get => (CustomerSummaryViewModel?)ViewModel;
            set => ViewModel = value;
        }
    }

    /// <summary>Supplies the view selected by the customer detail contract.</summary>
    private sealed class CustomerDetailView : IViewFor<CustomerPageViewModel>
    {
        /// <summary>Gets or sets the customer page view model bound to the detail view.</summary>
        public CustomerPageViewModel? ViewModel { get; set; }

        object? IViewFor.ViewModel
        {
            get => ViewModel;
            set => ViewModel = (CustomerPageViewModel?)value;
        }
    }

    /// <summary>Supplies the view paired with the read-only customer view model.</summary>
    private sealed class CustomerReadOnlyView : IViewFor<CustomerReadOnlyViewModel>
    {
        /// <summary>Gets or sets the read-only customer view model bound to the view.</summary>
        public CustomerReadOnlyViewModel? ViewModel { get; set; }

        object? IViewFor.ViewModel
        {
            get => ViewModel;
            set => ViewModel = (CustomerReadOnlyViewModel?)value;
        }
    }

    /// <summary>Carries a test value through a navigation request.</summary>
    /// <param name="Value">The text carried with the request.</param>
    private sealed record NavigationRequestParameter(string Value);
}
