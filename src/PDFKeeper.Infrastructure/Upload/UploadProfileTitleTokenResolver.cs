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
using System.Globalization;
using System.IO;

namespace PDFKeeper.Infrastructure.Upload
{
    /// <summary>
    /// Provides methods to resolve title token values used in PDF file upload operations.
    /// </summary>
    internal static class UploadProfileTitleTokenResolver
    {
        /// <summary>
        /// Returns the current date formatted as 'yyyy-MM-dd'.
        /// </summary>
        /// <returns>
        /// A string representing the current date in 'yyyy-MM-dd' format.
        /// </returns>
        internal static string GetDate() => DateTime.Now.ToString(
            "yyyy-MM-dd",
            CultureInfo.CurrentCulture);

        /// <summary>
        /// Returns the current date and time formatted as 'yyyy-MM-dd HH:mm:ss'.
        /// </summary>
        /// <returns>
        /// A string representing the current date and time in 'yyyy-MM-dd HH:mm:ss' format.
        /// </returns>
        internal static string GetDateTime() => DateTime.Now.ToString(
            "yyyy-MM-dd HH:mm:ss",
            CultureInfo.CurrentCulture);

        /// <summary>
        /// Extracts the file name without extension from a specified file path.
        /// </summary>
        /// <param name="filePath">
        /// The full file path from which to extract the name.
        /// </param>
        /// <returns>
        /// The file name without its extension.
        /// </returns>
        internal static string GetFileName(string filePath) => Path.GetFileNameWithoutExtension(
            filePath);
    }
}
