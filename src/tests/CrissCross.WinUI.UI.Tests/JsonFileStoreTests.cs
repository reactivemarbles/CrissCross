// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Net;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Storage;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Storage;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the files of a <see cref="JsonFileStore"/>.</summary>
[System.Diagnostics.DebuggerDisplay("{_folder}")]
public sealed class JsonFileStoreTests : IDisposable
{
    /// <summary>The identifier used by most tests.</summary>
    private const string Id = "window";

    /// <summary>The folder that a test writes to. It does not exist at first.</summary>
    private readonly string _folder = Path.Combine(Path.GetTempPath(), $"crisscross-winui-settings-{Guid.NewGuid():N}");

    /// <inheritdoc />
    public void Dispose()
    {
        if (!Directory.Exists(_folder))
        {
            return;
        }

        Directory.Delete(_folder, recursive: true);
    }

    /// <summary>A value is read back with its type, and its name is found in any case.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(5)]
    [Arguments(5L)]
    [Arguments(1.5D)]
    [Arguments(double.NaN)]
    [Arguments(double.PositiveInfinity)]
    [Arguments("text \"quoted\"")]
    [Arguments(true)]
    [Arguments(DayOfWeek.Friday)]
    [Arguments(null)]
    public async Task SetData_KeepsTheValueAndItsType(object? value)
    {
        var store = new JsonFileStore(_folder);

        store.SetData(Id, new Dictionary<string, object?> { ["Setting"] = value });
        var saved = store.GetData(Id);

        await Assert.That(saved.ContainsKey("SETTING")).IsTrue();
        await Assert.That(Equals(saved["setting"], value)).IsTrue();
    }

    /// <summary>A network address is saved as text and read back as an address.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task SetData_KeepsANetworkAddress()
    {
        var store = new JsonFileStore(_folder);

        store.SetData(Id, new Dictionary<string, object?> { ["Server"] = IPAddress.Loopback });

        await Assert.That(store.GetData(Id)["Server"]).IsEqualTo(IPAddress.Loopback);
    }

    /// <summary>A second save replaces the first one.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task SetData_ReplacesTheFile()
    {
        var store = new JsonFileStore(_folder);

        store.SetData(Id, new Dictionary<string, object?> { ["Old"] = "a long text that is not left over" });
        store.SetData(Id, new Dictionary<string, object?> { ["New"] = true });

        await Assert.That(string.Join(" ", store.GetData(Id).Keys)).IsEqualTo("New");
    }

    /// <summary>A missing name or missing values are refused.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task SetData_WithoutData_Throws()
    {
        var store = new JsonFileStore(_folder);

        await Assert.That(() => store.SetData(null!, new Dictionary<string, object?>())).Throws<ArgumentNullException>();
        await Assert.That(() => store.SetData(Id, null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Before the first save there are no identifiers, and there is nothing to clear.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Store_WithoutAFolder_IsEmpty()
    {
        var store = new JsonFileStore(_folder);

        await Assert.That(store.ListIds()).IsEmpty();
        await Assert.That(store.GetData(Id)).IsEmpty();
        await Assert.That(() => store.ClearData(Id)).ThrowsNothing();
        await Assert.That(store.ClearAll).ThrowsNothing();
    }

    /// <summary>Identifiers are listed until they are cleared one at a time or together.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ClearedIds_AreNoLongerListed()
    {
        var store = new JsonFileStore(_folder);
        var values = new Dictionary<string, object?>();
        store.SetData("first", values);
        store.SetData("second", values);
        store.SetData("third", values);

        store.ClearData("second");
        store.ClearData("never saved");
        await Assert.That(string.Join(" ", store.ListIds().Order())).IsEqualTo("first third");

        store.ClearAll();
        await Assert.That(store.ListIds()).IsEmpty();
    }

    /// <summary>An entry that cannot be read does not lose the entries around it.</summary>
    /// <param name="entry">The JSON of the entry.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("7")]
    [Arguments("""{ "Value": 1 }""")]
    [Arguments("""{ "Name": 3, "Value": 1 }""")]
    [Arguments("""{ "Name": "", "Value": 1 }""")]
    [Arguments("""{ "Name": "bad" }""")]
    [Arguments("""{ "Name": "bad", "Type": "System.Int32", "Value": "text" }""")]
    public async Task GetData_SkipsAnUnreadableEntry(string entry)
    {
        await WriteAsync($$"""[{ "Name": "before", "Value": 1 }, {{entry}}, { "Name": "after", "Value": "end" }]""");

        var saved = new JsonFileStore(_folder).GetData(Id);

        await Assert.That(saved["before"]).IsEqualTo(1L);
        await Assert.That(saved["after"]).IsEqualTo("end");
        await Assert.That(saved.TryGetValue("bad", out var bad) ? bad : null).IsNull();
    }

    /// <summary>A file that is damaged or not a list has no settings.</summary>
    /// <param name="json">The text of the file.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("{}")]
    [Arguments("")]
    [Arguments("[{")]
    public async Task GetData_OfAnUnusableFile_IsEmpty(string json)
    {
        await WriteAsync(json);

        await Assert.That(new JsonFileStore(_folder).GetData(Id)).IsEmpty();
    }

    /// <summary>Writes a settings file.</summary>
    /// <param name="json">The text of the file.</param>
    /// <returns>The completion of the write.</returns>
    private async Task WriteAsync(string json)
    {
        _ = Directory.CreateDirectory(_folder);
        await File.WriteAllTextAsync(Path.Combine(_folder, $"{Id}.json"), json);
    }
}
