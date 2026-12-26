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

using Microsoft.Extensions.DependencyInjection;
using PDFKeeper.Core.Documents.Models;
using PDFKeeper.Core.Presentation.Interfaces.Dialogs;
using System;
using System.Windows.Forms;

namespace PDFKeeper.WinForms.Views.Services
{
    /// <summary>
    /// Implements <see cref="IDialogService"/> to show the <see cref="AddPdfForm"/>.
    /// </summary> 
    internal class AddPdfDialogService : IDialogService
    {
        private readonly IServiceProvider serviceProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="AddPdfDialogService"/> class.
        /// </summary>
        /// <param name="serviceProvider">
        /// The <see cref="IServiceProvider"/> instance.
        /// </param>
        public AddPdfDialogService(IServiceProvider serviceProvider)
        {
            this.serviceProvider = serviceProvider;
        }

        public string ShowDialog(string arg = null, DocumentDto documentDto = null)
        {
            using (var dialog = serviceProvider.GetRequiredService<AddPdfForm>())
            {
                var mainForm = (MainForm)Application.OpenForms[0];
                dialog.Initialize(arg, documentDto);
                dialog.ShowDialog(NativeWindow.FromHandle(mainForm.Handle));
            }

            return null;
        }
    }
}
