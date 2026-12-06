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

namespace PDFKeeper.Core.DataAccess.Interfaces
{
    /// <summary>
    /// Provides an abstraction for retrieving column-based data for filtering and selection.
    /// </summary>
    public interface IColumnDataService
    {
        /// <summary>
        /// Retrieves all Authors by Subject, Category, and Tax Year from the repository.
        /// </summary>
        /// <param name="subject">
        /// The document subject filter.
        /// </param>
        /// <param name="category">
        /// The document category filter.
        /// </param>
        /// <param name="taxYear">
        /// The document tax year filter.
        /// </param>
        /// <returns>
        /// An array of author names, including an empty entry for no selection.
        /// </returns>
        string[] GetAuthors(string subject, string category, string taxYear);

        /// <summary>
        /// Retrieves all Subjects by Author, Category, and Tax Year from the repository.
        /// </summary>
        /// <param name="author">
        /// The document author filter.
        /// </param>
        /// <param name="category">
        /// The document category filter.
        /// </param>
        /// <param name="taxYear">
        /// The document tax year filter.
        /// </param>
        /// <returns>
        /// An array of subjects, including an empty entry for no selection.
        /// </returns>
        string[] GetSubjects(string author, string category, string taxYear);

        /// <summary>
        /// Retrieves all Categories by Author, Subject, and Tax Year from the repository.
        /// </summary>
        /// <param name="author">
        /// The document author filter.
        /// </param>
        /// <param name="subject">
        /// The document subject filter.
        /// </param>
        /// <param name="taxYear">
        /// The document tax year filter.
        /// </param>
        /// <returns>
        /// An array of categories, including an empty entry for no selection.
        /// </returns>
        string[] GetCategories(string author, string subject, string taxYear);

        /// <summary>
        /// Retrieves all Tax Years by Author, Subject, and Category from the repository.
        /// </summary>
        /// <param name="author">
        /// The document author filter.
        /// </param>
        /// <param name="subject">
        /// The document subject filter.
        /// </param>
        /// <param name="category">
        /// The document category filter.
        /// </param>
        /// <returns>
        /// An array of tax years, including an empty entry for no selection.
        /// </returns>
        string[] GetTaxYears(string author, string subject, string category);

        /// <summary>
        /// Returns a range of Tax Years starting with the last 25 years and 1 year into
        /// the future.
        /// </summary>
        /// <returns>
        /// An array of tax years, including an empty entry for no selection.
        /// </returns>
        string[] GetRangeOfTaxYears();
    }
}
