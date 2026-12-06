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
using System.Collections.Generic;

namespace PDFKeeper.Core.Documents.Extensions
{
    /// <summary>
    /// Provides extension methods for comparing collections of <see cref="DocumentListItemDto"/>
    /// items.
    /// </summary>
    internal static class DocumentListItemExtensions
    {
        /// <summary>
        /// Determines whether two document lists contain the same items by
        /// <see cref="DocumentListItemDto.Id"/> and field values, regardless of item ordering.
        /// </summary>
        /// <param name="first">
        /// The existing list of documents.
        /// </param>
        /// <param name="second">
        /// The newly fetched list of documents to compare against.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if both lists have the same count and matching document fields;
        /// otherwise, <see langword="false"/>.
        /// </returns>
        internal static bool AreEqual(
            this IEnumerable<DocumentListItemDto> first,
            IEnumerable<DocumentListItemDto> second)
        {
            if (ReferenceEquals(first, second))
            {
                return true;
            }

            var lookup = new Dictionary<int, DocumentListItemDto>();

            foreach (var document in first)
            {
                lookup[document.Id] = document;
            }

            var secondCount = 0;
            
            foreach (var document in second)
            {
                secondCount++;

                if (!lookup.TryGetValue(document.Id, out DocumentListItemDto existing) ||
                    !SameFields(existing, document))
                {
                    return false;
                }
            }

            return secondCount == lookup.Count;
        }

        /// <summary>
        /// Determines whether two document items have matching field values.
        /// </summary>
        /// <param name="a">
        /// The first document item to compare.
        /// </param>
        /// <param name="b">
        /// The second document item to compare.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if all compared fields match;
        /// otherwise, <see langword="false"/>.
        /// </returns>
        private static bool SameFields(DocumentListItemDto a, DocumentListItemDto b)
        {
            return a.Flag == b.Flag
                && a.Title == b.Title
                && a.Author == b.Author
                && a.Subject == b.Subject
                && a.Category == b.Category
                && a.TaxYear == b.TaxYear
                && a.Added == b.Added;
        }
    }
}
