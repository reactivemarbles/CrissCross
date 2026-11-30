// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat;

namespace CrissCross.Tests;

/// <summary>Tests how routed view hosts register and receive navigation requests.</summary>
public partial class ViewModelRoutedViewHostMixinsTests
{
    /// <summary>The contract used to select the profile registration.</summary>
    private const string ProfileContract = "profile";

    /// <summary>The visual frame name, distinct from its logical navigation host name.</summary>
    private const string VisualFrameName = "NavigationFrame";

    /// <summary>Provides the expected history count after two navigation entries are recorded.</summary>
    private const int ExpectedTwoItemHistoryCount = 2;

    /// <summary>The time in milliseconds allowed for navigation notifications to arrive.</summary>
    private const int ObservablePropagationDelayMilliseconds = 100;

    /// <summary>Tracks the last sequence number assigned to a unique host name.</summary>
    private static int _testCounter;

    /// <summary>Serves as the navigation key for the registered destination view model.</summary>
    private interface INavigationTargetViewModel
    {
        /// <summary>Gets a label that identifies the view model returned by the registry.</summary>
        string NavigationScope { get; }
    }

    /// <summary>Identifies the registered destination view in the navigation registry.</summary>
    private interface INavigationTargetView
    {
        /// <summary>Gets a label that identifies the view returned by the registry.</summary>
        string ViewScope { get; }
    }

    /// <summary>Represents a navigation key with no registration.</summary>
    private interface IUnregisteredNavigationKey
    {
        /// <summary>Gets the label associated with the unregistered key.</summary>
        string Key { get; }
    }

    /// <summary>Leaves the shared navigation registry intact because each test uses its own host name.</summary>
    /// <returns>An already completed task.</returns>
    [Before(HookType.Test)]
    public Task Setup()
    {
        // Note: We don't clear static dictionaries as it causes test isolation issues
        // Each test should use unique host names to avoid conflicts
        return Task.CompletedTask;
    }

    /// <summary>Verifies that the host generic navigation shim resolves and forwards a registered view model.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Navigate_GenericHostShim_ResolvesRegisteredViewModel()
    {
        var parameter = new NavigationParameter("generic-host");
        var expectedViewModel = new TestViewModel();
        var viewHost = new TestViewModelRoutedViewHost();
        RegisterTestViewModel(expectedViewModel, ProfileContract);

        viewHost.Navigate(
            new NavigationKeyRequest<TestViewModel> { Options = new NavigationRequestOptions { Contract = ProfileContract, Parameter = parameter }, });

        var testHost = viewHost;
        await Assert.That(ReferenceEquals(testHost.LastViewModel, expectedViewModel)).IsTrue();
        await Assert.That(testHost.LastContract).IsEqualTo(ProfileContract);
        await Assert.That(ReferenceEquals(testHost.LastParameter, parameter)).IsTrue();
    }

    /// <summary>Verifies that the host generic reset shim resolves a view model and clears history.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task NavigateAndReset_GenericHostShim_ResolvesRegisteredViewModelAndClearsHistory()
    {
        var parameter = new NavigationParameter("generic-reset");
        var expectedViewModel = new TestViewModel();
        var testHost = new TestViewModelRoutedViewHost();
        IViewModelRoutedViewHost viewHost = testHost;
        testHost.NavigationStack.Add(typeof(TestHostedViewModel));
        RegisterTestViewModel(expectedViewModel, ProfileContract);

        viewHost.NavigateAndReset(
            new NavigationKeyRequest<TestViewModel> { Options = new NavigationRequestOptions { Contract = ProfileContract, Parameter = parameter }, });

        await Assert.That(testHost.NavigationStack.Count).IsEqualTo(1);
        await Assert.That(ReferenceEquals(testHost.LastViewModel, expectedViewModel)).IsTrue();
        await Assert.That(testHost.LastContract).IsEqualTo(ProfileContract);
        await Assert.That(ReferenceEquals(testHost.LastParameter, parameter)).IsTrue();
    }

    /// <summary>Verifies that the host generic navigation shim rejects a null host.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Navigate_GenericHostShimWithNullHost_ThrowsArgumentNullException()
    {
        IViewModelRoutedViewHost? viewHost = null;

        await Assert
            .That(() => viewHost!.Navigate(new NavigationKeyRequest<TestViewModel>()))
            .Throws<ArgumentNullException>();
    }

