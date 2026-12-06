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

namespace PDFKeeper.Infrastructure.SystemServices
{
    /// <summary>
    /// Implements <see cref="IOneDriveService"/>.
    /// </summary>
    public sealed class OneDriveService : IOneDriveService
    {
        private readonly string oneDrivePath;
        private readonly string localDbPathFilePath;

        /// <summary>
        /// Initializes a new instance of the <see cref="OneDriveService"/> class.
        /// </summary>
        public OneDriveService()
        {
            oneDrivePath = Environment.GetEnvironmentVariable("OneDrive");
            localDbPathFilePath = Path.Combine(oneDrivePath, "PDFKeeperLocalDatabasePath.txt");
        }

        public string ReadLocalDbPathIfApplicable()
        {
            string result = null;

            if (!string.IsNullOrEmpty(oneDrivePath))
            {
                if (File.Exists(localDbPathFilePath))
                {
                    result = File.ReadAllText(localDbPathFilePath);
            
                    if (!File.Exists(result))
                    {
                        result = null;
                    }
                }
            }

            return result;
        }

        public void WriteLocalDbPathIfApplicable(string localDbPath)
        {
            if (localDbPath is null)
            {
                throw new ArgumentNullException(nameof(localDbPath));
            }

            if (!string.IsNullOrEmpty(oneDrivePath))
            {
                if (localDbPath.StartsWith(
                    oneDrivePath,
                    StringComparison.CurrentCultureIgnoreCase))
                {
                    File.WriteAllText(localDbPathFilePath, localDbPath);
                }
                else
                {
                    File.Delete(localDbPathFilePath);
                }
            }
        }
    }
}
