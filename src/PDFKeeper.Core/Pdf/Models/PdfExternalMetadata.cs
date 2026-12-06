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

namespace PDFKeeper.Core.Pdf.Models
{
    /// <summary>
    /// Represents the external metadata stored in the XML file associated with a PDF document.
    /// This class is used exclusively for XML serialization and deserialization.
    /// </summary>
    [Serializable()]
    public sealed class PdfExternalMetadata
    {
        /// <summary>
        /// Gets or sets the unique ID associated with the document.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the user entered notes associated with the document.
        /// </summary>
        public string Notes { get; set; }

        /// <summary>
        /// Gets or sets the document category associated with the document.
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the document should be flagged.
        /// </summary>
        public int Flag { get; set; }

        /// <summary>
        /// Gets or sets the tax year associated with the document.
        /// </summary>
        public string TaxYear { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether OCR should be performed on both
        /// text and image data pages.
        /// </summary>
        public bool OcrPdfTextAndImageDataPages { get; set; }
    }
}