    /// <summary>Verifies that the host generic reset shim rejects a null host.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task NavigateAndReset_GenericHostShimWithNullHost_ThrowsArgumentNullException()
    {
        IViewModelRoutedViewHost? viewHost = null;

        await Assert
            .That(() => viewHost!.NavigateAndReset(new NavigationKeyRequest<TestViewModel>()))
            .Throws<ArgumentNullException>();
    }

    /// <summary>Verifies that the host generic navigation shim rejects an unregistered view model.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Navigate_GenericHostShimWithUnregisteredViewModel_ThrowsInvalidOperationException()
    {
        var viewHost = new TestViewModelRoutedViewHost();
        AppLocator.CurrentMutable.UnregisterAll<TestHostedViewModel>();

        await Assert
            .That(() => viewHost.Navigate(new NavigationKeyRequest<TestHostedViewModel>()))
            .Throws<InvalidOperationException>();
    }

    /// <summary>Verifies that the host generic reset shim rejects an unregistered view model.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task NavigateAndReset_GenericHostShimWithUnregisteredViewModel_ThrowsInvalidOperationException()
    {
        var viewHost = new TestViewModelRoutedViewHost();
        AppLocator.CurrentMutable.UnregisterAll<TestHostedViewModel>();

        await Assert
            .That(() => viewHost.NavigateAndReset(new NavigationKeyRequest<TestHostedViewModel>()))
            .Throws<InvalidOperationException>();
    }

    /// <summary>Verifies that registration stores the supplied host under the requested name.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task SetMainNavigationHost_RegistersHost()
    {
        // Arrange
        var hostName = GetUniqueHostName();
        using var setNav = new TestSetNavigationViewModel(hostName);
        var viewHost = new TestViewModelRoutedViewHost(hostName);

        // Act
        setNav.SetMainNavigationHost(viewHost);

        // Assert
        await Assert.That(ViewModelRoutedViewHostMixins.NavigationHost.ContainsKey(hostName)).IsTrue();
        await Assert.That(ViewModelRoutedViewHostMixins.NavigationHost[hostName]).IsEqualTo(viewHost);
    }

    /// <summary>Verifies that a logical host name registers even when the visual host name differs.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task SetMainNavigationHost_RegistersLogicalHostNameAlias()
    {
        // Arrange
        var hostName = GetUniqueHostName();
        using var setNav = new TestSetNavigationViewModel(string.Empty);
        var viewHost = new TestViewModelRoutedViewHost(VisualFrameName, hostName) { RequiresSetup = true };

        // Act
        setNav.SetMainNavigationHost(viewHost);

        // Assert
        await Assert.That(ViewModelRoutedViewHostMixins.NavigationHost.ContainsKey(hostName)).IsTrue();
        await Assert.That(ViewModelRoutedViewHostMixins.NavigationHost[hostName]).IsEqualTo(viewHost);
        await Assert.That(ViewModelRoutedViewHostMixins.NavigationHost[VisualFrameName]).IsEqualTo(viewHost);
        await Assert.That(viewHost.SetupCallCount).IsEqualTo(1);
    }

    /// <summary>Verifies that an owning navigation name controls the host setup identity when a visual frame name is shared.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task SetMainNavigationHost_WithOwnerNameAndSharedFrameName_UsesOwnerHostNameForSetupIdentity()
    {
        // Arrange
        var hostName = GetUniqueHostName();
        using var setNav = new TestSetNavigationViewModel(hostName);
        var viewHost = new TestViewModelRoutedViewHost(VisualFrameName, VisualFrameName) { RequiresSetup = true };

        // Act
        setNav.SetMainNavigationHost(viewHost);

        // Assert
        await Assert.That(viewHost.HostName).IsEqualTo(hostName);
        await Assert.That(viewHost.Name).IsEqualTo(VisualFrameName);
        await Assert.That(ViewModelRoutedViewHostMixins.NavigationHost[hostName]).IsEqualTo(viewHost);
        await Assert.That(ViewModelRoutedViewHostMixins.NavigationHost[VisualFrameName]).IsEqualTo(viewHost);
        await Assert.That(viewHost.SetupCallCount).IsEqualTo(1);
    }

