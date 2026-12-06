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

namespace PDFKeeper.Core.DataAccess.Interfaces
{
    /// <summary>
    /// Provides an abstraction for document repository operations.
    /// </summary>
    public interface IDocumentRepository
    {
        /// <summary>
        /// Gets a value indicating whether the database supports search term snippets.
        /// </summary>
        bool HasSearchTermSnippets { get; }

        /// <summary>
        /// Gets the length of the DOC_NOTES column in the DOCS table.
        /// </summary>
        /// <returns>
        /// The length of the column or 0 when <see cref="IDbSessionManager.DbProvider"/> is not
        /// <see cref="DbProviderType.Oracle"/>.
        /// </returns>
        /// <exception cref="DatabaseException">
        /// Thrown when a database error occurs.
        /// </exception>
        int GetNotesColumnLength();

        /// <summary>
        /// Gets a list of documents in the database by search term.
        /// </summary>
        /// <param name="searchTerm">
        /// The search term.
        /// </param>
        /// <returns>
        /// A collection of <see cref="DocumentListItemDto"/> instances.
        /// </returns>
        /// <exception cref="DatabaseException">
        /// Thrown when a database error occurs.
        /// </exception>
        IEnumerable<DocumentListItemDto> GetDocumentsBySearchTerm(string searchTerm);

        /// <summary>
        /// Gets a list of documents in the database by Author, Subject, Category, and Tax Year.
        /// </summary>
        /// <param name="author">
        /// The Author or <see langword="null"/>.
        /// </param>
        /// <param name="subject">
        /// The Subject or <see langword="null"/>.
        /// </param>
        /// <param name="category">
        /// The Category or <see langword="null"/>.
        /// </param>
        /// <param name="taxYear">
        /// The Tax Year or <see langword="null"/>.
        /// </param>
        /// <returns>
        /// A collection of <see cref="DocumentListItemDto"/> instances.
        /// </returns>
        /// <exception cref="DatabaseException">
        /// Thrown when a database error occurs.
        /// </exception>
        IEnumerable<DocumentListItemDto> GetDocumentsByCriteria(
            string author,
            string subject,
            string category,
            string taxYear);

        /// <summary>
        /// Gets a list of documents in the database by Date Added.
        /// </summary>
        /// <param name="dateAdded">
        /// The Date Added in YYYY-MM-DD format.
        /// </param>
        /// <returns>
        /// A collection of <see cref="DocumentListItemDto"/> instances.
        /// </returns>
        /// <exception cref="DatabaseException">
        /// Thrown when a database error occurs.
        /// </exception>
        IEnumerable<DocumentListItemDto> GetDocumentsByDateAdded(string dateAdded);

        /// <summary>
        /// Gets a list of all flagged documents in the database.
        /// </summary>
        /// <returns>
        /// A collection of <see cref="DocumentListItemDto"/> instances.
        /// </returns>
        /// <exception cref="DatabaseException">
        /// Thrown when a database error occurs.
        /// </exception>
        IEnumerable<DocumentListItemDto> GetFlaggedDocuments();

        /// <summary>
        /// Gets a list of all documents in the database.
        /// </summary>
        /// <returns>
        /// A collection of <see cref="DocumentListItemDto"/> instances.
        /// </returns>
        /// <exception cref="DatabaseException">
        /// Thrown when a database error occurs.
        /// </exception>
        IEnumerable<DocumentListItemDto> GetAllDocuments();

        /// <summary>
        /// Gets Authors by Subject, Category, and Tax Year from the database.
        /// </summary>
        /// <param name="subject">
        /// The Subject or <see langword="null"/>.
        /// </param>
        /// <param name="category">
        /// The Category or <see langword="null"/>.
        /// </param>
        /// <param name="taxYear">
        /// The Tax Year or <see langword="null"/>.
        /// </param>
        /// <returns>
        /// A collection of author names.
        /// </returns>
        /// <exception cref="DatabaseException">
        /// Thrown when a database error occurs.
        /// </exception>
        IEnumerable<string> GetAuthors(string subject, string category, string taxYear);

