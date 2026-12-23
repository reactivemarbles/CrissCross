// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using CrissCross.SourceGenerators;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace CrissCross.Tests;

/// <summary>Uses the accessors that the settings generator wrote for this project's types, and checks which types it leaves alone.</summary>
public sealed class TrackedTypeGeneratorTests
{
    /// <summary>The number of saved properties that <see cref="TrackedWindow"/> has, including its base type's.</summary>
    private const int TrackedPropertyCount = 5;

    /// <summary>The number of files expected when nothing is generated.</summary>
    private const int NoFiles = 0;

    /// <summary>The attributes, as the WPF package declares them.</summary>
    private const string Attributes =
        """
        using System;
        using CrissCross.WPF.UI.Configuration.Attributes;
        namespace CrissCross.WPF.UI.Configuration.Attributes
        {
            public sealed class TrackableAttribute : Attribute { }
            public sealed class TrackingIdAttribute : Attribute { }
            public sealed class PersistOnAttribute : Attribute { }
            public sealed class StopTrackingOnAttribute : Attribute { }
        }

        """;

    /// <summary>A type with one setting, whose name is a keyword.</summary>
    private const string Settings = "public class Settings { [Trackable] public int @class { get; set; } }";

    /// <summary>Checks the generated accessors read, write and describe the same members that reflection finds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Accessors_AgreeWithReflection()
    {
        var type = typeof(TrackedWindow);
        var target = new TrackedWindow();

        var registered = TrackedTypeRegistry.TryGet(type, out var accessors);

        await Assert.That(registered).IsTrue();
        await Assert.That(accessors!.ReadId!(target)).IsEqualTo("7");
        await Assert.That(accessors.Properties.Count).IsEqualTo(TrackedPropertyCount);
        foreach (var accessor in accessors.Properties)
        {
            var property = type.GetProperty(accessor.Name)!;
            var declared = property.GetCustomAttribute<DefaultValueAttribute>();
            await Assert.That(accessor.Type).IsEqualTo(property.PropertyType);
            await Assert.That(accessor.HasDefault).IsEqualTo(declared is not null);
            await Assert.That(accessor.DefaultValue).IsEqualTo(declared?.Value);
            var value = declared?.Value ?? (accessor.Type == typeof(string) ? "saved" : null);
            accessor.Setter(target, value);
            await Assert.That(property.GetValue(target)).IsEqualTo(value);
            await Assert.That(accessor.Getter(target)).IsEqualTo(value);
        }
    }

    /// <summary>Checks a generated event accessor subscribes and unsubscribes, whatever the event's signature.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EventAccessors_SubscribeAndUnsubscribe()
    {
        var target = new TrackedWindow();
        _ = TrackedTypeRegistry.TryGet(typeof(TrackedWindow), out var accessors);

        await Assert.That(CountCalls(accessors!.PersistEvents[0], target, target.Move)).IsEqualTo(1);
        await Assert.That(CountCalls(accessors.StopEvents[0], target, target.Close)).IsEqualTo(1);
        await Assert.That(accessors.PersistEvents[0].Name).IsEqualTo(nameof(TrackedWindow.Moved));
        await Assert.That(accessors.StopEvents[0].Name).IsEqualTo(nameof(TrackedShape.Closed));
    }

    /// <summary>Checks types that only reflection handles correctly are left to it.</summary>
    /// <param name="declaration">The type declaration.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("public class Generic<T> { [Trackable] public T? Value { get; set; } }")]
    [Arguments("public class Outer { private class Hidden { [Trackable] public int Value { get; set; } } }")]
    [Arguments("public class PrivateSetter { [Trackable] public int Value { get; private set; } }")]
    [Arguments("public class InitOnly { [Trackable] public int Value { get; init; } }")]
    [Arguments("public class ReadOnly { [Trackable] public int Value => 1; }")]
    [Arguments("public class WriteOnly { [Trackable] public int Value { set { } } }")]
    [Arguments("public class Static { [Trackable] public static int Value { get; set; } }")]
    [Arguments("public class Old { [Obsolete, Trackable] public int Value { get; set; } }")]
    [Arguments("public class Dynamic { [Trackable] public dynamic? Value { get; set; } }")]
    [Arguments("public class Indexed { [Trackable] public int this[int index] { get => index; set { } } }")]
    [Arguments("public class TwoIds { [TrackingId] public int First => 1; [TrackingId] public int Second => 2; }")]
    [Arguments("public class Converted { [Trackable, System.ComponentModel.DefaultValue(typeof(TimeSpan), \"1\")] public TimeSpan Value { get; set; } }")]
    [Arguments("public class NotFinite { [Trackable, System.ComponentModel.DefaultValue(double.NaN)] public double Value { get; set; } }")]
    [Arguments("public class NotFiniteSingle { [Trackable, System.ComponentModel.DefaultValue(float.PositiveInfinity)] public float Value { get; set; } }")]
    [Arguments("public delegate int Ask(); public class Answers { [PersistOn] public event Ask? Asked; public void Raise() => Asked?.Invoke(); }")]
    [Arguments("public delegate void Change(ref int value); public class ByRef { [PersistOn] public event Change? Changed; public void Raise(ref int value) => Changed?.Invoke(ref value); }")]
    [Arguments("public class Basis { public virtual int Value { get; set; } } public class Overrides : Basis { [Trackable] public override int Value { get; set; } }")]
    [Arguments("public struct Plain { [Trackable] public int Value { get; set; } }")]
    public async Task UnsupportedType_IsLeftToReflection(string declaration)
    {
        var (files, output) = Generate(Attributes + declaration, LanguageVersion.Latest);

        await Assert.That(files).IsEqualTo(NoFiles);
        await Assert.That(output.GetDiagnostics()).IsEmpty();
    }