    /// <summary>Verifies that setup notifications use the logical host name when it differs from the view name.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task WhenSetup_WithLogicalHostNameAlias_NotifiesSubscriber()
    {
        // Arrange
        var hostName = GetUniqueHostName();
        var observed = false;
        using var vm = new TestViewModel(hostName);
        using var setNav = new TestSetNavigationViewModel(string.Empty);
        using var subscription = vm.WhenSetup().Subscribe(value => observed = value);
        var viewHost = new TestViewModelRoutedViewHost(VisualFrameName, hostName);

        // Act
        setNav.SetMainNavigationHost(viewHost);
        await Task.Delay(ObservablePropagationDelayMilliseconds);

        // Assert
        await Assert.That(observed).IsTrue();
    }

    /// <summary>Verifies that registration throws an argument exception when the navigation owner is null.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task SetMainNavigationHost_ThrowsWhenSetNavigationIsNull()
    {
        // Arrange
        TestSetNavigationViewModel? setNav = null;
        var viewHost = new TestViewModelRoutedViewHost();

        // Act & Assert
        await Assert.That(() => setNav!.SetMainNavigationHost(viewHost)).Throws<ArgumentNullException>();
    }

    /// <summary>Verifies that registration throws an argument exception when the host is null.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task SetMainNavigationHost_ThrowsWhenViewHostIsNull()
    {
        // Arrange
        var setNav = new TestSetNavigationViewModel();
        TestViewModelRoutedViewHost? viewHost = null;

        // Act & Assert
        await Assert.That(() => setNav.SetMainNavigationHost(viewHost!)).Throws<ArgumentNullException>();
    }

    /// <summary>Verifies that registering a replacement host under the same name removes the stale host from that route.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task SetMainNavigationHost_ReplacesExistingHostForSameKey()
    {
        // Arrange
        var hostName = GetUniqueHostName();
        using var setNav = new TestSetNavigationViewModel(hostName);
        var staleHost = new TestViewModelRoutedViewHost(hostName);
        var replacementHost = new TestViewModelRoutedViewHost(hostName);

        // Act
        setNav.SetMainNavigationHost(staleHost);
        setNav.SetMainNavigationHost(replacementHost);

        // Assert - recreated shells/windows must not keep navigating through stale hosts.
        await Assert.That(ViewModelRoutedViewHostMixins.NavigationHost[hostName]).IsEqualTo(replacementHost);
    }

    /// <summary>Verifies that unregistering one visual host leaves another logical host usable.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task UnregisterNavigationHost_WithTwoLogicalHosts_RemovesOnlyDisposedHost()
    {
        // Arrange
        var firstHostName = GetUniqueHostName();
        var secondHostName = GetUniqueHostName();
        using var firstSetup = new TestSetNavigationViewModel(string.Empty);
        using var secondSetup = new TestSetNavigationViewModel(string.Empty);
        using var hostedNavigation = new TestHostedViewModel();
        var firstHost = new TestViewModelRoutedViewHost(VisualFrameName, firstHostName);
        var secondHost = new TestViewModelRoutedViewHost(VisualFrameName, secondHostName);
        RegisterTestViewModel(new(secondHostName));
        firstSetup.SetMainNavigationHost(firstHost);
        secondSetup.SetMainNavigationHost(secondHost);
        firstHost.NavigationStack.Add(typeof(TestViewModel));
        secondHost.NavigationStack.Add(typeof(TestHostedViewModel));

        // Act
        ViewModelRoutedViewHostMixins.UnregisterNavigationHost(firstHost);
        hostedNavigation.NavigateToView(
            new NavigationKeyRequest<TestViewModel> { Options = new NavigationRequestOptions { HostName = secondHostName }, });

        // Assert
        await Assert.That(ViewModelRoutedViewHostMixins.NavigationHost.ContainsKey(firstHostName)).IsFalse();
        await Assert.That(ViewModelRoutedViewHostMixins.ResultNavigating.ContainsKey(firstHostName)).IsFalse();
        await Assert.That(ViewModelRoutedViewHostMixins.WhenSetupSubjects.ContainsKey(firstHostName)).IsFalse();
        await Assert.That(ViewModelRoutedViewHostMixins.CurrentViewDisposable.ContainsKey(firstHostName)).IsFalse();
        await Assert.That(ViewModelRoutedViewHostMixins.NavigationHost[secondHostName]).IsEqualTo(secondHost);
        await Assert.That(ViewModelRoutedViewHostMixins.NavigationHost[VisualFrameName]).IsEqualTo(secondHost);
        await Assert.That(firstHost.NavigationStack.Count).IsEqualTo(1);
        await Assert.That(secondHost.NavigationStack.Count).IsEqualTo(ExpectedTwoItemHistoryCount);
    }

