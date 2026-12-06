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

using System.Collections.Generic;

namespace PDFKeeper.Core.Documents.Models
{
    /// <summary>
    /// Maintains an in-memory collection of unique search terms entered during an active session.
    /// </summary>
    internal sealed class SearchTermHistory
    {       
        private readonly List<string> searchTerms;

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchTermHistory"/> class.
        /// </summary>
        internal SearchTermHistory()
        {
            searchTerms = new List<string>();
        }

        /// <summary>
        /// Adds the specified search term to the history if it has not already been recorded.
        /// </summary>
        /// <param name="searchTerm">
        /// The search term to add. Null, empty, or whitespace-only strings are ignored.
        /// </param>
        internal void Add(string searchTerm)
        {
            if (searchTerms.Contains(searchTerm).Equals(false))
            {
                searchTerms.Add(searchTerm);
            }
        }

        /// <summary>
        /// Gets an array of recorded search terms prefixed with <see cref="string.Empty"/> for
        /// UI dropdown binding.
        /// </summary>
        /// <returns>
        /// A <see cref="string"/> array where index 0 is <see cref="string.Empty"/>, followed by
        /// recorded unique terms.
        /// </returns>
        internal string[] GetSearchTerms()
        {
            var result = new string[searchTerms.Count + 1];
            result[0] = string.Empty;
            searchTerms.CopyTo(result, 1);
            return result;
        }
    }
}
