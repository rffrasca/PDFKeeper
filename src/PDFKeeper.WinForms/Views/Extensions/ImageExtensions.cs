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

using System.Drawing;
using System.IO;

namespace PDFKeeper.WinForms.Views.Extensions
{
    /// <summary>
    /// Provides extension methods for the <see cref="Image"/> class.
    /// </summary>
    internal static class ImageExtensions
    {
        /// <summary>
        /// Converts a byte array containing image data to an <see cref="Image"/> instance.
        /// </summary>
        /// <param name="bytes">
        /// The byte array containing image data.
        /// </param>
        /// <returns>
        /// A new <see cref="Bitmap"/> instance, or <see langword="null"/> if the array is
        /// <see langword="null"/> or empty.
        /// </returns>
        public static Image ToImage(this byte[] bytes)
        {
            using (var stream = new MemoryStream(bytes))
            {
                using (var tempImage = Image.FromStream(stream))
                {
                    return new Bitmap(tempImage);
                }
            }
        }
    }
}