    /// <summary>Verifies that unregistering a stale host does not remove a replacement registered under the same name.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task UnregisterNavigationHost_WithReplacementHost_DoesNotRemoveReplacement()
    {
        // Arrange
        var hostName = GetUniqueHostName();
        using var setup = new TestSetNavigationViewModel(hostName);
        using var hostedNavigation = new TestHostedViewModel();
        var staleHost = new TestViewModelRoutedViewHost(hostName);
        var replacementHost = new TestViewModelRoutedViewHost(hostName);
        RegisterTestViewModel(new(hostName));
        setup.SetMainNavigationHost(staleHost);
        setup.SetMainNavigationHost(replacementHost);

        // Act
        ViewModelRoutedViewHostMixins.UnregisterNavigationHost(staleHost);
        hostedNavigation.NavigateToView(
            new NavigationKeyRequest<TestViewModel> { Options = new NavigationRequestOptions { HostName = hostName }, });

        // Assert
        await Assert.That(ViewModelRoutedViewHostMixins.NavigationHost[hostName]).IsEqualTo(replacementHost);
        await Assert.That(replacementHost.NavigationStack.Count).IsEqualTo(1);
        await Assert.That(staleHost.NavigationStack.Count).IsEqualTo(0);
    }

    /// <summary>Verifies that clearing history removes all entries from the host named by the view model.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ClearHistory_WithIUseNavigation_ClearsHostHistory()
    {
        // Arrange
        var hostName = GetUniqueHostName();
        using var vm = new TestViewModel(hostName);
        using var setNav = new TestSetNavigationViewModel(hostName);
        var viewHost = new TestViewModelRoutedViewHost(hostName);
        setNav.SetMainNavigationHost(viewHost);
        viewHost.NavigationStack.Add(typeof(TestViewModel));
        viewHost.NavigationStack.Add(typeof(TestHostedViewModel));
        viewHost.NavigationStack.Add(typeof(TestViewModel));

        // Act
        vm.ClearHistory();

        // Assert
        await Assert.That(viewHost.NavigationStack.Count).IsEqualTo(0);
    }

    /// <summary>Verifies that clearing history fails when the view model names an unregistered host.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ClearHistory_WithIUseNavigation_ThrowsWhenSpecificHostNotRegistered()
    {
        // Arrange
        var hostName = GetUniqueHostName();
        var vm = new TestViewModel(hostName);

        // Act & Assert
        await Assert.That(() => vm.ClearHistory()).Throws<Exception>();
    }

    /// <summary>Verifies that clearing history throws an argument exception when the view model is null.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ClearHistory_WithIUseNavigation_ThrowsWhenVmIsNull()
    {
        // Arrange
        TestViewModel? vm = null;

        // Act & Assert
        await Assert.That(() => vm!.ClearHistory()).Throws<ArgumentNullException>();
    }

    /// <summary>Verifies that clearing history with an explicit host name removes all entries from that host.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ClearHistory_WithIUseHostedNavigation_ClearsHostHistory()
    {
        // Arrange
        var hostName = GetUniqueHostName();
        using var vm = new TestHostedViewModel();
        using var setNav = new TestSetNavigationViewModel(hostName);
        var viewHost = new TestViewModelRoutedViewHost(hostName);
        setNav.SetMainNavigationHost(viewHost);
        viewHost.NavigationStack.Add(typeof(TestViewModel));
        viewHost.NavigationStack.Add(typeof(TestHostedViewModel));

        // Act
        vm.ClearHistory(hostName);

        // Assert
        await Assert.That(viewHost.NavigationStack.Count).IsEqualTo(0);
    }

    /// <summary>Verifies that clearing history fails when the explicit host name has no registration.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ClearHistory_WithIUseHostedNavigation_ThrowsWhenSpecificHostNotRegistered()
    {
        // Arrange
        var hostName = GetUniqueHostName();
        var vm = new TestHostedViewModel();

        // Act & Assert
        await Assert.That(() => vm.ClearHistory(hostName)).Throws<Exception>();
    }

