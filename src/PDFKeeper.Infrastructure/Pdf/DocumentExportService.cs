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

using System.IO;
using PDFKeeper.Core.Pdf.Interfaces.Caching;
using PDFKeeper.Core.Pdf.Interfaces;
using PDFKeeper.Core.Pdf.Rules.Input;
using PDFKeeper.Core.Validation.Interfaces;
using PDFKeeper.Core.SystemServices.Interfaces;
using PDFKeeper.Core.DataAccess.Interfaces;
using PDFKeeper.Core.Documents.Models;

namespace PDFKeeper.Infrastructure.Pdf
{
    /// <summary>
    /// Implements <see cref="IDocumentExportService"/>.
    /// </summary>
    public sealed class DocumentExportService : IDocumentExportService
    {
        private readonly IDocumentRepositoryFactory documentRepositoryFactory;
        private readonly IValidationRule<ExportPdfMetadataRuleInput> exportPdfMetadataRule;
        private readonly IFileNameSanitizer fileNameSanitizer;
        private readonly IPdfFileCache pdfFileCache;
        private readonly IPdfMetadataService pdfMetadataService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentExportService"/> class.
        /// </summary>
        /// <param name="documentRepositoryFactory">
        /// The <see cref="IDocumentRepositoryFactory"/> instance.
        /// </param>
        /// <param name="exportPdfMetadataRule">
        /// The <see cref="IValidationRule{ExportPdfMetadataRuleInput}"/> instance.
        /// </param>
        /// <param name="fileNameSanitizer">
        /// The <see cref="IFileNameSanitizer"/> instance.
        /// </param>
        /// <param name="pdfFileCache">
        /// The <see cref="IPdfFileCache"/> instance.
        /// </param>
        /// <param name="pdfMetadataService">
        /// The <see cref="IPdfMetadataService"/> instance.
        /// </param>
        public DocumentExportService(
            IDocumentRepositoryFactory documentRepositoryFactory,
            IValidationRule<ExportPdfMetadataRuleInput> exportPdfMetadataRule,
            IFileNameSanitizer fileNameSanitizer,
            IPdfFileCache pdfFileCache,
            IPdfMetadataService pdfMetadataService)
        {
            this.documentRepositoryFactory = documentRepositoryFactory;
            this.exportPdfMetadataRule = exportPdfMetadataRule;
            this.fileNameSanitizer = fileNameSanitizer;
            this.pdfFileCache = pdfFileCache;
            this.pdfMetadataService = pdfMetadataService;
        }

        public void ExportDocument(int documentId, string baseExportFolderPath)
        {
            DocumentDto documentDto;
            var documentRepository = documentRepositoryFactory.Create();
            documentDto = documentRepository.GetDocument(documentId, null);
            pdfFileCache.StorePdf(documentId, documentDto.Pdf);
            var exportFolderPath = Path.Combine(
                baseExportFolderPath,
                documentDto.Author,
                documentDto.Subject);
            exportFolderPath = fileNameSanitizer.ReplaceInvalidPathChars(exportFolderPath);
            Directory.CreateDirectory(exportFolderPath);
            var pdfFileName = $"[{documentId}]{documentDto.Title}.pdf";
            pdfFileName = fileNameSanitizer.ReplaceInvalidFileNameChars(pdfFileName);
            var pdfPath = Path.Combine(exportFolderPath, pdfFileName);
            var xmlPath = Path.ChangeExtension(pdfPath, "xml");
            File.WriteAllBytes(pdfPath, documentDto.Pdf);
            var pdfMetadataDto = pdfMetadataService.Read(pdfPath);
            var ruleResult = exportPdfMetadataRule.Evaluate(
                new ExportPdfMetadataRuleInput(pdfMetadataDto, documentDto));

            if (ruleResult.ViolationFound)
            {
                pdfMetadataDto.Title = documentDto.Title;
                pdfMetadataDto.Author = documentDto.Author;
                pdfMetadataDto.Subject = documentDto.Subject;
                pdfMetadataDto.Keywords = documentDto.Keywords;
            }

            pdfMetadataDto.Notes = documentDto.Notes;
            pdfMetadataDto.Category = documentDto.Category;
            pdfMetadataDto.TaxYear = documentDto.TaxYear;
            pdfMetadataDto.Flag = documentDto.Flag;
            var tempPdfPath = pdfMetadataService.Write(pdfPath, pdfMetadataDto);
            var tempXmlPath = Path.ChangeExtension(tempPdfPath, "xml");
            File.Delete(pdfPath);
            File.Move(tempPdfPath, pdfPath);
            File.Move(tempXmlPath, xmlPath);
        }
    }
}
