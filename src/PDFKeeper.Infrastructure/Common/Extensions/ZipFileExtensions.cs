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

using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;

namespace PDFKeeper.Infrastructure.Common.Extensions
{
    /// <summary>
    /// Provides extension methods for writing ZIP files.
    /// </summary>
    internal static class ZipFileExtensions
    {
        /// <summary>
        /// Creates or overwrites a ZIP file on disk with entry names and byte content from a
        /// <see cref="IReadOnlyDictionary{string, byte[]}"/> instance.
        /// object.
        /// </summary>
        /// <param name="fileEntries">
        /// The <see cref="IReadOnlyDictionary{string, byte[]}"/> instance containing
        /// file entries and byte content.
        /// </param>
        /// <param name="zipPath">
        /// The full path of the ZIP file. If the file exists, it will be overwritten.
        /// </param>
        internal static void ToZipFile(
            this IReadOnlyDictionary<string, byte[]> fileEntries,
            string zipPath)
        {
            byte[] zipContents;

            using (var memoryStream = new MemoryStream())
            {
                using (var zipArchive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                {
                    foreach (var fileEntry in fileEntries.ToArray())
                    {
                        var zipEntry = zipArchive.CreateEntry(fileEntry.Key);

                        using (var stream = zipEntry.Open())
                        {
                            stream.Write(fileEntry.Value, 0, fileEntry.Value.Length);
                        }
                    }
                }

                zipContents = memoryStream.ToArray();
            }

            File.WriteAllBytes(zipPath, zipContents);
        }
    }
}
