// ****************************************************************************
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
// ****************************************************************************

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;

namespace PDFKeeper.WinForms.Views.Extensions
{
    /// <summary>
    /// Provides extension methods for the <see cref="DataTable"/> class.
    /// </summary>
    internal static class DataTableExtensions
    {
        /// <summary>
        /// Converts an <see cref="IEnumerable{T}"/> sequence into a <see cref="DataTable"/> by
        /// creating one column for each public property on <typeparamref name="T"/> and populating
        /// each row with the corresponding property values.
        /// </summary>
        /// <typeparam name="T">
        /// The type whose public properties define the schema of the resulting
        /// <see cref="DataTable"/>.
        /// </typeparam>
        /// <param name="sequence">
        /// The sequence of <typeparamref name="T"/> instances to convert.
        /// </param>
        /// <returns>
        /// The resulting <see cref="DataTable"/>.
        /// </returns>
        internal static DataTable ToDataTable<T>(this IEnumerable<T> sequence)
        {
            var properties = TypeDescriptor.GetProperties(typeof(T));
            var dataTable = new DataTable();

            foreach (PropertyDescriptor property in properties)
            {
                dataTable.Columns.Add(
                    property.Name,
                    Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType);
            }

            foreach (T item in sequence)
            {
                var row = dataTable.NewRow();

                foreach (PropertyDescriptor property in properties)
                {
                    row[property.Name] = property.GetValue(item) ?? DBNull.Value;
                }

                dataTable.Rows.Add(row);
            }

            return dataTable;
        }
    }
}
