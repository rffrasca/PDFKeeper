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

namespace PDFKeeper.Core.Presentation.Interfaces
{
    /// <summary>
    /// Provides an abstraction for sending plain text documents to a system printer or
    /// previewing them.
    /// </summary>
    public interface ITextPrintingService
    {
        /// <summary>
        /// Displays the system print dialog and prints the provided text document if confirmed
        /// by the user.
        /// </summary>
        /// <param name="text">
        /// The string content to be formatted and printed.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the print dialog was confirmed and the document was sent to
        /// the printer; otherwise, <see langword="false"/> if canceled by the user.
        /// </returns>
        bool PrintText(string text);

        /// <summary>
        /// Displays a modal print preview dialog for the provided text document.
        /// </summary>
        /// <param name="text">
        /// The string content to be formatted and previewed.
        /// </param>
        void ShowPrintPreview(string text);
    }
}
