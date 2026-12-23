// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Reflection;
using System.Reflection.Emit;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Storage;
#else
using CrissCross.Avalonia.UI.Storage;
#endif
using CsCheck;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks settings saved to JSON files come back as they were, and damaged files do no harm.</summary>
[System.Diagnostics.DebuggerDisplay("{_folder}")]
public sealed class JsonFileStorePropertyTests : IDisposable
{
    /// <summary>The store ID used by most tests.</summary>
    private const string Id = "window";

    /// <summary>The whole number stored after a damaged entry.</summary>
    private const long WholeNumber = 2;

    /// <summary>The fraction stored in a file.</summary>
    private const double Fraction = 1.5;

    /// <summary>The number of random settings files to save.</summary>
    private const int FileCount = 200;

    /// <summary>The most settings saved in one file.</summary>
    private const int MaximumSettings = 8;

    /// <summary>Makes a value of each kind an application is likely to save, with NaN and the infinities among them.</summary>
    private static readonly Gen<object?> Value = Gen.OneOf(
        Gen.Const((object?)null),
        Gen.Bool.Select(static value => (object?)value),
        Gen.Int.Select(static value => (object?)value),
        Gen.Long.Select(static value => (object?)value),
        Gen.Double.Select(static value => (object?)value),
        Gen.OneOf(double.NaN, double.PositiveInfinity, double.NegativeInfinity).Select(static value => (object?)value),
        Gen.String[Gen.Char['\0', '\ud7ff'], 0, MaximumSettings].Select(static value => (object?)value),
        Gen.Guid.Select(static value => (object?)value),
        Gen.DateTime.Select(static value => (object?)value),
        Gen.Enum<DayOfWeek>().Select(static value => (object?)value));

    /// <summary>The folder the test writes to.</summary>
    private readonly string _folder = Path.Combine(Path.GetTempPath(), $"crisscross-settings-{Guid.NewGuid():N}");

    /// <inheritdoc/>
    public void Dispose()
    {
        if (!Directory.Exists(_folder))
        {
            return;
        }

        Directory.Delete(_folder, recursive: true);
    }

    /// <summary>Checks every saved value is read back with the same type and value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SavedValues_AreReadBackUnchanged()
    {
        var store = new JsonFileStore(_folder);

        await Assert.That(() => Value.Array[0, MaximumSettings].Sample(
            values =>
            {
                Dictionary<string, object?> settings = [];
                for (var i = 0; i < values.Length; i++)
                {
                    settings[$"setting {i}"] = values[i];
                }

                store.SetData(Id, settings);
                var loaded = store.GetData(Id);
                foreach (var (name, value) in settings)
                {
                    if (!loaded.TryGetValue(name.ToUpperInvariant(), out var found) || !Equals(found, value))
                    {
                        return false;
                    }
                }

                return loaded.Count == settings.Count;
            },
            iter: FileCount,
            threads: 1)).ThrowsNothing();
    }

    /// <summary>Checks a file cut short or with changed characters never throws.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DamagedFile_NeverThrows()
    {
        var store = new JsonFileStore(_folder);
        store.SetData(Id, new Dictionary<string, object?> { ["Width"] = Fraction, ["Title"] = "main", ["Day"] = DayOfWeek.Friday, ["Empty"] = null });
        var path = Path.Combine(_folder, $"{Id}.json");
        var original = await File.ReadAllBytesAsync(path);

        await Assert.That(() => Gen.Select(Gen.Int[0, original.Length], Gen.Int[0, original.Length - 1], Gen.Byte).Sample(
            (length, position, value) =>
            {
                var damaged = original.AsSpan().ToArray();
                damaged[position] = value;
                File.WriteAllBytes(path, damaged.AsSpan(0, length));
                _ = store.GetData(Id);
            },
            iter: FileCount,
            threads: 1)).ThrowsNothing();
    }