    /// <summary>Checks nothing is generated for a language version without module initializers.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OldLanguageVersion_IsLeftToReflection()
    {
        const string Source =
            """
            using System;
            namespace CrissCross.WPF.UI.Configuration.Attributes
            {
                public sealed class TrackableAttribute : Attribute { }
                public class Settings { [Trackable] public int Value { get; set; } }
            }
            """;

        var (files, _) = Generate(Source, LanguageVersion.CSharp7_3);

        await Assert.That(files).IsEqualTo(NoFiles);
    }

    /// <summary>Checks a type marked with another package's attributes registers with the library that the package uses.</summary>
    /// <param name="library">The namespace of the package.</param>
    /// <param name="registry">The registry of its library.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("CrissCross.Reactive.WPF.UI", "global::CrissCross.Reactive.TrackedTypeRegistry.Register(")]
    [Arguments("CrissCross.WinUI.UI", "global::CrissCross.TrackedTypeRegistry.Register(")]
    [Arguments("CrissCross.Reactive.WinUI.UI", "global::CrissCross.Reactive.TrackedTypeRegistry.Register(")]
    public async Task OtherPackageAttributes_UseTheRegistryOfTheirLibrary(string library, string registry)
    {
        var source = (Attributes + Settings).Replace("CrissCross.WPF.UI", library, StringComparison.Ordinal);
        var driver = CreateDriver(LanguageVersion.Latest).RunGenerators(Compile(source, LanguageVersion.Latest));

        var text = driver.GetRunResult().GeneratedTrees[0].ToString();

        await Assert.That(text).Contains(registry);
    }

    /// <summary>Checks a setting whose name is a keyword gives code that compiles without warnings.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task KeywordName_Compiles()
    {
        var (files, output) = Generate(Attributes + Settings, LanguageVersion.Latest);

        await Assert.That(files).IsEqualTo(1);
        await Assert.That(output.GetDiagnostics()).IsEmpty();
    }

    /// <summary>Checks an edit elsewhere reuses the earlier output.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnrelatedEdit_ReusesTheOutput()
    {
        var compilation = Compile(Attributes + Settings, LanguageVersion.Latest);
        var driver = CreateDriver(LanguageVersion.Latest).RunGenerators(compilation);

        driver = driver.RunGenerators(compilation.AddSyntaxTrees(CSharpSyntaxTree.ParseText("internal sealed class Elsewhere;")));

        var reasons = new List<IncrementalStepRunReason>();
        foreach (var step in driver.GetRunResult().Results[0].TrackedSteps[TrackedTypeGenerator.ModelStep])
        {
            foreach (var (_, reason) in step.Outputs)
            {
                reasons.Add(reason);
            }
        }

        await Assert.That(reasons).IsNotEmpty();
        await Assert.That(reasons.TrueForAll(static reason => reason is IncrementalStepRunReason.Cached or IncrementalStepRunReason.Unchanged)).IsTrue();
    }

    /// <summary>Raises an event while a handler is attached, and again after it is removed.</summary>
    /// <param name="accessor">The event's accessor.</param>
    /// <param name="target">The object that raises it.</param>
    /// <param name="raise">Raises the event.</param>
    /// <returns>The number of times the handler ran.</returns>
    private static int CountCalls(TrackedEventAccessor accessor, object target, Action raise)
    {
        var calls = 0;
        var handler = accessor.CreateHandler(() => calls++);
        accessor.AddHandler(target, handler);
        raise();
        accessor.RemoveHandler(target, handler);
        raise();
        return calls;
    }

    /// <summary>Runs the generator.</summary>
    /// <param name="source">The source text.</param>
    /// <param name="version">The language version.</param>
    /// <returns>The number of generated files and the finished compilation.</returns>
    private static (int Files, Compilation Output) Generate(string source, LanguageVersion version)
    {
        var driver = CreateDriver(version).RunGeneratorsAndUpdateCompilation(Compile(source, version), out var output, out _);
        return (driver.GetRunResult().GeneratedTrees.Length, output);
    }

    /// <summary>Creates a driver that records its steps.</summary>
    /// <param name="version">The language version.</param>
    /// <returns>The driver.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static CSharpGeneratorDriver CreateDriver(LanguageVersion version) =>
        CSharpGeneratorDriver.Create(
            [new TrackedTypeGenerator().AsSourceGenerator()],
            parseOptions: new(version),
            driverOptions: new(IncrementalGeneratorOutputKind.None, trackIncrementalGeneratorSteps: true));

    /// <summary>Compiles a source file against the framework and the library.</summary>
    /// <param name="source">The source text.</param>
    /// <param name="version">The language version.</param>
    /// <returns>The compilation.</returns>
    private static CSharpCompilation Compile(string source, LanguageVersion version)
    {
        var paths = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator);
        var nullable = version >= LanguageVersion.CSharp8 ? NullableContextOptions.Enable : NullableContextOptions.Disable;
        return CSharpCompilation.Create(
            $"Settings{Guid.NewGuid():N}",
            [CSharpSyntaxTree.ParseText(source, new(version))],
            Array.ConvertAll(paths, static path => MetadataReference.CreateFromFile(path)),
            new(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: nullable));
    }
}
