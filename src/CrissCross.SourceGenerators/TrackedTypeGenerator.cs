// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Text;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

namespace CrissCross.SourceGenerators;

/// <summary>Registers direct accessors for types whose members carry the settings tracker's attributes.</summary>
/// <remarks>It writes nothing for a type it cannot fully describe, and the tracker then reads that type by reflection.</remarks>
[Generator(LanguageNames.CSharp)]
public sealed class TrackedTypeGenerator : IIncrementalGenerator
{
    /// <summary>The namespaces that hold the attributes, for the plain and the System.Reactive packages of each UI framework.</summary>
    private static readonly string[] AttributeNamespaces =
    [
        "CrissCross.WPF.UI.Configuration.Attributes",
        "CrissCross.Reactive.WPF.UI.Configuration.Attributes",
        "CrissCross.WinUI.UI.Configuration.Attributes",
        "CrissCross.Reactive.WinUI.UI.Configuration.Attributes",
    ];

    /// <summary>Gets the name of the tracked model step, for cache tests.</summary>
    public static string ModelStep => "TrackedTypes";

    /// <inheritdoc/>
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        foreach (var attributeNamespace in AttributeNamespaces)
        {
            foreach (var marker in TrackedTypeReader.Markers)
            {
                var files = context
                    .SyntaxProvider.ForAttributeWithMetadataName(
                        $"{attributeNamespace}.{marker}",
                        static (_, _) => true,
                        ReadFile)
                    .Where(static file => file is not null)
                    .WithTrackingName(ModelStep);

                context.RegisterSourceOutput(files, static (output, file) => output.AddSource(file!.HintName, SourceText.From(file.Source, Encoding.UTF8)));
            }
        }
    }

    /// <summary>Writes the file for a marked member's type, once for each type.</summary>
    /// <param name="context">The marked member.</param>
    /// <param name="token">Cancels the read.</param>
    /// <returns>The file, or null if another member stands for the type or the type needs reflection.</returns>
    private static GeneratedFile? ReadFile(GeneratorAttributeSyntaxContext context, CancellationToken token)
    {
        if (context.TargetSymbol.ContainingType is not { } type
            || context.SemanticModel.Compilation is not CSharpCompilation { LanguageVersion: >= LanguageVersion.CSharp9 } compilation
            || compilation.GetTypeByMetadataName("System.Runtime.CompilerServices.ModuleInitializerAttribute") is not { } initializer
            || !compilation.IsSymbolAccessibleWithin(initializer, compilation.Assembly))
        {
            return null;
        }

        var reader = new TrackedTypeReader(compilation, context.Attributes[0].AttributeClass!.ContainingNamespace);
        return reader.IsFirstMarker(type, context.TargetSymbol, context.Attributes[0].AttributeClass!) ? reader.Read(type, token) : null;
    }
}
