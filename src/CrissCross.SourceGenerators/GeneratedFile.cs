// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.SourceGenerators;

/// <summary>A file to add to the compilation. Equal files compare equal, so an unrelated edit adds nothing.</summary>
/// <param name="HintName">The unique file name.</param>
/// <param name="Source">The source text.</param>
internal sealed record GeneratedFile(string HintName, string Source);
