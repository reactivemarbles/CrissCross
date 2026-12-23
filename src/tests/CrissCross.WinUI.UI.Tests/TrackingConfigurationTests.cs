// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the options of a <see cref="Configuration.TrackingConfiguration{T}"/>.</summary>
public sealed class TrackingConfigurationTests
{
    /// <summary>The store name of the settings.</summary>
    private const string Id = "plain";

    /// <summary>The name of the width.</summary>
    private const string Width = nameof(TestPlainSettings.Width);

    /// <summary>The name of the count.</summary>
    private const string Count = nameof(TestPlainSettings.Count);

    /// <summary>The width before a change.</summary>
    private const double FirstWidth = 10D;

    /// <summary>The width after a change.</summary>
    private const double SecondWidth = 20D;

    /// <summary>A default for the width.</summary>
    private const double DefaultWidth = 5D;

    /// <summary>The store name can include the type and a namespace.</summary>
    /// <param name="name">The namespace.</param>
    /// <param name="includeType">Whether to include the type.</param>
    /// <param name="expected">The expected name, where an asterisk stands for the type.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(null, false, "plain")]
    [Arguments("page", false, "page.plain")]
    [Arguments(null, true, "[*]plain")]
    [Arguments("page", true, "[*]page.plain")]
    public async Task Id_CombinesTheParts(string? name, bool includeType, string expected)
    {
        var configuration = Create(new()).Id(static _ => Id, name, includeType);

        await Assert.That(configuration.GetStoreId(new TestPlainSettings()))
            .IsEqualTo(expected.Replace("*", typeof(TestPlainSettings).FullName, StringComparison.Ordinal));
    }

    /// <summary>Events that are chosen by name save the settings and end the tracking.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task PersistOn_SavesUntilTheStopEvent()
    {
        var store = new TestStore();
        var settings = new TestPlainSettings();
        Create(store)
            .PersistOn(static _ => nameof(TestPlainSettings.Changed))
            .StopTrackingOn(static _ => nameof(TestPlainSettings.Closed))
            .Track(settings);

        settings.Width = FirstWidth;
        settings.Change();
        settings.Close();
        settings.Width = SecondWidth;
        settings.Change();

        await Assert.That(store.Read(Id, Width)).IsEqualTo(FirstWidth);
    }

    /// <summary>Another object can save the settings.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task PersistOn_ListensToAnotherObject()
    {
        var store = new TestStore();
        var settings = new TestPlainSettings { Width = FirstWidth };
        var source = new TestPlainSettings();
        Create(store).PersistOn(static _ => nameof(TestPlainSettings.Changed), source).Track(settings);

        settings.Change();
        await Assert.That(store.ListIds()).IsEmpty();

        source.Change();
        await Assert.That(store.Read(Id, Width)).IsEqualTo(FirstWidth);
    }

    /// <summary>An event that the object does not have is reported.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task PersistOn_WithAnUnknownEvent_Throws() =>
        await Assert.That(static () => Create(new()).PersistOn(static _ => "Missing").Track(new())).Throws<ArgumentException>();

    /// <summary>Nothing is saved while the object does not allow it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task CanPersist_DecidesWhetherToSave()
    {
        var store = new TestStore();
        var configuration = Create(store).CanPersist(static settings => settings.Count > 0);

        configuration.Tracker!.Persist(new TestPlainSettings());
        await Assert.That(store.ListIds()).IsEmpty();

        configuration.Tracker.Persist(new TestPlainSettings { Count = 1 });
        await Assert.That(store.Read(Id, Count)).IsEqualTo(1);
    }

    /// <summary>A cancelled value is not restored. The other values are.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task WhenApplyingProperty_CanCancelAValue()
    {
        var store = new TestStore();
        store.SetData(Id, new Dictionary<string, object?> { [Width] = SecondWidth, [Count] = 1 });
        var applied = 0;
        var settings = new TestPlainSettings { Width = FirstWidth };

        Create(store)
            .WhenApplyingProperty(static (_, operation) => operation.Cancel = operation.Property == Width)
            .WhenAppliedState(_ => applied++)
            .Track(settings);

        await Assert.That((settings.Width, settings.Count, applied)).IsEqualTo((FirstWidth, 1, 1));
    }

    /// <summary>A cancelled value keeps what was saved before.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task WhenPersistingProperty_CanCancelAValue()
    {
        var store = new TestStore();
        store.SetData(Id, new Dictionary<string, object?> { [Width] = FirstWidth, [Count] = 0 });
        var saved = 0;
        var configuration = Create(store)
            .WhenPersistingProperty(static (_, operation) => operation.Cancel = operation.Property == Width)
            .WhenPersisted(_ => saved++);

        configuration.Tracker!.Persist(new TestPlainSettings { Width = SecondWidth, Count = 1 });

        await Assert.That(store.Read(Id, Width)).IsEqualTo(FirstWidth);
        await Assert.That(store.Read(Id, Count)).IsEqualTo(1);
        await Assert.That(saved).IsEqualTo(1);
    }

    /// <summary>A single setting can have its own name and a default.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Property_UsesTheNameAndTheDefault()
    {
        const string name = "Saved width";
        var store = new TestStore();
        var tracker = new Tracker(store);
        var configuration = tracker
            .Configure(new TrackingRequest<TestPlainSettings>())
            .Id(static _ => Id, null, false)
            .Property(static settings => settings.Width, DefaultWidth, name);
        var target = new TestPlainSettings();

        configuration.Track(target);
        await Assert.That(target.Width).IsEqualTo(DefaultWidth);

        target.Width = SecondWidth;
        tracker.Persist(target);
        await Assert.That(store.Read(Id, name)).IsEqualTo(SecondWidth);
    }

    /// <summary>A projection must name its settings.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Properties_WithoutAProjection_Throws() =>
        await Assert.That(static () => Create(new()).Properties(static settings => settings)).Throws<ArgumentException>();

    /// <summary>Creates a configuration that saves the width and the count.</summary>
    /// <param name="store">The store.</param>
    /// <returns>The configuration.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Configuration.TrackingConfiguration<TestPlainSettings> Create(TestStore store) =>
        new Tracker(store)
            .Configure(new TrackingRequest<TestPlainSettings>())
            .Id(static _ => Id, null, false)
            .Properties(static settings => new { settings.Width, settings.Count });
}
