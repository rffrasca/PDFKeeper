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
using System.Collections.Generic;
using System.IO;
using System.Linq;
using PDFKeeper.Core.AppSystem.Models;
using PDFKeeper.Core.AppSystem.Enums;
using PDFKeeper.Core.Pdf.Interfaces.Caching;
using PDFKeeper.Core.AppSystem.Interfaces;
using PDFKeeper.Core.AppSystem.Interfaces.ApplicationFolders;
using PDFKeeper.Core.SystemServices.Interfaces;

namespace PDFKeeper.Infrastructure.Pdf.Caching
{
    /// <summary>
    /// Implements <see cref="IPdfFileCache"/>.
    /// </summary>
    public sealed class PdfFileCache : IPdfFileCache
    {
        private readonly IApplicationFolderManager applicationFolderManager;
        private readonly ApplicationInfoDto applicationInfo;
        private readonly IFileSystemService fileSystemService;
        private readonly Dictionary<string, string> fileHashes;

        /// <summary>
        /// Initializes a new instance of the <see cref="PdfFileCache"/> class.
        /// </summary>
        /// <param name="applicationFolderManager">
        /// The <see cref="IApplicationFolderManager"/> instance.
        /// </param>
        /// <param name="applicationInfoService">
        /// The <see cref="IApplicationInfoService"/> instance.
        /// </param>
        /// <param name="fileSystemService">
        /// The <see cref="IFileSystemService"/> instance.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="applicationInfoService"/> is <see langword="null"/>.
        /// </exception>
        public PdfFileCache(
            IApplicationFolderManager applicationFolderManager,
            IApplicationInfoService applicationInfoService,
            IFileSystemService fileSystemService)
        {
            this.applicationFolderManager = applicationFolderManager;
            applicationInfo = applicationInfoService?.GetApplicationInfo() ??
                throw new ArgumentNullException(nameof(applicationInfoService));
            this.fileSystemService = fileSystemService;
            fileHashes = new Dictionary<string, string>();
        }

        public string GetPdfPath(int id)
        {
            return Path.Combine(
                applicationFolderManager.GetOrCreateFolderPath(ApplicationFolder.Cache),
                $"{applicationInfo.ProductName}{id}.pdf");
        }

        public void StorePdf(int id, byte[] pdfBytes)
        {
            var pdfPath = GetPdfPath(id);

            if (fileHashes.ContainsKey(pdfPath))
            {
                if (File.Exists(pdfPath))
                {
                    if (!fileSystemService.ComputeSha512Hash(pdfPath)
                        .Equals(fileHashes[pdfPath], StringComparison.Ordinal))
                    {
                        File.WriteAllBytes(pdfPath, pdfBytes);
                    }
                }
                else
                {
                    File.WriteAllBytes(pdfPath, pdfBytes);
                }

                fileHashes[pdfPath] = fileSystemService.ComputeSha512Hash(pdfPath);
            }
            else
            {
                File.WriteAllBytes(pdfPath, pdfBytes);
                fileHashes.Add(pdfPath, fileSystemService.ComputeSha512Hash(pdfPath));
            }
        }

        public void DeletePdf(int id)
        {
            foreach (var key in fileHashes.Keys.ToList())
            {
                if (key.EndsWith(string.Concat("PDFKeeper", id, ".pdf")))
                {
                    File.Delete(key);
                    fileHashes.Remove(key);
                }
            }
        }
    }
}
