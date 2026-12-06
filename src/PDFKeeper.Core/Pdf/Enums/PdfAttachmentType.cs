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

namespace PDFKeeper.Core.Pdf.Enums
{
    /// <summary>
    /// Defines the type of attachments that may exist in PDF files.
    /// </summary>
    public enum PdfAttachmentType
    {
        /// <summary>
        /// Standard PDF attachments stored in the document-level file attachment dictionary.
        /// </summary>
        Attachment,

        /// <summary>
        /// Embedded file streams stored within the PDF structure.
        /// </summary>
        EmbeddedFile
    }
}
