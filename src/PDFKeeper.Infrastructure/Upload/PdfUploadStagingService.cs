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
using PDFKeeper.Core.SystemServices.Interfaces;
using PDFKeeper.Core.Upload.Interfaces;
using System.IO;

namespace PDFKeeper.Infrastructure.Upload
{
    /// <summary>
    /// Implements <see cref="IPdfUploadStagingService"/>.
    /// </summary>
    public sealed class PdfUploadStagingService : IPdfUploadStagingService
    {
        private readonly IApplicationFolderManager applicationFolderManager;
        private readonly IFileNameSanitizer fileNameSanitizer;

        /// <summary>
        /// Initializes a new instance of the <see cref="PdfUploadStagingService"/> class.
        /// </summary>
        /// <param name="applicationFolderManager">
        /// The <see cref="IApplicationFolderManager"/> instance.
        /// </param>
        /// <param name="fileNameSanitizer">
        /// The <see cref="IFileNameSanitizer"/> instance.
        /// </param>
        public PdfUploadStagingService(
            IApplicationFolderManager applicationFolderManager,
            IFileNameSanitizer fileNameSanitizer)
        {
            this.applicationFolderManager = applicationFolderManager;
            this.fileNameSanitizer = fileNameSanitizer;
        }

        public void StagePdf(string pdfPath)
        {
            var xmlPath = Path.ChangeExtension(pdfPath, "xml");
            var targetPdfPath = fileNameSanitizer.AppendGuidToFileName(pdfPath);
            targetPdfPath = Path.Combine(
                applicationFolderManager.GetOrCreateFolderPath(ApplicationFolder.UploadStaging),
                Path.GetFileName(targetPdfPath));
            File.Move(pdfPath, targetPdfPath);

            if (File.Exists(xmlPath))
            {
                File.Move(xmlPath, Path.ChangeExtension(targetPdfPath, "xml"));
            }
        }
    }
}