    /// <summary>Verifies that clearing history by host name also removes the only entry in that host's history.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ClearHistory_WithIUseHostedNavigation_ClearsSpecifiedHost()
    {
        // Arrange
        var hostName = GetUniqueHostName();
        using var vm = new TestHostedViewModel();
        using var setNav = new TestSetNavigationViewModel(hostName);
        var viewHost = new TestViewModelRoutedViewHost(hostName);
        setNav.SetMainNavigationHost(viewHost);
        viewHost.NavigationStack.Add(typeof(TestViewModel));

        // Act
        vm.ClearHistory(hostName);

        // Assert
        await Assert.That(viewHost.NavigationStack.Count).IsEqualTo(0);
    }

    /// <summary>Verifies that backward navigation removes the newest entry from the host named by the view model.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task NavigateBack_WithIUseNavigation_NavigatesBack()
    {
        // Arrange
        var hostName = GetUniqueHostName();
        var vm = new TestViewModel(hostName);
        using var setNav = new TestSetNavigationViewModel(hostName);
        var viewHost = new TestViewModelRoutedViewHost(hostName);
        setNav.SetMainNavigationHost(viewHost);
        viewHost.NavigationStack.Add(typeof(TestViewModel));
        viewHost.NavigationStack.Add(typeof(TestViewModel));

        // Act
        ((IUseNavigation)vm).NavigateBack();

        // Assert
        await Assert.That(viewHost.NavigationStack.Count).IsEqualTo(1);
    }

    /// <summary>Verifies that backward navigation fails when the view model names an unregistered host.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task NavigateBack_WithIUseNavigation_ThrowsWhenSpecificHostNotRegistered()
    {
        // Arrange
        var hostName = GetUniqueHostName();
        var vm = new TestViewModel(hostName);

        // Act & Assert
        await Assert.That(() => ((IUseNavigation)vm).NavigateBack()).Throws<Exception>();
    }

    /// <summary>Verifies that backward navigation throws an argument exception when the view model is null.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task NavigateBack_WithIUseNavigation_ThrowsWhenVmIsNull()
    {
        // Arrange
        TestViewModel? vm = null;

        // Act & Assert
        await Assert.That(() => ((IUseNavigation)vm!).NavigateBack()).Throws<ArgumentNullException>();
    }

    /// <summary>Verifies that backward navigation removes the newest entry from the explicitly named host.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task NavigateBack_WithIUseHostedNavigation_NavigatesBack()
    {
        // Arrange
        var hostName = GetUniqueHostName();
        var vm = new TestHostedViewModel();
        using var setNav = new TestSetNavigationViewModel(hostName);
        var viewHost = new TestViewModelRoutedViewHost(hostName);
        setNav.SetMainNavigationHost(viewHost);
        viewHost.NavigationStack.Add(typeof(TestViewModel));
        viewHost.NavigationStack.Add(typeof(TestViewModel));

        // Act
        _ = vm.NavigateBack(hostName);

        // Assert
        await Assert.That(viewHost.NavigationStack.Count).IsEqualTo(1);
    }

    /// <summary>Verifies that backward navigation fails when the explicit host name has no registration.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task NavigateBack_WithIUseHostedNavigation_ThrowsWhenSpecificHostNotRegistered()
    {
        // Arrange
        var hostName = GetUniqueHostName();
        var vm = new TestHostedViewModel();

        // Act & Assert
        await Assert.That(() => vm.NavigateBack(hostName)).Throws<Exception>();
    }

    /// <summary>Verifies that a typed request adds the registered destination type to the named host's history.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task NavigateToView_WithIUseNavigation_Navigates()
    {
        // Arrange
        var hostName = GetUniqueHostName();
        var vm = new TestViewModel(hostName);
        using var setNav = new TestSetNavigationViewModel(hostName);
        var viewHost = new TestViewModelRoutedViewHost(hostName);
        RegisterTestViewModel(new(hostName));
        setNav.SetMainNavigationHost(viewHost);

        // Act
        ((IUseNavigation)vm).NavigateToView(new NavigationKeyRequest<TestViewModel>());

        // Assert
        await Assert.That(viewHost.NavigationStack.Count).IsEqualTo(1);
        await Assert.That(viewHost.NavigationStack[0]).IsEqualTo(typeof(TestViewModel));
    }
}