        /// <summary>
        /// Gets Subjects by Author, Category, and Tax Year from the database.
        /// </summary>
        /// <param name="author">
        /// The Author or <see langword="null"/>.
        /// </param>
        /// <param name="category">
        /// The Category or <see langword="null"/>.
        /// </param>
        /// <param name="taxYear">
        /// The Tax Year or <see langword="null"/>.
        /// </param>
        /// <returns>
        /// A collection of subject names.</returns>
        /// <exception cref="DatabaseException">
        /// Thrown when a database error occurs.
        /// </exception>
        IEnumerable<string> GetSubjects(string author, string category, string taxYear);

        /// <summary>
        /// Gets Categories by Author, Subject, and Tax Year from the database.
        /// </summary>
        /// <param name="author">
        /// The Author or <see langword="null"/>.
        /// </param>
        /// <param name="subject">
        /// The Subject or <see langword="null"/>.
        /// </param>
        /// <param name="taxYear">
        /// The Tax Year or <see langword="null"/>.
        /// </param>
        /// <returns>
        /// A collection of category names.
        /// </returns>
        /// <exception cref="DatabaseException">
        /// Thrown when a database error occurs.
        /// </exception>
        IEnumerable<string> GetCategories(string author, string subject, string taxYear);

        /// <summary>
        /// Gets Tax Years by Author, Subject, and Category from the database.
        /// </summary>
        /// <param name="author">
        /// The Author or <see langword="null"/>.
        /// </param>
        /// <param name="subject">
        /// The Subject or <see langword="null"/>.
        /// </param>
        /// <param name="category">
        /// The Category or <see langword="null"/>.
        /// </param>
        /// <returns>
        /// A collection of tax year strings.
        /// </returns>
        /// <exception cref="DatabaseException">
        /// Thrown when a database error occurs.
        /// </exception>
        IEnumerable<string> GetTaxYears(string author, string subject, string category);

        /// <summary>
        /// Gets the document from the database.
        /// </summary>
        /// <param name="id">
        /// The document ID.
        /// </param>
        /// <param name="searchTerm">
        /// The specified search term or <see langword="null"/>.
        /// </param>
        /// <returns>
        /// A <see cref="DocumentDto"/> instance.
        /// </returns>
        /// <exception cref="DatabaseException">
        /// Thrown when a database error occurs.
        /// </exception>
        DocumentDto GetDocument(int id, string searchTerm);

        /// <summary>
        /// Inserts the <see cref="DocumentDto"/> into the database.
        /// </summary>
        /// <param name="documentDto">
        /// The <see cref="DocumentDto"/> instance.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="documentDto"/> is <see langword="null"/>.
        /// </exception>
        /// <exception cref="DatabaseException">
        /// Thrown when a database error occurs.
        /// </exception>
        void InsertDocument(DocumentDto documentDto);

        /// <summary>
        /// Updates the specified <see cref="DocumentDto"/> in the database.
        /// <para>
        /// By default, only the metadata columns will be updated. 
        /// The doc_pdf column will only be updated when <paramref name="updatePdf"/> is
        /// <see langword="true"/>.
        /// </para>
        /// </summary>
        /// <param name="documentDto">
        /// The <see cref="DocumentDto"/> instance containing the updated data.
        /// </param>
        /// <param name="updatePdf">
        /// A value indicating whether the PDF content should also be updated.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="documentDto"/> is <see langword="null"/>.
        /// </exception>
        /// <exception cref="DatabaseException">
        /// Thrown when a database error occurs.
        /// </exception>
        void UpdateDocument(DocumentDto documentDto, bool updatePdf = false);

        /// <summary>
        /// Deletes the document from the database.
        /// </summary>
        /// <param name="id">
        /// The document ID.
        /// </param>
        /// <exception cref="DatabaseException">
        /// Thrown when a database error occurs.
        /// </exception>
        void DeleteDocument(int id);
    }
}
