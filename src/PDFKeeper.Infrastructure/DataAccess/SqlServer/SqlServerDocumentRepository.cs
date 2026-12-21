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

using PDFKeeper.Core.DataAccess.Exceptions;
using PDFKeeper.Core.DataAccess.Interfaces;
using PDFKeeper.Core.Documents.Interfaces;
using PDFKeeper.Core.Documents.Models;
using PDFKeeper.Core.Pdf.Interfaces.Caching;
using SoftCircuits.FullTextSearchQuery;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace PDFKeeper.Infrastructure.DataAccess.SqlServer
{
    /// <summary>
    /// Implements <see cref="IDocumentRepository"/> for SQL Server.
    /// </summary>
    [CLSCompliant(false)]
    public sealed class SqlServerDocumentRepository : DocumentRepositoryBase, IDocumentRepository
    {
        private readonly IDocumentListStateTracker documentListStateTracker;
        private readonly SqlServerDbConnectionFactory dbConnectionFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlServerDocumentRepository"/> class.
        /// </summary>
        /// <param name="dbSessionManager">
        /// The <see cref="IDbSessionManager"/> instance.
        /// </param>
        /// <param name="documentListStateTracker">
        /// The <see cref="IDocumentListStateTracker"/> instance.
        /// </param>
        /// <param name="pdfMemoryCache">
        /// The <see cref="IPdfMemoryCache"/> instance.
        /// </param>
        public SqlServerDocumentRepository(
            IDbSessionManager dbSessionManager,
            IDocumentListStateTracker documentListStateTracker,
            IPdfMemoryCache pdfMemoryCache) : base(pdfMemoryCache)
        {
            this.documentListStateTracker = documentListStateTracker;
            dbConnectionFactory = new SqlServerDbConnectionFactory(dbSessionManager);
        }

        public bool HasSearchTermSnippets => false;

        public int GetNotesColumnLength()
        {
            return 0;
        }

        public IEnumerable<DocumentListItemDto> GetDocumentsBySearchTerm(string searchTerm)
        {
            var results = new List<DocumentListItemDto>();
            var sql = "select doc_id,doc_title,doc_author,doc_subject,doc_category, " +
                "doc_tax_year,doc_added,doc_flag from docs where contains(*, @doc_dummy)";

            try
            {
                using (var connection = CreateConnection())
                {
                    using (var command = new SqlCommand(sql, connection))
                    {
                        var ftsQuery = new FtsQuery();
                        command.Parameters.AddWithValue(
                            "@doc_dummy",
                            ftsQuery.Transform(searchTerm));

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                results.Add(new DocumentListItemDto
                                {
                                    Id = Convert.ToInt32(reader["doc_id"]),
                                    Title = reader["doc_title"].ToString(),
                                    Author = reader["doc_author"].ToString(),
                                    Subject = reader["doc_subject"].ToString(),
                                    Category = reader["doc_category"].ToString(),
                                    TaxYear = reader["doc_tax_year"].ToString(),
                                    Added = reader["doc_added"].ToString(),
                                    Flag = Convert.ToInt32(reader["doc_flag"])
                                });
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DatabaseException(ex.Message);
            }

            return results;
        }

        public IEnumerable<DocumentListItemDto> GetDocumentsByCriteria(
            string author,
            string subject,
            string category,
            string taxYear)
        {
            var results = new List<DocumentListItemDto>();

            if (string.IsNullOrEmpty(author))
            {
                author = null;
            }

            if (string.IsNullOrEmpty(subject))
            {
                subject = null;
            }

            if (string.IsNullOrEmpty(category))
            {
                category = null;
            }

            if (string.IsNullOrEmpty(taxYear))
            {
                taxYear = null;
            }

            var sql = "select doc_id,doc_title,doc_author,doc_subject,doc_category, " +
                "doc_tax_year,doc_added,doc_flag from docs " +
                "where (@doc_author is NULL or doc_author = @doc_author) " +
                "and (@doc_subject is NULL or doc_subject = @doc_subject) " +
                "and (@doc_category is NULL or doc_category = @doc_category) " +
                "and (@doc_tax_year is NULL or doc_tax_year = @doc_tax_year) ";

            try
            {
                using (var connection = CreateConnection())
                {
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@doc_author",
                            author ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue(
                            "@doc_subject",
                            subject ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue(
                            "@doc_category",
                            category ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue(
                            "@doc_tax_year",
                            taxYear ?? (object)DBNull.Value);

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                results.Add(new DocumentListItemDto
                                {
                                    Id = Convert.ToInt32(reader["doc_id"]),
                                    Title = reader["doc_title"].ToString(),
                                    Author = reader["doc_author"].ToString(),
                                    Subject = reader["doc_subject"].ToString(),
                                    Category = reader["doc_category"].ToString(),
                                    TaxYear = reader["doc_tax_year"].ToString(),
                                    Added = reader["doc_added"].ToString(),
                                    Flag = Convert.ToInt32(reader["doc_flag"])
                                });
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DatabaseException(ex.Message);
            }

            return results;
        }

        public IEnumerable<DocumentListItemDto> GetDocumentsByDateAdded(string dateAdded)
        {
            var results = new List<DocumentListItemDto>();
            var sql = "select doc_id,doc_title,doc_author,doc_subject,doc_category, " +
                "doc_tax_year,doc_added,doc_flag from docs " +
                "where doc_added like @doc_added";

            try
            {
                using (var connection = CreateConnection())
                {
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@doc_added", dateAdded + "%");

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                results.Add(new DocumentListItemDto
                                {
                                    Id = Convert.ToInt32(reader["doc_id"]),
                                    Title = reader["doc_title"].ToString(),
                                    Author = reader["doc_author"].ToString(),
                                    Subject = reader["doc_subject"].ToString(),
                                    Category = reader["doc_category"].ToString(),
                                    TaxYear = reader["doc_tax_year"].ToString(),
                                    Added = reader["doc_added"].ToString(),
                                    Flag = Convert.ToInt32(reader["doc_flag"])
                                });
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DatabaseException(ex.Message);
            }

            return results;
        }

        public IEnumerable<DocumentListItemDto> GetFlaggedDocuments()
        {
            var results = new List<DocumentListItemDto>();
            var sql = "select doc_id,doc_title,doc_author,doc_subject,doc_category, " +
                "doc_tax_year,doc_added,doc_flag from docs where doc_flag = 1";

            try
            {
                using (var connection = CreateConnection())
                {
                    using (var command = new SqlCommand(sql, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                results.Add(new DocumentListItemDto
                                {
                                    Id = Convert.ToInt32(reader["doc_id"]),
                                    Title = reader["doc_title"].ToString(),
                                    Author = reader["doc_author"].ToString(),
                                    Subject = reader["doc_subject"].ToString(),
                                    Category = reader["doc_category"].ToString(),
                                    TaxYear = reader["doc_tax_year"].ToString(),
                                    Added = reader["doc_added"].ToString(),
                                    Flag = Convert.ToInt32(reader["doc_flag"])
                                });
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DatabaseException(ex.Message);
            }

            return results;
        }

        public IEnumerable<DocumentListItemDto> GetAllDocuments()
        {
            var results = new List<DocumentListItemDto>();
            var sql = "select doc_id,doc_title,doc_author,doc_subject,doc_category, " +
                "doc_tax_year,doc_added,doc_flag from docs";

            try
            {
                using (var connection = CreateConnection())
                {
                    using (var command = new SqlCommand(sql, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                results.Add(new DocumentListItemDto
                                {
                                    Id = Convert.ToInt32(reader["doc_id"]),
                                    Title = reader["doc_title"].ToString(),
                                    Author = reader["doc_author"].ToString(),
                                    Subject = reader["doc_subject"].ToString(),
                                    Category = reader["doc_category"].ToString(),
                                    TaxYear = reader["doc_tax_year"].ToString(),
                                    Added = reader["doc_added"].ToString(),
                                    Flag = Convert.ToInt32(reader["doc_flag"])
                                });
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DatabaseException(ex.Message);
            }

            return results;
        }

        public IEnumerable<string> GetAuthors(string subject, string category, string taxYear)
        {
            var results = new List<string>();

            if (string.IsNullOrEmpty(subject))
            {
                subject = null;
            }

            if (string.IsNullOrEmpty(category))
            {
                category = null;
            }

            if (string.IsNullOrEmpty(taxYear))
            {
                taxYear = null;
            }

            var sql = "select doc_author from docs " +
                "where (@doc_subject is NULL or doc_subject = @doc_subject) " +
                "and (@doc_category is NULL or doc_category = @doc_category) " +
                "and (@doc_tax_year is NULL or doc_tax_year = @doc_tax_year) " +
                "group by doc_author";

            try
            {
                using (var connection = CreateConnection())
                {
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@doc_subject",
                            subject ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue(
                            "@doc_category",
                            category ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue(
                            "@doc_tax_year",
                            taxYear ?? (object)DBNull.Value);

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                results.Add(reader["doc_author"].ToString());
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DatabaseException(ex.Message);
            }

            return results;
        }
        
        public IEnumerable<string> GetSubjects(string author, string category, string taxYear)
        {
            var results = new List<string>();

            if (string.IsNullOrEmpty(author))
            {
                author = null;
            }

            if (string.IsNullOrEmpty(category))
            {
                category = null;
            }

            if (string.IsNullOrEmpty(taxYear))
            {
                taxYear = null;
            }

            var sql = "select doc_subject from docs " +
                "where (@doc_author is NULL or doc_author = @doc_author) " +
                "and (@doc_category is NULL or doc_category = @doc_category) " +
                "and (@doc_tax_year is NULL or doc_tax_year = @doc_tax_year) " +
                "group by doc_subject";

            try
            {
                using (var connection = CreateConnection())
                {
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@doc_author",
                            author ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue(
                            "@doc_category",
                            category ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue(
                            "@doc_tax_year",
                            taxYear ?? (object)DBNull.Value);

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                results.Add(reader["doc_subject"].ToString());
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DatabaseException(ex.Message);
            }

            return results;
        }

        public IEnumerable<string> GetCategories(string author, string subject, string taxYear)
        {
            var results = new List<string>();

            if (string.IsNullOrEmpty(author))
            {
                author = null;
            }

            if (string.IsNullOrEmpty(subject))
            {
                subject = null;
            }

            if (string.IsNullOrEmpty(taxYear))
            {
                taxYear = null;
            }

            var sql = "select doc_category from docs " +
                "where (@doc_author is NULL or doc_author = @doc_author) " +
                "and (@doc_subject is NULL or doc_subject = @doc_subject) " +
                "and (@doc_tax_year is NULL or doc_tax_year = @doc_tax_year) " +
                "group by doc_category";

            try
            {
                using (var connection = CreateConnection())
                {
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@doc_author",
                            author ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue(
                            "@doc_subject",
                            subject ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue(
                            "@doc_tax_year",
                            taxYear ?? (object)DBNull.Value);

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                results.Add(reader["doc_category"].ToString());
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DatabaseException(ex.Message);
            }

            return results;
        }

        public IEnumerable<string> GetTaxYears(string author, string subject, string category)
        {
            var results = new List<string>();

            if (string.IsNullOrEmpty(author))
            {
                author = null;
            }

            if (string.IsNullOrEmpty(subject))
            {
                subject = null;
            }

            if (string.IsNullOrEmpty(category))
            {
                category = null;
            }

            var sql = "select doc_tax_year from docs " +
                "where (@doc_author is NULL or doc_author = @doc_author) " +
                "and (@doc_subject is NULL or doc_subject = @doc_subject) " +
                "and (@doc_category is NULL or doc_category = @doc_category) " +
                "group by doc_tax_year";

            try
            {
                using (var connection = CreateConnection())
                {
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@doc_author",
                            author ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue(
                            "@doc_subject",
                            subject ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue(
                            "@doc_category",
                            category ?? (object)DBNull.Value);

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                results.Add(reader["doc_tax_year"].ToString());
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DatabaseException(ex.Message);
            }

            return results;
        }

        public DocumentDto GetDocument(int id, string searchTerm)
        {
            const string sql =
                "select doc_title,doc_author,doc_subject,doc_keywords,doc_added,doc_notes," +
                "doc_category,doc_flag,doc_tax_year,doc_text from docs where doc_id = @doc_id";

            var document = new DocumentDto
            {
                Id = id
            };

            try
            {
                using (var connection = CreateConnection())
                {
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@doc_id", id);

                        using (var reader = command.ExecuteReader())
                        {
                            reader.Read();
                            document.Id = id;
                            document.Title = reader["doc_title"].ToString();
                            document.Author = reader["doc_author"].ToString();
                            document.Subject = reader["doc_subject"].ToString();
                            document.Keywords = reader["doc_keywords"].ToString();
                            document.Added = reader["doc_added"].ToString();
                            document.Notes = reader["doc_notes"].ToString();
                            document.Category = reader["doc_category"].ToString();
                            document.Flag = Convert.ToInt32(reader["doc_flag"]);
                            document.TaxYear = reader["doc_tax_year"].ToString();
                            document.Text = reader["doc_text"].ToString();
                            document.SearchTermSnippets = string.Empty;
                        }
                    }
                }

                document.Pdf = GetPdfWithCache(id, GetPdfHash, GetPdfBytes);
                return document;
            }
            catch (SqlException ex)
            {
                throw new DatabaseException(ex.Message);
            }
        }

        public void InsertDocument(DocumentDto documentDto)
        {
            if (documentDto is null)
            {
                throw new ArgumentNullException(nameof(documentDto));
            }

            var sql = "insert into docs values(" +
                      "@doc_title," +
                      "@doc_author," +
                      "@doc_subject," +
                      "@doc_keywords," +
                      "@doc_added," +
                      "@doc_notes," +
                      "@doc_pdf," +
                      "@doc_category," +
                      "@doc_flag," +
                      "@doc_tax_year," +
                      "@doc_text_annotations," +
                      "@doc_text)";

            try
            {
                using (var connection = CreateConnection())
                {
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@doc_title", documentDto.Title);
                        command.Parameters.AddWithValue("@doc_author", documentDto.Author);
                        command.Parameters.AddWithValue("@doc_subject", documentDto.Subject);
                        command.Parameters.AddWithValue("@doc_keywords", documentDto.Keywords);
                        command.Parameters.AddWithValue("@doc_added", documentDto.Added);
                        command.Parameters.Add(
                            "@doc_notes",
                            SqlDbType.NVarChar,
                            -1).Value = documentDto.Notes;
                        command.Parameters.Add(
                            "@doc_pdf",
                            SqlDbType.VarBinary,
                            -1).Value = documentDto.Pdf;
                        command.Parameters.AddWithValue("@doc_category", documentDto.Category);
                        command.Parameters.AddWithValue("@doc_flag", documentDto.Flag);
                        command.Parameters.AddWithValue("@doc_tax_year", documentDto.TaxYear);
                        command.Parameters.Add(
                            "@doc_text_annotations",
                            SqlDbType.NVarChar,
                            -1).Value = documentDto.TextAnnotations;
                        command.Parameters.Add(
                            "@doc_text",
                            SqlDbType.NVarChar,
                            -1).Value = documentDto.Text;
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DatabaseException(ex.Message);
            }
            finally
            {
                documentListStateTracker.HasChanges = true;
            }
        }

        public void UpdateDocument(DocumentDto documentDto, bool updatePdf = false)
        {
            if (documentDto is null)
            {
                throw new ArgumentNullException(nameof(documentDto));
            }

            var sql = "update docs set " +
                      "doc_title = @doc_title," +
                      "doc_author = @doc_author," +
                      "doc_subject = @doc_subject,";

            if (!updatePdf)
            {
                sql += "doc_added = @doc_added," +
                       "doc_notes = @doc_notes,";
            }
            else
            {
                sql += "doc_pdf = @doc_pdf,";
            }

            sql += "doc_category = @doc_category," +
                   "doc_tax_year = @doc_tax_year," +
                   "doc_flag = @doc_flag," +
                   "doc_text_annotations = @doc_text_annotations," +
                   "doc_text = @doc_text where doc_id = @doc_id";

            try
            {
                using (var connection = CreateConnection())
                {
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@doc_title", documentDto.Title);
                        command.Parameters.AddWithValue("@doc_author", documentDto.Author);
                        command.Parameters.AddWithValue("@doc_subject", documentDto.Subject);

                        if (!updatePdf)
                        {
                            command.Parameters.AddWithValue("@doc_added", documentDto.Added);
                            command.Parameters.Add(
                                "@doc_notes",
                                SqlDbType.NVarChar,
                                -1).Value = documentDto.Notes;
                        }
                        else
                        {
                            command.Parameters.Add(
                                "@doc_pdf",
                                SqlDbType.VarBinary,
                                -1).Value = documentDto.Pdf;
                        }

                        command.Parameters.AddWithValue("@doc_category", documentDto.Category);
                        command.Parameters.AddWithValue("@doc_tax_year", documentDto.TaxYear);
                        command.Parameters.AddWithValue("@doc_flag", documentDto.Flag);

                        if (documentDto.TextAnnotations == null)
                        {
                            command.Parameters.AddWithValue("@doc_text_annotations", DBNull.Value);
                        }
                        else
                        {
                            command.Parameters.Add(
                                "@doc_text_annotations",
                                SqlDbType.NVarChar,
                                -1).Value = documentDto.TextAnnotations;
                        }

                        command.Parameters.Add(
                            "@doc_text",
                            SqlDbType.NVarChar,
                            -1).Value = documentDto.Text;
                        command.Parameters.AddWithValue("@doc_id", documentDto.Id);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DatabaseException(ex.Message);
            }
            finally
            {
                documentListStateTracker.HasChanges = true;
            }
        }

        public void DeleteDocument(int id)
        {
            var sql = "delete from docs where doc_id = @doc_id";

            try
            {
                using (var connection = CreateConnection())
                {
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@doc_id", id);
                        command.ExecuteNonQuery();
                    }
                }

                pdfMemoryCache.RemovePdf(id);
            }
            catch (SqlException ex)
            {
                throw new DatabaseException(ex.Message);
            }
            finally
            {
                documentListStateTracker.HasChanges = true;
            }
        }

        protected override byte[] GetPdfHash(int id)
        {
            using (var sha = SHA256.Create())
            {
                return sha.ComputeHash(GetPdfBytes(id));
            }
        }

        protected override byte[] GetPdfBytes(int id)
        {
            const string sql = "select doc_pdf from docs where doc_id = @doc_id";

            using (var connection = CreateConnection())
            {
                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@doc_id", id);

                    using (var reader = command.ExecuteReader())
                    {
                        reader.Read();
                        return (byte[])reader["doc_pdf"];
                    }
                }
            }
        }

        /// <summary>
        /// Creates and returns an open <see cref="SqlConnection"/> instance.
        /// </summary>
        /// <returns>
        /// A <see cref="SqlConnection"/> instance.
        /// </returns>
        private SqlConnection CreateConnection()
        {
            return (SqlConnection)dbConnectionFactory.Create();
        }
    }
}
