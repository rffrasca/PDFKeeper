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

using PDFKeeper.Core.Presentation.Interfaces.Help;
using PDFKeeper.WinForms.Properties;
using System.Windows.Forms;
using PDFKeeper.Core.DataAccess.Interfaces;
using PDFKeeper.Core.Presentation.Interfaces.Dialogs;
using PDFKeeper.Core.Documents.Models;

namespace PDFKeeper.WinForms.Views.Services
{
    /// <summary>
    /// Implements <see cref="IDialogService"/> to show the <see cref="SetSubjectForm"/>.
    /// </summary> 
    internal sealed class SetSubjectDialogService : IDialogService
    {
        private readonly IColumnDataService columnDataService;
        private readonly IHelpFileResolver helpFileResolver;
        private readonly IMessageBoxService messageBoxService;

        /// <summary>
        /// Initializes a new instance of the <see cref="SetSubjectDialogService"/> class.
        /// </summary>
        /// <param name="columnDataService">
        /// The <see cref="IColumnDataService"/> instance.
        /// </param>
        /// <param name="helpFileResolver">
        /// The <see cref="IHelpFileResolver"/> instance.
        /// </param>
        /// <param name="messageBoxService">
        /// The <see cref="IMessageBoxService"/> instance.
        /// </param>
        public SetSubjectDialogService(
            IColumnDataService columnDataService,
            IHelpFileResolver helpFileResolver,
            IMessageBoxService messageBoxService)
        {
            this.columnDataService = columnDataService;
            this.helpFileResolver = helpFileResolver;
            this.messageBoxService = messageBoxService;
        }

        public string ShowDialog(string arg = null, DocumentDto documentDto = null)
        {
            using (var dialog = new SetSubjectForm(
                columnDataService,
                helpFileResolver,
                messageBoxService))
            {
                dialog.ShowDialog(NativeWindow.FromHandle(Form.ActiveForm.Handle));

                if (dialog.DialogResult == DialogResult.OK)
                {
                    if (dialog.SubjectUserControl.Subject.Length > 0)
                    {
                        return dialog.SubjectUserControl.Subject;
                    }
                    else
                    {
                        messageBoxService.ShowMessage(Resources.SubjectCannotBeBlank, true);
                        return null;
                    }
                }
                else
                {
                    return null;
                }
            }
        }
    }
}