    /// <summary>Checks one entry that cannot be read does not lose the entries around it.</summary>
    /// <param name="entry">The JSON of the entry.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("7")]
    [Arguments("""{ "Value": 1 }""")]
    [Arguments("""{ "Name": 3, "Value": 1 }""")]
    [Arguments("""{ "Name": "", "Value": 1 }""")]
    [Arguments("""{ "Name": "bad" }""")]
    [Arguments("""{ "Name": "\ud800", "Value": 1 }""")]
    [Arguments("""{ "Name": "bad", "Type": "\ud800", "Value": null }""")]
    [Arguments("""{ "Name": "bad", "Value": "\ud800" }""")]
    [Arguments("""{ "Name": "bad", "Value": { "\ud800": 1 } }""")]
    [Arguments("""{ "Name": "bad", "Type": "System.Int32", "Value": "text" }""")]
    [Arguments("""{ "Name": "bad", "Type": "System.Type", "Value": "text" }""")]
    [Arguments("""{ "Name": "bad", "Type": "System.Int32, System.Runtime, Version=abc", "Value": null }""")]
    public async Task UnreadableEntry_LeavesTheOthers(string entry)
    {
        var loaded = await LoadAsync($$"""[{ "Name": "before", "Value": 1 }, {{entry}}, { "Name": "after", "Value": 2 }]""");

        await Assert.That(loaded["before"]).IsEqualTo(1L);
        await Assert.That(loaded["after"]).IsEqualTo(WholeNumber);
        await Assert.That(loaded.TryGetValue("bad", out var bad) ? bad : null).IsNull();
    }

    /// <summary>Checks a value without a usable type is read by its JSON kind.</summary>
    /// <param name="type">The JSON of the type name.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("5")]
    [Arguments("\" \"")]
    [Arguments("\"Missing.Type\"")]
    public async Task UnknownType_IsReadByJsonKind(string type)
    {
        var loaded = await LoadAsync($$"""[{ "Name": "mixed", "Type": {{type}}, "Value": ["text", 1.5, true, false, null, { "inner": 2 }] }]""");

        var items = await Assert.That(loaded["mixed"]).IsTypeOf<List<object?>>();
        var inner = await Assert.That(items![^1]).IsTypeOf<Dictionary<string, object?>>();
        await Assert.That(items[..^1].SequenceEqual(["text", Fraction, true, false, null])).IsTrue();
        await Assert.That(inner!["inner"]).IsEqualTo(WholeNumber);
    }

    /// <summary>Checks a file that is missing, in use or not a list gives no settings.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnusableFile_GivesNoSettings()
    {
        var store = new JsonFileStore(_folder);
        await Assert.That(store.GetData(Id)).IsEmpty();
        await Assert.That(await LoadAsync("{}")).IsEmpty();

        await File.WriteAllTextAsync(Path.Combine(_folder, $"{Id}.json"), """[{ "Name": "held", "Value": 1 }]""");
        await using var held = new FileStream(Path.Combine(_folder, $"{Id}.json"), FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        await Assert.That(store.GetData(Id)).IsEmpty();
    }

    /// <summary>Checks IDs are listed, and removed one at a time or all together.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClearedIds_AreNoLongerListed()
    {
        var store = new JsonFileStore(_folder);
        await Assert.That(store.ListIds()).IsEmpty();
        store.SetData("first", new Dictionary<string, object?>());
        store.SetData("second", new Dictionary<string, object?>());
        store.SetData("third", new Dictionary<string, object?>());

        store.ClearData("second");
        store.ClearData("never saved");
        await Assert.That(store.ListIds()).IsEquivalentTo(["first", "third"]);

        store.ClearAll();
        await Assert.That(store.ListIds()).IsEmpty();
    }

    /// <summary>Checks the default folder uses the application's company and title when it has them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DefaultFolder_UsesCompanyAndTitle()
    {
        var application = typeof(JsonFileStorePropertyTests).Assembly;
        var unnamed = AssemblyBuilder.DefineDynamicAssembly(new("Unnamed"), AssemblyBuilderAccess.Run);
        var expected = Path.Combine(
            _folder,
            application.GetCustomAttribute<AssemblyCompanyAttribute>()!.Company,
            application.GetCustomAttribute<AssemblyTitleAttribute>()!.Title);

        await Assert.That(JsonFileStore.ConstructPath(_folder, application)).IsEqualTo(expected);
        await Assert.That(JsonFileStore.ConstructPath(_folder, unnamed)).IsEqualTo(_folder);
        await Assert.That(JsonFileStore.ConstructPath(_folder, application: null)).IsEqualTo(_folder);
        await Assert.That(new JsonFileStore().FolderPath).StartsWith(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData));
        await Assert.That(new JsonFileStore(perUser: false).FolderPath).StartsWith(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData));
    }

    /// <summary>Loads settings from hand-written JSON.</summary>
    /// <param name="json">The file's text.</param>
    /// <returns>The settings.</returns>
    private async Task<IDictionary<string, object?>> LoadAsync(string json)
    {
        _ = Directory.CreateDirectory(_folder);
        await File.WriteAllTextAsync(Path.Combine(_folder, $"{Id}.json"), json);
        return new JsonFileStore(_folder).GetData(Id);
    }
}
