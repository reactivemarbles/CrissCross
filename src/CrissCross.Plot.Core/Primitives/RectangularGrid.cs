// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace CrissCross.Plot;

/// <summary>Stores a rectangular grid in a contiguous row-major array, retaining empty dimensions.</summary>
/// <typeparam name="T">The type of each cell.</typeparam>
[DebuggerDisplay("{RowCount} rows, {ColumnCount} columns")]
public sealed class RectangularGrid<T>
{
    /// <summary>The contiguous cell values.</summary>
    private readonly T[] _values;

    /// <summary>Initializes a new instance of the <see cref="RectangularGrid{T}"/> class.</summary>
    /// <param name="rows">The nonnegative number of rows.</param>
    /// <param name="columns">The nonnegative number of columns.</param>
    /// <exception cref="ArgumentOutOfRangeException">A dimension is negative.</exception>
    /// <exception cref="OverflowException">The number of cells exceeds the supported array size.</exception>
    public RectangularGrid(int rows, int columns)
    {
        ArgumentChecks.ThrowIfNegative(rows, nameof(rows));
        ArgumentChecks.ThrowIfNegative(columns, nameof(columns));

        RowCount = rows;
        ColumnCount = columns;
        _values = new T[checked(rows * columns)];
    }

    /// <summary>Initializes a new instance of the <see cref="RectangularGrid{T}"/> class by copying equal-length rows.</summary>
    /// <param name="rows">The non-null rows to copy.</param>
    /// <exception cref="ArgumentNullException">The rows are null.</exception>
    /// <exception cref="ArgumentException">A row is null or the rows have different lengths.</exception>
    /// <exception cref="OverflowException">The number of cells exceeds the supported array size.</exception>
    public RectangularGrid(T[][] rows)
    {
        ArgumentChecks.ThrowIfNull(rows, nameof(rows));

        RowCount = rows.Length;
        ColumnCount = rows.Length == 0 ? 0 : (rows[0]?.Length ?? throw new ArgumentException("Rows cannot be null.", nameof(rows)));
        _values = new T[checked(RowCount * ColumnCount)];
        for (int row = 0; row < RowCount; row++)
        {
            if (rows[row] is null || rows[row].Length != ColumnCount)
            {
                throw new ArgumentException("Rows must be non-null and have equal lengths.", nameof(rows));
            }

            Array.Copy(rows[row], 0, _values, row * ColumnCount, ColumnCount);
        }
    }

    /// <summary>Gets the number of rows, including when there are no columns.</summary>
    public int RowCount { get; }

    /// <summary>Gets the number of columns, including when there are no rows.</summary>
    public int ColumnCount { get; }

    /// <summary>Gets the total number of cells.</summary>
    public int Length => _values.Length;

    /// <summary>Gets or sets a cell by its zero-based row and column.</summary>
    /// <param name="row">The row index.</param>
    /// <param name="column">The column index.</param>
    /// <returns>The cell value.</returns>
    public T this[int row, int column]
    {
        get => _values[GetIndex(row, column)];
        set => _values[GetIndex(row, column)] = value;
    }

    /// <summary>Returns the length of a dimension.</summary>
    /// <param name="dimension">Zero for rows, or one for columns.</param>
    /// <returns>The dimension length.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The dimension is neither zero nor one.</exception>
    public int GetLength(int dimension) => dimension switch
    {
        0 => RowCount,
        1 => ColumnCount,
        _ => throw new ArgumentOutOfRangeException(nameof(dimension)),
    };

    /// <summary>Copies this grid, retaining its shape and independent cell storage.</summary>
    /// <returns>A shallow copy of the grid's cells.</returns>
    public RectangularGrid<T> Clone()
    {
        var result = new RectangularGrid<T>(RowCount, ColumnCount);
        Array.Copy(_values, result._values, _values.Length);
        return result;
    }

    /// <summary>Enumerates the cells in row-major order.</summary>
    /// <returns>An enumerator over the cells.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerator<T> GetEnumerator() => ((IEnumerable<T>)_values).GetEnumerator();

    /// <summary>Copies one row into an array.</summary>
    /// <param name="row">The zero-based row index.</param>
    /// <param name="destination">The destination, with room for a full row.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void CopyRowTo(int row, T[] destination) => Array.Copy(_values, checked(row * ColumnCount), destination, 0, ColumnCount);

    /// <summary>Validates the coordinates before flattening them.</summary>
    /// <param name="row">The row index.</param>
    /// <param name="column">The column index.</param>
    /// <returns>The contiguous cell index.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A coordinate is outside the grid.</exception>
    private int GetIndex(int row, int column)
    {
        if ((uint)row >= (uint)RowCount || (uint)column >= (uint)ColumnCount)
        {
            throw new ArgumentOutOfRangeException((uint)row >= (uint)RowCount ? nameof(row) : nameof(column));
        }

        return (row * ColumnCount) + column;
    }
}
