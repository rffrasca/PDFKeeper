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

namespace PDFKeeper.Core.SystemServices.Interfaces
{
    /// <summary>
    /// Provides an abstraction for physical file system operations.
    /// </summary>
    public interface IFileSystemService
    {
        /// <summary>
        /// Appends the contents of a specified text file to a <see cref="string"/>.
        /// </summary>
        /// <param name="filePath">
        /// The full path of the text file to read and append.
        /// </param>
        /// <param name="text">
        /// The target text to which the file contents will be appended.
        /// </param>
        /// <returns>
        /// A new combined <see cref="string"/> containing <paramref name="text"/> followed by
        /// the file contents.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="text"/> is <see langword="null"/>.
        /// </exception>
        string AppendTextFile(string filePath, string text);

        /// <summary>
        /// Computes the SHA-512 hash of the specified file.
        /// </summary>
        /// <param name="filePath">
        /// The full path of the file to hash.
        /// </param>
        /// <returns>
        /// An uppercase hexadecimal string representing the SHA-512 hash.
        /// </returns>
        string ComputeSha512Hash(string filePath);

        /// <summary>
        /// Copies a file from a source path to a destination path, with an option to overwrite
        /// existing files.
        /// </summary>
        /// <param name="sourceFileName">
        /// The full path of the source file.
        /// </param>
        /// <param name="destFileName">
        /// The full path of the destination file.
        /// </param>
        /// <param name="overwrite">
        /// <see langword="true"/> if the destination file can be overwritten;
        /// otherwise, <see langword="false"/>. The default is <see langword="false"/>.
        /// </param>
        void CopyFile(string sourceFileName, string destFileName, bool overwrite = false);

        /// <summary>
        /// Creates a directory at the specified path, including any necessary parent directories.
        /// </summary>
        /// <param name="path">
        /// The full path of the directory to create.
        /// </param>
        void CreateDirectory(string path);

        /// <summary>
        /// Sends the specified file to the operating system's Recycle Bin.
        /// </summary>
        /// <param name="filePath">
        /// The full path of the file to recycle.
        /// </param>
        void DeleteToRecycleBin(string filePath);

        /// <summary>
        /// Determines whether a file is locked by another process or unavailable for
        /// exclusive access.
        /// </summary>
        /// <param name="filePath">
        /// The full path of the file to check.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the file exists and is locked;
        /// otherwise, <see langword="false"/>.
        /// </returns>
        bool IsLocked(string filePath);

        /// <summary>
        /// Pauses execution until a locked file becomes accessible.
        /// </summary>
        /// <param name="filePath">
        /// The full path of the file to monitor.
        /// </param>
        void WaitWhileLocked(string filePath);

        /// <summary>
        /// Writes string content to a specified file path, overwriting any existing file.
        /// </summary>
        /// <param name="filePath">
        /// The full path of the file to write.
        /// </param>
        /// <param name="content">
        /// The text content to write to the file.
        /// </param>
        void WriteText(string filePath, string content);
    }
}
