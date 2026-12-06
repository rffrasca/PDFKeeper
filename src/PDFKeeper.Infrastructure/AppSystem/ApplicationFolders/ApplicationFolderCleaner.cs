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

using PDFKeeper.Core.AppSystem.Enums;
using PDFKeeper.Core.AppSystem.Interfaces.ApplicationFolders;
using System.IO;

namespace PDFKeeper.Infrastructure.AppSystem.ApplicationFolders
{
    /// <summary>
    /// Implements <see cref="IApplicationFolderCleaner"/>.
    /// </summary>
    public sealed class ApplicationFolderCleaner : IApplicationFolderCleaner
    {
        private readonly IApplicationFolderManager applicationFolderManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationFolderCleaner"/> class.
        /// </summary>
        /// <param name="applicationFolderManager">
        /// The <see cref="IApplicationFolderManager"/> instance.
        /// </param>
        public ApplicationFolderCleaner(IApplicationFolderManager applicationFolderManager)
        {
            this.applicationFolderManager = applicationFolderManager;
        }

        public void CleanFolder(ApplicationFolder applicationFolder)
        {
            var directory = new DirectoryInfo(
                applicationFolderManager.GetOrCreateFolderPath(applicationFolder));

            foreach (var file in directory.GetFiles())
            {
                try
                {
                    file.Delete();
                }
                catch (IOException)
                {
                    if (file.Exists)
                    {
                        file.MoveTo(Path.ChangeExtension(file.FullName, "delete"));
                    }
                }
            }

            foreach (var dir in directory.GetDirectories())
            {
                dir.Delete(true);
            }
        }
    }
}
