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

using PDFKeeper.Core.Documents.Models;

namespace PDFKeeper.Core.Presentation.Interfaces.Dialogs
{
    /// <summary>
    /// Provides an abstraction for displaying dialogs and retrieving user input.
    /// </summary>
    public interface IDialogService
    {
        /// <summary>
        /// Displays a dialog modally with optional input context and document data.
        /// </summary>
        /// <param name="arg">
        /// An optional argument that specifies the input or context for the dialog.
        /// </param>
        /// <param name="documentDto">
        /// An optional <see cref="DocumentDto"/> instance to be passed to the dialog.
        /// </param>
        /// <returns>
        /// A <see cref="string"/> containing the result from the dialog, or <see langword="null"/>
        /// if the dialog was canceled.
        /// </returns>
        string ShowDialog(string arg = null, DocumentDto documentDto = null);
    }
}
