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

namespace PDFKeeper.Core.Documents.Models
{
    /// <summary>
    /// Represents a data transfer object for document information and content.
    /// </summary>
    public sealed class DocumentDto
    {
        /// <summary>
        /// Gets or sets the unique identifier of the document.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the title of the document.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the author of the document.
        /// </summary>
        public string Author { get; set; }

        /// <summary>
        /// Gets or sets the subject of the document.
        /// </summary>
        public string Subject { get; set; }

        /// <summary>
        /// Gets or sets the keywords associated with the document.
        /// </summary>
        public string Keywords { get; set; }

        /// <summary>
        /// Gets or sets the date and time the document was added (formatted string).
        /// </summary>
        public string Added { get; set; }

        /// <summary>
        /// Gets or sets user notes associated with the document.
        /// </summary>
        public string Notes { get; set; }

        /// <summary>
        /// Gets or sets the raw PDF file binary content.
        /// </summary>
#pragma warning disable CA1819 // Properties should not return arrays
        public byte[] Pdf { get; set; }
#pragma warning restore CA1819 // Properties should not return arrays

        /// <summary>
        /// Gets or sets the category assigned to the document.
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// Gets or sets the document flag status.
        /// </summary>
        public int Flag { get; set; }

        /// <summary>
        /// Gets or sets the tax year associated with the document.
        /// </summary>
        public string TaxYear { get; set; }

        /// <summary>
        /// Gets or sets extracted text annotations from the PDF document.
        /// </summary>
        public string TextAnnotations { get; set; }

        /// <summary>
        /// Gets or sets the extracted full-text content of the document.
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// Gets or sets search result snippets matching a search query.
        /// </summary>
        public string SearchTermSnippets { get; set; }
    }
}
