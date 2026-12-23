// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks positions in a document behave like the numbers they stand for.</summary>
public sealed class TextPointerPropertyTests
{
    /// <summary>The text of the document.</summary>
    private const string Content = "Hello world";

    /// <summary>The offsets given to pointers, some of them outside the document.</summary>
    private static readonly Gen<int> Offsets = Gen.Frequency((1, Gen.OneOf(int.MinValue, int.MaxValue, 0, Content.Length)), (9, Gen.Int[-3, Content.Length + 3]));

    /// <summary>Checks two pointers compare the way their offsets do.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pointers_CompareLikeTheirOffsets()
    {
        var document = CreateDocument();
        Gen.Select(Offsets, Offsets).Sample((first, second) =>
        {
            var left = new TextPointer(document, first);
            var right = new TextPointer(document, second);
            var order = Limit(first).CompareTo(Limit(second));
            return Math.Sign(left.CompareTo(right)) == order
                && Math.Sign(left.CompareTo((object)right)) == order
                && left < right == order < 0
                && left > right == order > 0
                && left <= right == order <= 0
                && left >= right == order >= 0
                && left == right == (order == 0)
                && left != right == (order != 0)
                && left.Equals(right) == (order == 0)
                && (order != 0 || left.GetHashCode() == right.GetHashCode());
        });
        await Assert.That(document.Length).IsEqualTo(Content.Length);
    }

    /// <summary>Checks moving a pointer stops at the ends of the document.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MovedPointer_StaysInsideTheDocument()
    {
        var document = CreateDocument();
        Gen.Select(Offsets, Offsets).Sample((start, distance) =>
        {
            var moved = new TextPointer(document, start).GetPositionAtOffset(distance);
            return moved.Offset == Math.Clamp((long)Limit(start) + distance, 0, Content.Length);
        });
        await Assert.That(new TextPointer(document, 1).GetPositionAtOffset(int.MaxValue).Offset).IsEqualTo(Content.Length);
    }

    /// <summary>Checks a pointer comes after nothing, and cannot be compared with other things.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OtherValues_AreNotPointers()
    {
        var pointer = new TextPointer(CreateDocument(), 1);
        var elsewhere = new TextPointer(CreateDocument(), 1);
        await Assert.That(pointer.CompareTo(null)).IsEqualTo(1);
        await Assert.That(pointer.CompareTo((object?)null)).IsEqualTo(1);
        await Assert.That(AreEqual(pointer, null)).IsFalse();
        await Assert.That(AreEqual(null, pointer)).IsFalse();
        await Assert.That(AreEqual(null, null)).IsTrue();
        await Assert.That(pointer == elsewhere).IsFalse();
        await Assert.That(pointer.Equals(Content)).IsFalse();
        await Assert.That(() => pointer.CompareTo(elsewhere)).Throws<InvalidOperationException>();
        await Assert.That(() => pointer.CompareTo((object)Content)).Throws<ArgumentException>();
        await Assert.That(static () => new TextPointer(null!, 0)).Throws<ArgumentNullException>();
    }

    /// <summary>Limits an offset to the document.</summary>
    /// <param name="offset">The offset.</param>
    /// <returns>The nearest offset in the document.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static int Limit(int offset) => Math.Clamp(offset, 0, Content.Length);

    /// <summary>Compares two pointers with both equality operators.</summary>
    /// <param name="left">The first pointer.</param>
    /// <param name="right">The second pointer.</param>
    /// <returns>Whether the pointers are equal.</returns>
    /// <exception cref="InvalidOperationException">The two operators give the same answer.</exception>
    private static bool AreEqual(TextPointer? left, TextPointer? right)
    {
        var isEqual = left == right;
        return left != right != isEqual ? isEqual : throw new InvalidOperationException("The equality operators disagree.");
    }

    /// <summary>Creates a document with some text.</summary>
    /// <returns>The document.</returns>
    private static FlowDocument CreateDocument()
    {
        var document = new FlowDocument();
        document.SetText(Content);
        return document;
    }
}
