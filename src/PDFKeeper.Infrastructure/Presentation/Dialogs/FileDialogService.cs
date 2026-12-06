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

namespace PDFKeeper.Infrastructure.Presentation.Dialogs
{
    /// <summary>
    /// Implements <see cref="IFileDialogService"/>.
    /// </summary>
    public sealed class FileDialogService : IFileDialogService
    {
        public string ShowOpenFileDialog(string filter, string fileName = null)
        {
            using (var openFileDialog = new OpenFileDialog())
            {
                var activeForm = Form.ActiveForm;
                DialogCenteringHook.InstallHook(activeForm.Handle);
                openFileDialog.Filter = filter;
                openFileDialog.FileName = fileName;
                openFileDialog.ShowDialog(NativeWindow.FromHandle(activeForm.Handle));
                return openFileDialog.FileName;
            }
        }

        public string ShowSaveFileDialog(string filter, string defaultFileName = null)
        {
            using (var saveFileDialog = new SaveFileDialog())
            {
                var activeForm = Form.ActiveForm;
                DialogCenteringHook.InstallHook(activeForm.Handle);
                saveFileDialog.Filter = filter;
                saveFileDialog.FileName = defaultFileName;

                if (saveFileDialog.ShowDialog(
                    NativeWindow.FromHandle(activeForm.Handle)) == DialogResult.OK)
                {
                    return saveFileDialog.FileName;
                }
                else
                {
                    return null;
                }
            }
        }
    }
}
