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
    /// Represents a document list item data transfer object (DTO).
    /// </summary>
    public sealed class DocumentListItemDto
    {
        /// <summary>
        /// Gets or sets the unique identifier of the document.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the document title.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the document author.
        /// </summary>
        public string Author { get; set; }

        /// <summary>
        /// Gets or sets the document subject.
        /// </summary>
        public string Subject { get; set; }

        /// <summary>
        /// Gets or sets the document category.
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// Gets or sets the tax year associated with the document.
        /// </summary>
        public string TaxYear { get; set; }

        /// <summary>
        /// Gets or sets the date the document was added.
        /// </summary>
        public string Added { get; set; }

        /// <summary>
        /// Gets or sets the flag value associated with the document.
        /// A value of <c>1</c> indicates the document is flagged; <c>0</c> indicates it is not.
        /// </summary>
        public int Flag { get; set; }
    }
}
