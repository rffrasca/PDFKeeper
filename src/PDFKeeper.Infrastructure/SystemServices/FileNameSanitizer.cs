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

using PDFKeeper.Core.SystemServices.Interfaces;
using System;
using System.IO;
using System.Linq;

namespace PDFKeeper.Infrastructure.SystemServices
{
    /// <summary>
    /// Implements <see cref="IFileNameSanitizer"/>.
    /// </summary>
    public sealed class FileNameSanitizer : IFileNameSanitizer
    {
        public string AppendGuidToFileName(string filePath)
        {
            var directoryPath = Path.GetDirectoryName(filePath);
            var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(filePath);
            var extension = Path.GetExtension(filePath);
            var newFileName = $"{fileNameWithoutExtension}_{Guid.NewGuid()}{extension}";
            return Path.Combine(directoryPath, newFileName);
        }

        public string CombinePath(params string[] paths)
        {
            return Path.Combine(paths);
        }

        public bool ContainsInvalidFileNameChars(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }
            
            return value.Any(Path.GetInvalidFileNameChars().Contains);
        }

        public string GetFileName(string path)
        {
            return Path.GetFileName(path);
        }

        public string GetFileNameWithoutExtension(string path)
        {
            return Path.GetFileNameWithoutExtension(path);
        }

        public string RemoveInvalidFileNameChars(string value)
        {
            return string.Concat(value.Where(c => !Path.GetInvalidFileNameChars().Contains(c)));
        }

        public string ReplaceInvalidFileNameChars(string value, char replacement = '_')
        {
            if (value is null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            foreach (char invalidChar in Path.GetInvalidFileNameChars())
            {
                value = value.Replace(invalidChar, '_');
            }

            return value;
        }

        public string ReplaceInvalidPathChars(string value, char replacement = '_')
        {
            if (value is null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            foreach (char invalidChar in Path.GetInvalidPathChars())
            {
                value = value.Replace(invalidChar, '_');
            }

            return value;
        }
    }
}
