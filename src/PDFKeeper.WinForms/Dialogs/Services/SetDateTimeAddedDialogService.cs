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

using PDFKeeper.Core.Presentation.Interfaces.Dialogs;
using System.Windows.Forms;
using PDFKeeper.Core.Presentation.Interfaces.Help;
using PDFKeeper.Core.Documents.Models;

namespace PDFKeeper.WinForms.Dialogs.Services
{
    /// <summary>
    /// Implements <see cref="IDialogService"/> to show the <see cref="SetDateTimeAddedForm"/>.
    /// </summary> 
    internal sealed class SetDateTimeAddedDialogService : IDialogService
    {
        private readonly IHelpFileResolver helpFileResolver;

        /// <summary>
        /// Initializes a new instance of the <see cref="SetDateTimeAddedDialogService"/> class.
        /// </summary>
        /// <param name="helpFileResolver">
        /// The <see cref="IHelpFileResolver"/> instance.
        /// </param>
        public SetDateTimeAddedDialogService(IHelpFileResolver helpFileResolver)
        {
            this.helpFileResolver = helpFileResolver;
        }

        public string ShowDialog(string arg = null, DocumentDto documentDto = null)
        {
            using (var dialog = new SetDateTimeAddedForm(helpFileResolver))
            {
                dialog.ShowDialog(NativeWindow.FromHandle(Form.ActiveForm.Handle));

                if (dialog.DialogResult == DialogResult.OK)
                {
                    return dialog.DateTimeAdded;
                }
                else
                {
                    return null;
                }
            }
        }
    }
}
