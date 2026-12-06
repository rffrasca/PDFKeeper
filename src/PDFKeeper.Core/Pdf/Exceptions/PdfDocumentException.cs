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

using System;

namespace PDFKeeper.Core.Pdf.Exceptions
{
    /// <summary>
    /// Exception thrown when a PDF document is corrupt, unreadable, or improperly formatted.
    /// </summary>
    public sealed class PdfDocumentException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PdfDocumentException"/> class.
        /// </summary>
        public PdfDocumentException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PdfDocumentException"/> class.
        /// </summary>
        /// <param name="message">
        /// The message that describes the error.
        /// </param>
        public PdfDocumentException(string message) : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PdfDocumentException"/> class.
        /// </summary>
        /// <param name="message">
        /// The error message that explains the reason for the exception.
        /// </param>
        /// <param name="innerException">
        /// The exception that is the cause of the current exception, or a <see langword="null"/>
        /// reference if no inner exception is specified.
        /// </param>
        public PdfDocumentException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
