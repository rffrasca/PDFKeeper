// *****************************************************************************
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
// *****************************************************************************

using System.Windows.Forms;
using PDFKeeper.Core.DataAccess.Interfaces;
using PDFKeeper.Core.Pdf.Rules.Input;
using PDFKeeper.Core.Validation.Interfaces;
using PDFKeeper.Core.Presentation.Interfaces.Help;
using PDFKeeper.Core.Presentation.Interfaces.Dialogs;
using PDFKeeper.Core.Upload.Interfaces;
using PDFKeeper.Core.SystemServices.Interfaces;
using PDFKeeper.Core.Documents.Models;

namespace PDFKeeper.WinForms.Views.Services
{
    /// <summary>
    /// Implements <see cref="IDialogService"/> to show the <see cref="UploadProfileEditorForm"/>.
    /// </summary> 
    internal sealed class UploadProfileEditorDialogService : IDialogService
    {
        private readonly IColumnDataService columnDataService;
        private readonly IFileNameSanitizer fileNameSanitizer;
        private readonly IHelpFileResolver helpFileResolver;
        private readonly IMessageBoxService messageBoxService;
        private readonly IValidationRule<PdfMetadataRuleInput> pdfMetadataRule;
        private readonly IUploadProfileManager uploadProfileManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="UploadProfileEditorDialogService"/> class.
        /// </summary>
        /// <param name="columnDataService">
        /// The <see cref="IColumnDataService"/> instance.
        /// </param>
        /// <param name="fileNameSanitizer">
        /// The <see cref="IFileNameSanitizer"/> instance.
        /// </param>
        /// <param name="helpFileResolver">
        /// The <see cref="IHelpFileResolver"/> instance.
        /// </param>
        /// <param name="messageBoxService">
        /// The <see cref="IMessageBoxService"/> instance.
        /// </param>
        /// <param name="pdfMetadataRule">
        /// The <see cref="IValidationRule{PdfMetadataRuleInput}"/> instance.
        /// </param>
        /// <param name="uploadProfileManager">
        /// The <see cref="IUploadProfileManager"/> instance.
        /// </param>
        public UploadProfileEditorDialogService(
            IColumnDataService columnDataService,
            IFileNameSanitizer fileNameSanitizer,
            IHelpFileResolver helpFileResolver,
            IMessageBoxService messageBoxService,
            IValidationRule<PdfMetadataRuleInput> pdfMetadataRule,
            IUploadProfileManager uploadProfileManager)
        {
            this.columnDataService = columnDataService;
            this.fileNameSanitizer = fileNameSanitizer;
            this.helpFileResolver = helpFileResolver;
            this.messageBoxService = messageBoxService;
            this.pdfMetadataRule = pdfMetadataRule;
            this.uploadProfileManager = uploadProfileManager;
        }

        public string ShowDialog(string arg = null, DocumentDto documentDto = null)
        {
            using (var dialog = new UploadProfileEditorForm(
                columnDataService,
                fileNameSanitizer,
                helpFileResolver,
                messageBoxService,
                pdfMetadataRule,
                uploadProfileManager,
                arg))
            {
                dialog.ShowDialog(NativeWindow.FromHandle(Form.ActiveForm.Handle));
            }

            return null;
        }
    }
}
