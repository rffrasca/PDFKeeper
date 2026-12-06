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

namespace PDFKeeper.Core.SystemServices.Interfaces
{
    /// <summary>
    /// Provides an abstraction for validating, sanitizing, and manipulating file and
    /// path strings in memory.
    /// </summary>
    public interface IFileNameSanitizer
    {
        /// <summary>
        /// Generates a new file path by appending an underscore and a unique
        /// <see cref="Guid"/> to the file name.
        /// </summary>
        /// <param name="filePath">
        /// The original file path or file name.
        /// </param>
        /// <returns>
        /// A new file path string containing the generated <see cref="Guid"/> before the
        /// file extension.
        /// </returns>
        string AppendGuidToFileName(string filePath);

        /// <summary>
        /// Combines multiple path segments into a single path string, ensuring that the resulting
        /// path is properly formatted for the operating system.
        /// </summary>
        /// <param name="paths">
        /// An array of path segments to combine.
        /// </param>
        /// <returns>
        /// A single combined path string.
        /// </returns>
        string CombinePath(params string[] paths);

        /// <summary>
        /// Checks whether the specified <see cref="string"/> contains characters invalid for
        /// file names on the operating system.
        /// </summary>
        /// <param name="value">
        /// The file name string to check.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if invalid characters are found;
        /// otherwise, <see langword="false"/>.
        /// </returns>
        bool ContainsInvalidFileNameChars(string value);

        /// <summary>
        /// Gets the file name and extension from the specified path string.
        /// </summary>
        /// <param name="path">
        /// The path string to evaluate.
        /// </param>
        /// <returns>
        /// The file name and extension; or <see langword="null"/> if <paramref name="path"/> is
        /// <see langword="null"/>.
        /// </returns>
        string GetFileName(string path);

        /// <summary>
        /// Returns the file name of the specified path without its extension.
        /// </summary>
        /// <param name="path">
        /// The file path to evaluate.
        /// </param>
        /// <returns>
        /// The file name without the extension; or <see langword="null"/> if
        /// <paramref name="path"/> is <see langword="null"/>.
        /// </returns>
        string GetFileNameWithoutExtension(string path);

        /// <summary>
        /// Removes all characters disallowed in file names from the provided <see cref="string"/>.
        /// </summary>
        /// <param name="value">
        /// The file name string to sanitize.
        /// </param>
        /// <returns>
        /// A new <see cref="string"/> containing only permitted file name characters.
        /// </returns>
        string RemoveInvalidFileNameChars(string value);

        /// <summary>
        /// Replaces each invalid file name character in the <see cref="string"/> with a specified
        /// replacement character.
        /// </summary>
        /// <param name="value">
        /// The file name <see cref="string"/> to sanitize.
        /// </param>
        /// <param name="replacement">
        /// The character used to replace invalid characters. Defaults to '_'.
        /// </param>
        /// <returns>
        /// A modified <see cref="string"/> with invalid file name characters replaced.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="value"/> is <see langword="null"/>.
        /// </exception>
        string ReplaceInvalidFileNameChars(string value, char replacement = '_');

        /// <summary>
        /// Replaces each invalid path character with a specified replacement character.
        /// </summary>
        /// <param name="value">
        /// The path to sanitize.
        /// </param>
        /// <param name="replacement">
        /// The character used to replace invalid characters. Defaults to '_'.
        /// </param>
        /// <returns>
        /// A modified <see cref="string"/> with invalid path characters replaced.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="value"/> is <see langword="null"/>.
        /// </exception>
        string ReplaceInvalidPathChars(string value, char replacement = '_');
    }
}
