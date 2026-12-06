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
    /// Represents parameters for finding documents based on various criteria such as
    /// search term, selections, date added, flagged documents, or all documents.
    /// </summary>
    public sealed class FindDocumentsParam
    {
        private bool findBySearchTermChecked;
        private bool findBySelectionsChecked;
        private bool findByDateAddedChecked;
        private bool findFlaggedDocumentsChecked;
        private bool allDocumentsChecked;

        /// <summary>
        /// Gets or sets a value indicating whether the find should be performed by
        /// search term. When set to <see langword="true"/>, all other options are set
        /// to <see langword="false"/>.
        /// </summary>
        public bool FindBySearchTermChecked
        {
            get => findBySearchTermChecked;
            set
            {
                findBySearchTermChecked = value;
                
                if (findBySearchTermChecked)
                {
                    FindBySelectionsChecked = false;
                    FindByDateAddedChecked = false;
                    FindFlaggedDocumentsChecked = false;
                    AllDocumentsChecked = false;
                }
            }
        }

        /// <summary>
        /// Gets or sets the search term to be used when finding by search term.
        /// </summary>
        public string SearchTerm { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the find should be performed by
        /// selections. When set to <see langword="true"/>, all other options are set
        /// to <see langword="false"/>.
        /// </summary>
        public bool FindBySelectionsChecked
        {
            get => findBySelectionsChecked;
            set
            {
                findBySelectionsChecked = value;
                
                if (findBySelectionsChecked)
                {
                    FindBySearchTermChecked = false;
                    FindByDateAddedChecked = false;
                    FindFlaggedDocumentsChecked = false;
                    AllDocumentsChecked = false;
                }
            }
        }

        /// <summary>
        /// Gets or sets the author to be used when finding by selections.
        /// </summary>
        public string Author { get; set; }

        /// <summary>
        /// Gets or sets the subject to be used when finding by selections.
        /// </summary>
        public string Subject { get; set; }

        /// <summary>
        /// Gets or sets the category to be used when finding by selections.
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// Gets or sets the tax year to be used when finding by selections.
        /// </summary>
        public string TaxYear { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the find should be performed by date added.
        /// </summary>
        public bool FindByDateAddedChecked
        {
            get => findByDateAddedChecked;
            set
            {
                findByDateAddedChecked = value;
                
                if (findByDateAddedChecked)
                {
                    FindBySearchTermChecked = false;
                    FindBySelectionsChecked = false;
                    FindFlaggedDocumentsChecked = false;
                    AllDocumentsChecked = false;
                }
            }
        }

        /// <summary>
        /// Gets or sets the date added to be used when finding by date added.
        /// </summary>
        public string DateAdded { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the find should be performed by listing
        /// flagged documents. When set to <see langword="true"/>, all other options are set
        /// to <see langword="false"/>.
        /// </summary>
        public bool FindFlaggedDocumentsChecked
        {
            get => findFlaggedDocumentsChecked;
            set
            {
                findFlaggedDocumentsChecked = value;
                
                if (findFlaggedDocumentsChecked)
                {
                    FindBySearchTermChecked = false;
                    FindBySelectionsChecked = false;
                    FindByDateAddedChecked = false;
                    AllDocumentsChecked = false;
                }
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the find should be performed by listing
        /// all documents.
        /// </summary>
        public bool AllDocumentsChecked
        {
            get => allDocumentsChecked;
            set
            {
                allDocumentsChecked = value;

                if (allDocumentsChecked)
                {
                    FindBySearchTermChecked = false;
                    FindBySelectionsChecked = false;
                    FindByDateAddedChecked = false;
                    FindFlaggedDocumentsChecked = false;
                }
            }
        }
    }
}
