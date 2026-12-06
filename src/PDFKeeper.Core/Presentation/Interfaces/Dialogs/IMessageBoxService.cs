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

using PDFKeeper.Core.Presentation.Enums;

namespace PDFKeeper.Core.Presentation.Interfaces.Dialogs
{
    /// <summary>
    /// Provides an abstraction for displaying message and question dialogs to the user.
    /// </summary>
    public interface IMessageBoxService
    {
        /// <summary>
        /// Displays a message to the user, optionally indicating an error.
        /// </summary>
        /// <param name="message">
        /// The message text to display.
        /// </param>
        /// <param name="isError">
        /// <see langword="true"/> to display an error icon; otherwise, <see langword="false"/>.
        /// </param>
        void ShowMessage(string message, bool isError = false);

        /// <summary>
        /// Displays a question dialog with the specified message and optional Cancel button.
        /// </summary>
        /// <param name="message">
        /// The question text to display in the dialog.
        /// </param>
        /// <param name="showCancel">
        /// <see langword="true"/> to display Yes/No/Cancel buttons; otherwise, Yes/No.
        /// </param>
        /// <returns>
        /// A <see cref="QuestionResult"/> indicating the user's selection.
        /// </returns>
        QuestionResult ShowQuestion(string message, bool showCancel = false);
    }
}
