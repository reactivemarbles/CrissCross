// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.Decoding;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls.Decoding;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.Decoding;
#else
namespace CrissCross.WPF.UI.Controls.Decoding;
#endif

/// <summary>Reports that the GIF decoder did not recognize the byte that identifies a block's type.</summary>
/// <seealso cref="GifDecoderException" />
[Serializable]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class UnknownBlockTypeException : GifDecoderException
{
    /// <summary>Initializes a new instance of the <see cref="UnknownBlockTypeException"/> class.</summary>
    public UnknownBlockTypeException() { }

    /// <summary>Initializes a new instance of the <see cref="UnknownBlockTypeException"/> class.</summary>
    /// <param name="message">The message describing the unrecognized block type.</param>
    public UnknownBlockTypeException(string message)
        : base(message) { }

    /// <summary>Initializes a new instance of the <see cref="UnknownBlockTypeException"/> class.</summary>
    /// <param name="message">The message describing the unrecognized block type.</param>
    /// <param name="inner">The underlying exception that caused this error.</param>
    public UnknownBlockTypeException(string message, Exception inner)
        : base(message, inner) { }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
}
