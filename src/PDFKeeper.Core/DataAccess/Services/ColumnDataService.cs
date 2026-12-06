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

using PDFKeeper.Core.DataAccess.Interfaces;
using System;
using System.Linq;

namespace PDFKeeper.Core.DataAccess.Services
{
    /// <summary>
    /// Implements <see cref="IColumnDataService"/>.
    /// </summary>
    public sealed class ColumnDataService : IColumnDataService
    {
        private readonly IDocumentRepositoryFactory documentRepositoryFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="ColumnDataService"/> class.
        /// </summary>
        /// <param name="documentRepositoryFactory">
        /// The <see cref="IDocumentRepositoryFactory"/> instance.
        /// </param>
        public ColumnDataService(IDocumentRepositoryFactory documentRepositoryFactory)
        {
            this.documentRepositoryFactory = documentRepositoryFactory;
        }

        public string[] GetAuthors(string subject, string category, string taxYear)
        {
            var documentRepository = documentRepositoryFactory.Create();
            return documentRepository.GetAuthors(subject, category, taxYear)
                .OrderBy(author => author)
                .Prepend(string.Empty)
                .ToArray();
        }

        public string[] GetSubjects(string author, string category, string taxYear)
        {
            var documentRepository = documentRepositoryFactory.Create();
            return documentRepository.GetSubjects(author, category, taxYear)
                .OrderBy(subject => subject)
                .Prepend(string.Empty)
                .ToArray();
        }

        public string[] GetCategories(string author, string subject, string taxYear)
        {
            var documentRepository = documentRepositoryFactory.Create();
            var categories = documentRepository.GetCategories(author, subject, taxYear)
                .OrderBy(category => category)
                .ToArray();
            return categories.Contains(string.Empty)
                ? categories
                : new[] { string.Empty }.Concat(categories).ToArray();
        }
        
        public string[] GetTaxYears(string author, string subject, string category)
        {
            var documentRepository = documentRepositoryFactory.Create();
            var taxYears = documentRepository.GetTaxYears(author, subject, category)
                .OrderBy(taxYear => taxYear)
                .ToArray();
            return taxYears.Contains(string.Empty)
                ? taxYears
                : new[] { string.Empty }.Concat(taxYears).ToArray();
        }

        public string[] GetRangeOfTaxYears()
        {
            return Enumerable.Range(DateTime.Now.Year - 25, 26)
                .Reverse()
                .Select(y => y.ToString())
                .Prepend(string.Empty)
                .ToArray();
        }
    }
}
