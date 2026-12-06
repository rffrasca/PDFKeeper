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
using System.Text;

namespace PDFKeeper.Core.Common.Extensions
{
    /// <summary>
    /// Provides extension methods for working with <see cref="byte"/> arrays.
    /// </summary>
    public static class ByteExtensions
    {
        /// <summary>
        /// Determines whether the specified UTF-8 encoded <see cref="byte"/> array contains the
        /// given <see cref="string"/> as a UTF-8 substring.
        /// </summary>
        /// <remarks>
        /// The search performs a direct byte-wise comparison of the UTF-8 encoded representation
        /// of <paramref name="text"/> within <paramref name="data"/>. No string normalization or
        /// byte decoding is performed on the input <see cref="byte"/> array.
        /// </remarks>
        /// <param name="data">
        /// The <see cref="byte"/> array to search, interpreted as a UTF-8 encoded sequence.
        /// </param>
        /// <param name="text">
        /// The <see cref="string"/> to search for. The value is converted to UTF-8 before
        /// comparison.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the UTF-8 encoded representation of <paramref name="text"/>
        /// is found within <paramref name="data"/>; otherwise, <see langword="false"/>.
        /// </returns>
        public static bool ContainsUtf8String(this byte[] data, string text)
        {
            ReadOnlySpan<byte> haystack = data;
            ReadOnlySpan<byte> needle = Encoding.UTF8.GetBytes(text);
            return haystack.IndexOf(needle) >= 0;
        }
    }
}
