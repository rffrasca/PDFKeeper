// *****************************************************************************
// * PDFKeeper -- Open Source PDF Document Management
// * Copyright (C) 2009-2026 Robert F. Frasca
// *
// * This file is part of PDFKeeper.
// *
// * PDFKeeper is free software: you can redistribute it and/or modify it
// * under the terms of the GNU General Public License as published by the
// * Free Software Foundation, either version 3 of the License, or (at your
// * option) any later version.
// *
// * PDFKeeper is distributed in the hope that it will be useful, but WITHOUT
// * ANY WARRANTY; without even the implied warranty of MERCHANTABILITY or
// * FITNESS FOR A PARTICULAR PURPOSE. See the GNU General Public License for
// * more details.
// *
// * You should have received a copy of the GNU General Public License along
// * with PDFKeeper. If not, see <https://www.gnu.org/licenses/>.
// *****************************************************************************

using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace PDFKeeper.WinForms.Views.State
{
    /// <summary>
    /// Represents the sort state and properties for the <see cref="DataGridView"/> on the
    /// <see cref="MainForm"/>.
    /// </summary>
    internal sealed class DataGridViewSortState
    {
        private DataGridViewColumn sortedColumn;
        private SortOrder sortOrder;
        private int sortColumnIndex;
        private ListSortDirection sortDirection;

        /// <summary>
        /// Initializes a new instance of the <see cref="DataGridViewState"/> class with a default
        /// column index of 2 and <see cref="ListSortDirection.Ascending"/>.
        /// </summary>
        internal DataGridViewSortState()
        {
            sortColumnIndex = 2;
            sortDirection = ListSortDirection.Ascending;
        }

        /// <summary>
        /// Gets or sets the <see cref="DataGridViewColumn"/> currently being sorted and
        /// synchronizes <see cref="SortColumnIndex"/>.
        /// </summary>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="value"/> is <see langword="null"/>.
        /// </exception>
        /// </summary>
        internal DataGridViewColumn SortedColumn
        {
            get => sortedColumn;
            set
            {
                if (value is null)
                {
                    throw new ArgumentNullException(nameof(value));
                }

                sortedColumn = value;
                sortColumnIndex = value.Index;
            }
        }

        /// <summary>
        /// Gets or sets the <see cref="SortOrder"/> for the <see cref="DataGridView"/>.
        /// </summary>
        internal SortOrder SortOrder
        {
            get => sortOrder;
            set
            {
                if (value.Equals(SortOrder.Ascending))
                {
                    sortDirection = ListSortDirection.Ascending;
                }
                else if (value.Equals(SortOrder.Descending))
                {
                    sortDirection = ListSortDirection.Descending;
                }

                sortOrder = value;
            }
        }

        /// <summary>
        /// Gets the zero-based index of the column to sort.
        /// </summary>
        internal int SortColumnIndex => sortColumnIndex;

        /// <summary>
        /// Gets the <see cref="ListSortDirection"/> corresponding to the current sort order.
        /// </summary>
        internal ListSortDirection SortDirection => sortDirection;
    }
}
