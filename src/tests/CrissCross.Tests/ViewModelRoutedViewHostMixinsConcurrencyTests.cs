// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.Tests;

/// <summary>Checks windows on different threads can share the registered navigation hosts.</summary>
public partial class ViewModelRoutedViewHostMixinsTests
{
    /// <summary>The number of threads that use the hosts together.</summary>
    private const int NavigationThreads = 8;

    /// <summary>The number of hosts that each thread registers.</summary>
    private const int HostsPerThread = 500;

    /// <summary>The longest wait for another thread.</summary>
    private static readonly TimeSpan OtherThreadTimeout = TimeSpan.FromSeconds(10);

    /// <summary>Checks hosts can be registered, found and removed by many threads, and none is left behind.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Hosts_CanBeUsedByManyThreads()
    {
        var before = ViewModelRoutedViewHostMixins.GetNavigationHosts().Length;
        var missing = 0;
        _ = Parallel.For(0, NavigationThreads, new ParallelOptions { MaxDegreeOfParallelism = NavigationThreads }, unused =>
        {
            for (var i = 0; i < HostsPerThread; i++)
            {
                var name = GetUniqueHostName();
                using TestSetNavigationViewModel owner = new(name);
                using TestViewModelRoutedViewHost host = new($"{name}View", name);
                owner.SetMainNavigationHost(host);
                var isFound = ViewModelRoutedViewHostMixins.TryGetNavigationHost(name, out var found) && ReferenceEquals(found, host);
                var hasRequests = ViewModelRoutedViewHostMixins.TryGetResultNavigating(name, out _);
                var isListed = Array.IndexOf(ViewModelRoutedViewHostMixins.GetNavigationHosts(), host) >= 0;
                ViewModelRoutedViewHostMixins.UnregisterNavigationHost(host);
                if (!isFound || !hasRequests || !isListed || ViewModelRoutedViewHostMixins.TryGetNavigationHost(name, out _))
                {
                    _ = Interlocked.Increment(ref missing);
                }
            }
        });

        await Assert.That(missing).IsEqualTo(0);
        await Assert.That(ViewModelRoutedViewHostMixins.GetNavigationHosts().Length).IsEqualTo(before);
    }

    /// <summary>Checks a view that waits for another thread while it is cleaned up does not block that thread from navigating.</summary>
    /// <param name="isUnregistered">Whether the host is removed, instead of moving to a new view.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task ViewCleanUp_DoesNotBlockOtherThreads(bool isUnregistered)
    {
        var name = GetUniqueHostName();
        using TestSetNavigationViewModel owner = new(name);
        using TestViewModelRoutedViewHost host = new(name);
        owner.SetMainNavigationHost(host);
        ViewModelNavigationEventArgs args = new(null, null, NavigationType.New, null, name);
        var isAnswered = false;
        var disposables = ViewModelRoutedViewHostMixins.GetCurrentViewDisposable(args);
        disposables.Add(new ActionDisposable(() => isAnswered = CanAnotherThreadFindHosts()));

        if (isUnregistered)
        {
            ViewModelRoutedViewHostMixins.UnregisterNavigationHost(host);
        }
        else
        {
            _ = ViewModelRoutedViewHostMixins.GetCurrentViewDisposable(args);
            ViewModelRoutedViewHostMixins.UnregisterNavigationHost(host);
        }

        await Assert.That(isAnswered).IsTrue();
    }

    /// <summary>Checks a subscriber that waits for another thread during set-up does not block that thread from navigating.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Setup_DoesNotBlockOtherThreads()
    {
        var name = GetUniqueHostName();
        using TestHostedViewModel viewModel = new();
        using TestSetNavigationViewModel owner = new(name);
        using TestViewModelRoutedViewHost host = new(name);
        owner.SetMainNavigationHost(host);
        List<bool> answers = [];
        using (viewModel.WhenSetup(name).Subscribe(unused => answers.Add(CanAnotherThreadFindHosts())))
        {
            answers.Clear();
            owner.SetMainNavigationHost(host);
        }

        ViewModelRoutedViewHostMixins.UnregisterNavigationHost(host);

        await Assert.That(answers.Count).IsGreaterThan(0);
        await Assert.That(answers.TrueForAll(static answer => answer)).IsTrue();
    }

    /// <summary>Looks up the hosts on another thread.</summary>
    /// <returns><see langword="true"/> when the other thread finished in time; otherwise, <see langword="false"/>.</returns>
    private static bool CanAnotherThreadFindHosts()
    {
        using ManualResetEventSlim finished = new();
        Thread other = new(() =>
        {
            _ = ViewModelRoutedViewHostMixins.GetNavigationHosts();
            finished.Set();
        })
        { IsBackground = true };
        other.Start();
        return finished.Wait(OtherThreadTimeout);
    }

    /// <summary>Runs an action when it is disposed.</summary>
    /// <param name="action">The action to run.</param>
    private sealed class ActionDisposable(Action action) : IDisposable
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Dispose() => action();
    }
}
