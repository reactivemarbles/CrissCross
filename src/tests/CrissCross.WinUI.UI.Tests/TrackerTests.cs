// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how a <see cref="Tracker"/> restores and saves settings.</summary>
public sealed class TrackerTests
{
    /// <summary>The identifier of the tested settings.</summary>
    private const string Id = "main";

    /// <summary>The identifier of other settings.</summary>
    private const string OtherId = "second";

    /// <summary>The name of the setting with a default.</summary>
    private const string Width = nameof(TestSettings.Width);

    /// <summary>The name of the setting without a default.</summary>
    private const string Count = nameof(TestSettings.Count);

    /// <summary>The name of the enum setting.</summary>
    private const string Day = nameof(TestSettings.Day);

    /// <summary>A saved width.</summary>
    private const double SavedWidth = 640D;

    /// <summary>A saved count.</summary>
    private const int SavedCount = 7;

    /// <summary>Saved values are restored, and converted to the type of the setting.</summary>
    /// <param name="count">The saved count.</param>
    /// <param name="day">The saved day.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(SavedCount, DayOfWeek.Friday)]
    [Arguments((long)SavedCount, "Friday")]
    [Arguments("7", 5L)]
    public async Task Track_RestoresTheSavedValues(object count, object day)
    {
        var settings = new TestSettings(Id);

        new Tracker(CreateStore(count, day)).Track(settings);

        await Assert.That((settings.Width, settings.Count, settings.Day)).IsEqualTo((SavedWidth, SavedCount, DayOfWeek.Friday));
    }

    /// <summary>Without saved values, only settings with a default change.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Track_WithoutSavedValues_UsesTheDefaults()
    {
        var settings = new TestSettings(Id) { Width = SavedWidth, Count = SavedCount };

        new Tracker(new TestStore()).Track(settings);

        await Assert.That((settings.Width, settings.Count)).IsEqualTo((TestSettings.DefaultWidth, SavedCount));
    }

    /// <summary>A value that does not fit leaves its setting alone and does not stop the others.</summary>
    /// <param name="count">The saved count.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(null)]
    [Arguments("many")]
    [Arguments(long.MaxValue)]
    public async Task Track_WithAnUnusableValue_RestoresTheOthers(object? count)
    {
        var settings = new TestSettings(Id) { Count = 1 };

        new Tracker(CreateStore(count, DayOfWeek.Friday)).Track(settings);

        await Assert.That((settings.Width, settings.Count, settings.Day)).IsEqualTo((SavedWidth, 1, DayOfWeek.Friday));
    }

    /// <summary>The settings are saved at each change until the object closes. Other members are not saved.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Track_SavesUntilTheObjectCloses()
    {
        var store = new TestStore();
        var settings = new TestSettings(Id);
        new Tracker(store).Track(settings);
        await Assert.That(store.ListIds()).IsEmpty();

        settings.Count = SavedCount;
        settings.Change();
        await Assert.That(store.Read(Id, Count)).IsEqualTo(SavedCount);
        await Assert.That(store.Read(Id, Width)).IsEqualTo(TestSettings.DefaultWidth);
        await Assert.That(store.GetData(Id).ContainsKey(nameof(settings.Untracked))).IsFalse();

        settings.Close();
        settings.Count = 0;
        settings.Change();
        await Assert.That(store.Read(Id, Count)).IsEqualTo(SavedCount);
    }

    /// <summary>Registered accessors are used in place of reflection, also for the events.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Track_UsesRegisteredAccessors()
    {
        TestRegisteredSettings.Register();
        var store = new TestStore();
        var settings = new TestRegisteredSettings();

        new Tracker(store).Track(settings);
        await Assert.That(settings.Count).IsEqualTo(TestRegisteredSettings.DefaultCount);

        settings.Count = SavedCount;
        settings.Change();
        await Assert.That(store.Read(TestRegisteredSettings.StoreId, TestRegisteredSettings.CountName)).IsEqualTo(SavedCount);

        settings.Close();
        await Assert.That(settings.HandlerCount).IsEqualTo(0);
    }

