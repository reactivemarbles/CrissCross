// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Checks core types given missing arguments, or values whose text is missing.</summary>
public sealed class NullInputTests
{
    /// <summary>Checks navigation results and requests reject missing parts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigationResults_RejectMissingParts()
    {
        using var model = new RecordingViewModel("model");
        using var view = new RecordingView();

        await Assert.That(() => new NavigationResolution(null!, view, null, null, NavigationType.New)).Throws<ArgumentNullException>();
        await Assert.That(() => new NavigationResolution(model, null!, null, null, NavigationType.New)).Throws<ArgumentNullException>();
        await Assert.That(static () => new NavigationResolution<RecordingViewModel, TypedView>(null!, new(), null, null, NavigationType.New)).Throws<ArgumentNullException>();
        await Assert.That(() => new NavigationResolution<RecordingViewModel, TypedView>(model, null!, null, null, NavigationType.New)).Throws<ArgumentNullException>();
        await Assert.That(static () => new NavigationRequest(NavigationSourceKind.View, null, null!, null, null, NavigationType.New, CancellationToken.None)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks a value without text shows as empty text instead of failing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ValueWithoutText_ShowsAsEmpty()
    {
        var value = new Described(null);
        var filter = new FilterDescriptor("key", "Name", FilterEditorKind.Custom, null, []);
        var property = new PropertyDescriptorModel("key", "Name", new() { Value = value });

        await Assert.That(filter.CreateDisplayText(FilterOperator.Equals, value)).IsEqualTo("Name equals ");
        await Assert.That(filter.HasChoices).IsFalse();
        await Assert.That(property.ValueDisplayText).IsEmpty();
        await Assert.That(property.HasValue).IsTrue();
        await Assert.That(property.WithValue(" ").HasValue).IsFalse();
        await Assert.That(property.WithValue("text").HasValue).IsTrue();
        await Assert.That(property.WithValue(null).HasValue).IsFalse();
        await Assert.That(new FilterDescriptor("key", "Name", FilterEditorKind.Custom).HasChoices).IsFalse();
        await Assert.That(new FilterDescriptor("key", "Name", FilterEditorKind.Custom, null, [value]).HasChoices).IsTrue();
    }

    /// <summary>Checks an empty list of streams reports no match, and a later list with a match reports one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnyMatch_FollowsTheLatestList()
    {
        using var lists = new Signal<IEnumerable<IObservable<int>>>();
        using var silent = new Signal<int>();
        using var one = new StateSignal<int>(1);
        var results = new List<bool>();
        using var subscription = lists.AnyMatch(static value => value == 1).Subscribe(results.Add);

        lists.OnNext([]);
        lists.OnNext([silent]);
        lists.OnNext([one]);

        await Assert.That(results.SequenceEqual([false, true])).IsTrue();
    }

    /// <summary>Checks an event subscription removes its handler once, however often it is disposed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EventSubscription_RemovesItsHandlerOnce()
    {
        var removals = 0;
        var subscription = new EventSignal.EventSubscription<EventHandler>(_ => removals++, static (_, _) => { });

        subscription.Dispose();
        subscription.Dispose();

        await Assert.That(removals).IsEqualTo(1);
    }

    /// <summary>A view for a known view model type.</summary>
    private sealed class TypedView : IViewFor<RecordingViewModel>
    {
        /// <inheritdoc/>
        public RecordingViewModel? ViewModel { get; set; }

        /// <inheritdoc/>
        object? IViewFor.ViewModel
        {
            get => ViewModel;
            set => ViewModel = value as RecordingViewModel;
        }
    }

    /// <summary>An object that shows as the given text.</summary>
    /// <param name="text">The text, which may be missing.</param>
    private sealed class Described(string? text)
    {
        /// <inheritdoc/>
        public override string? ToString() => text;
    }
}
