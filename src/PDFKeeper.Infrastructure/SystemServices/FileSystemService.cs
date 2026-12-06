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

using Microsoft.VisualBasic.FileIO;
using PDFKeeper.Core.SystemServices.Interfaces;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Threading;

namespace PDFKeeper.Infrastructure.SystemServices
{
    /// <summary>
    /// Implements <see cref="IFileSystemService"/>.
    /// </summary>
    public sealed class FileSystemService : IFileSystemService
    {
        public string AppendTextFile(string filePath, string text)
        {
            if (text is null)
            {
                throw new ArgumentNullException(nameof(text));
            }

            if (text.Length > 0)
            {
                if (text.Substring(text.Length - 1) != "\n")
                {
                    text += Environment.NewLine;
                }
            }

            return string.Concat(text, File.ReadAllText(filePath).Trim(), Environment.NewLine);
        }

        public string ComputeSha512Hash(string filePath)
        {
            using (var algorithm = HashAlgorithm.Create("SHA512"))
            {
                using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    var hash = algorithm.ComputeHash(stream);
                    return BitConverter.ToString(hash);
                }
            }
        }

        public void CopyFile(string sourceFileName, string destFileName, bool overwrite = false)
        {
            File.Copy(sourceFileName, destFileName, overwrite);
        }

        public void CreateDirectory(string path)
        {
            Directory.CreateDirectory(path);
        }

        public void DeleteToRecycleBin(string filePath)
        {
            FileSystem.DeleteFile(
                filePath,
                UIOption.OnlyErrorDialogs,
                RecycleOption.SendToRecycleBin);
        }

        public bool IsLocked(string filePath)
        {
            if (File.Exists(filePath))
            {
                try
                {
                    using (var stream = new FileStream(
                        filePath,
                        FileMode.Open,
                        FileAccess.ReadWrite,
                        FileShare.None)) { }
                }
                catch (IOException)
                {
                    return true;
                }
                catch (UnauthorizedAccessException)
                {
                    return true;
                }
            }

            return false;
        }

        public void WaitWhileLocked(string filePath)
        {
            while (IsLocked(filePath))
            {
                Thread.Sleep(15000);
            }
        }

        public void WriteText(string filePath, string content)
        {
            File.WriteAllText(filePath, content);
        }
    }
}
