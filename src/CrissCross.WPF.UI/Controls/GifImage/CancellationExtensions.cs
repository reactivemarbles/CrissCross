// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Lets a caller stop waiting for a task without canceling the task itself.</summary>
internal static class CancellationExtensions
{
    /// <summary>Extends cancellation tokens with a task that observes cancellation.</summary>
    /// <param name="cancellationToken">The token to observe.</param>
    extension(CancellationToken cancellationToken)
    {
        /// <summary>Creates a task that waits for the token to be canceled.</summary>
        /// <returns>A task that enters the canceled state when the token is canceled.</returns>
        internal Task WhenCanceled()
        {
            var tcs = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
            var registration = default(CancellationTokenRegistration);
            registration = cancellationToken.UnsafeRegister(
                o =>
                {
                    if (o is TaskCompletionSource<int> tcs)
                    {
                        _ = tcs.TrySetCanceled();
                    }

                    // ReSharper disable once AccessToModifiedClosure
                    registration.Dispose();
                },
                tcs);
            return tcs.Task;
        }
    }

    /// <summary>Extends a task that has no result with a way to stop waiting for it.</summary>
    /// <param name="task">The operation to observe. The wait does not change the operation.</param>
    extension(Task task)
    {
        /// <summary>Waits until the task finishes or the token is canceled, without observing the task's outcome.</summary>
        /// <param name="cancellationToken">The token that ends the wait.</param>
        /// <returns>A task that completes after either input finishes. It does not pass on failure or cancellation.</returns>
        internal async Task WithCancellationToken(CancellationToken cancellationToken) =>
            await Task.WhenAny(task, cancellationToken.WhenCanceled());
    }

    /// <summary>Extends a task with a result so its caller can stop waiting for it.</summary>
    /// <typeparam name="T">The type of result produced by the operation.</typeparam>
    /// <param name="task">The operation to observe. The wait does not cancel the operation.</param>
    extension<T>(Task<T> task)
    {
        /// <summary>Waits for a task's result unless the caller cancels the wait first.</summary>
        /// <param name="cancellationToken">The token that can end the wait.</param>
        /// <returns>A task that passes on the operation's result or error if it finishes first.</returns>
        /// <exception cref="OperationCanceledException">The token ends the wait, or the original task is canceled.</exception>
        internal async Task<T> WithCancellationToken(CancellationToken cancellationToken)
        {
            var firstTaskToFinish = await Task.WhenAny(task, cancellationToken.WhenCanceled());
            if (firstTaskToFinish == task)
            {
                return await task;
            }

            await firstTaskToFinish;

            // Will never be reached because the previous statement will throw, but necessary to satisfy the compiler
            throw new OperationCanceledException(cancellationToken);
        }
    }
}
