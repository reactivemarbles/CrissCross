// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Media.Imaging;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.Extensions;
#else
namespace CrissCross.WPF.UI.Controls.Extensions;
#endif

/// <summary>Pairs bitmap locks with scope-based release.</summary>
internal static class WritableBitmapExtensions
{
    /// <summary>Adds scoped locking to writable bitmaps.</summary>
    /// <param name="bitmap">The bitmap whose back buffer will be edited.</param>
    extension(WriteableBitmap bitmap)
    {
        /// <summary>Locks the bitmap for an update.</summary>
        /// <returns>A disposable scope. Dispose it once to unlock the bitmap.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal IDisposable LockInScope() => new WriteableBitmapLock(bitmap);
    }

    /// <summary>Locks a writable bitmap on creation and unlocks it on disposal.</summary>
    private sealed class WriteableBitmapLock : IDisposable
    {
        /// <summary>The bitmap to unlock on disposal.</summary>
        private readonly WriteableBitmap _bitmap;

        /// <summary>Initializes a new instance of the <see cref="WriteableBitmapLock"/> class.</summary>
        /// <param name="bitmap">The bitmap to lock for this scope.</param>
        internal WriteableBitmapLock(WriteableBitmap bitmap)
        {
            _bitmap = bitmap;
            _bitmap.Lock();
        }

        /// <summary>Releases the lock on the bitmap.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        void IDisposable.Dispose() => _bitmap.Unlock();
    }
}