    /// <summary>An object can choose its store name. Its type still shares one configuration.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Track_LetsTheObjectConfigureItself()
    {
        const string storeId = $"{TestAwareSettings.Prefix}.{Id}";
        var store = new TestStore();
        var settings = new TestAwareSettings(Id);

        new Tracker(store).Track(settings);
        settings.Change();
        await Assert.That(string.Join(" ", store.ListIds().Order())).IsEqualTo(storeId);
        await Assert.That(store.SaveCount).IsEqualTo(1);

        settings.Close();
        settings.Count = SavedCount;
        settings.Change();
        await Assert.That(store.Read(storeId, Count)).IsEqualTo(0);
    }

    /// <summary>All objects that are still tracked are saved together.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task PersistAll_SavesTheTrackedObjects()
    {
        var store = new TestStore();
        var tracker = new Tracker(store);
        var first = new TestSettings("first");
        var second = new TestSettings(OtherId);
        var stopped = new TestSettings("stopped");
        tracker.Track(first);
        tracker.Track(second);
        tracker.Track(stopped);

        tracker.StopTracking(stopped);
        tracker.StopTracking(new TestSettings("unknown"));
        tracker.PersistAll();

        await Assert.That(string.Join(" ", store.ListIds().Order())).IsEqualTo("first second");
        await Assert.That(stopped.Count).IsEqualTo(0);
    }

    /// <summary>The defaults replace the current values, whatever is saved.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ApplyDefaults_IgnoresTheSavedValues()
    {
        var settings = new TestSettings(Id) { Count = 1 };
        var tracker = new Tracker(CreateStore(SavedCount, DayOfWeek.Friday));

        tracker.ApplyDefaults(settings);
        await Assert.That((settings.Width, settings.Count)).IsEqualTo((TestSettings.DefaultWidth, 1));

        tracker.Apply(settings);
        await Assert.That((settings.Width, settings.Count)).IsEqualTo((SavedWidth, SavedCount));
    }

    /// <summary>Saved values are forgotten for one object or for all.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Forget_RemovesTheSavedValues()
    {
        var store = new TestStore();
        var tracker = new Tracker(store);
        var settings = new TestSettings(Id);
        tracker.Persist(settings);
        tracker.Persist(new TestSettings(OtherId));
        tracker.Persist(new TestSettings("third"));

        tracker.Forget(settings);
        await Assert.That(string.Join(" ", store.ListIds().Order())).IsEqualTo("second third");

        tracker.Forget(OtherId);
        await Assert.That(string.Join(" ", store.ListIds().Order())).IsEqualTo("third");

        tracker.ForgetAll();
        await Assert.That(store.ListIds()).IsEmpty();
    }

    /// <summary>A type has one configuration, and a derived type starts with a copy of it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Configure_CopiesTheBaseType()
    {
        var tracker = new Tracker(new TestStore());
        var configuration = tracker.Configure(typeof(TestSettings));
        _ = configuration.Properties<TestSettings>(static settings => new { settings.Untracked });

        var derived = tracker.Configure(typeof(TestAwareSettings));

        await Assert.That(tracker.Configure(new TrackingRequest<TestSettings>()).TrackedProperties)
            .IsSameReferenceAs(configuration.TrackedProperties);
        await Assert.That(derived.TargetType).IsEqualTo(typeof(TestAwareSettings));
        await Assert.That(derived.TrackedProperties.Keys).Contains(nameof(TestSettings.Untracked));
        await Assert.That(derived.TrackedProperties).IsNotSameReferenceAs(configuration.TrackedProperties);
    }

    /// <summary>A missing object or type is refused.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Configure_WithoutATarget_Throws()
    {
        var tracker = new Tracker(new TestStore());

        await Assert.That(() => tracker.Configure((object)null!)).Throws<ArgumentNullException>();
        await Assert.That(() => tracker.Configure((Type)null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Creates a store with saved values.</summary>
    /// <param name="count">The saved count.</param>
    /// <param name="day">The saved day.</param>
    /// <returns>The store.</returns>
    private static TestStore CreateStore(object? count, object day)
    {
        var store = new TestStore();
        store.SetData(Id, new Dictionary<string, object?> { [Width] = SavedWidth, [Count] = count, [Day] = day });
        return store;
    }
}
