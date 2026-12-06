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

using Oracle.ManagedDataAccess.Client;
using PDFKeeper.Core.DataAccess.Exceptions;
using PDFKeeper.Core.DataAccess.Interfaces;
using PDFKeeper.Core.Documents.Interfaces;
using PDFKeeper.Core.Documents.Models;
using PDFKeeper.Core.Pdf.Interfaces.Caching;
using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Cryptography;

namespace PDFKeeper.Infrastructure.DataAccess.Oracle
{
    /// <summary>
    /// Implements <see cref="IDocumentRepository"/> for Oracle.
    /// </summary>
    [CLSCompliant(false)]
    public sealed class OracleDocumentRepository : DocumentRepositoryBase, IDocumentRepository
    {
        private readonly IDbSessionManager dbSessionManager;
        private readonly IDocumentListStateTracker documentListStateTracker;
        private readonly OracleDbConnectionFactory dbConnectionFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="OracleDocumentRepository"/> class.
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
        public OracleDocumentRepository(
            IDbSessionManager dbSessionManager,
            IDocumentListStateTracker documentListStateTracker,
            IPdfMemoryCache pdfMemoryCache) : base(pdfMemoryCache)
        {
            this.dbSessionManager = dbSessionManager;
            this.documentListStateTracker = documentListStateTracker;
            dbConnectionFactory = new OracleDbConnectionFactory(dbSessionManager);
        }

        public bool HasSearchTermSnippets => true;

        public int GetNotesColumnLength()
        {
            var sql = "select data_length from all_tab_columns " +
                "where table_name='DOCS' and column_name='DOC_NOTES'";

            try
            {
                using (var connection = CreateConnection())
                {
                    using (var command = new OracleCommand(sql, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            reader.Read();
                            return reader.GetInt32(0);
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                throw new DatabaseException(ex.Message);
            }
        }

        public IEnumerable<DocumentListItemDto> GetDocumentsBySearchTerm(string searchTerm)
        {
            var results = new List<DocumentListItemDto>();
            var sql = "select doc_id,doc_title,doc_author,doc_subject,doc_category, " +
                "doc_tax_year,doc_added,doc_flag from docs " +
                "where (contains(doc_dummy,:doc_dummy)) > 0";

            try
            {
                using (var connection = CreateConnection())
                {
                    using (var command = new OracleCommand(sql, connection))
                    {
                        command.BindByName = true;
                        command.Parameters.Add("doc_dummy", searchTerm);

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
            catch (OracleException ex)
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
            var sql = "select doc_id,doc_title,doc_author,doc_subject,doc_category, " +
                "doc_tax_year,doc_added,doc_flag from docs " +
                "where (:doc_author is NULL or doc_author = :doc_author) " +
                "and (:doc_subject is NULL or doc_subject = :doc_subject) " +
                "and (:doc_category is NULL or doc_category = :doc_category) " +
                "and (:doc_tax_year is NULL or doc_tax_year = :doc_tax_year) ";

            try
            {
                using (var connection = CreateConnection())
                {
                    using (var command = new OracleCommand(sql, connection))
                    {
                        command.BindByName = true;
                        command.Parameters.Add("doc_author", author);
                        command.Parameters.Add("doc_subject", subject);
                        command.Parameters.Add("doc_category", category);
                        command.Parameters.Add("doc_tax_year", taxYear);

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
            catch (OracleException ex)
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
                "where doc_added like :doc_added || '%'";

            try
            {
                using (var connection = CreateConnection())
                {
                    using (var command = new OracleCommand(sql, connection))
                    {
                        command.BindByName = true;
                        command.Parameters.Add("doc_added", dateAdded);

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
            catch (OracleException ex)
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
                    using (var command = new OracleCommand(sql, connection))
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
            catch (OracleException ex)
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
                    using (var command = new OracleCommand(sql, connection))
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
            catch (OracleException ex)
            {
                throw new DatabaseException(ex.Message);
            }

            return results;
        }

        public IEnumerable<string> GetAuthors(string subject, string category, string taxYear)
        {
            var results = new List<string>();
            var sql = "select doc_author from docs " +
                "where (:doc_subject is NULL or doc_subject = :doc_subject) " +
                "and (:doc_category is NULL or doc_category = :doc_category) " +
                "and (:doc_tax_year is NULL or doc_tax_year = :doc_tax_year) " +
                "group by doc_author";

            try
            {
                using (var connection = CreateConnection())
                {
                    using (var command = new OracleCommand(sql, connection))
                    {
                        command.BindByName = true;
                        command.Parameters.Add("doc_subject", subject);
                        command.Parameters.Add("doc_category", category);
                        command.Parameters.Add("doc_tax_year", taxYear);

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
            catch (OracleException ex)
            {
                throw new DatabaseException(ex.Message);
            }

            return results;
        }
        
        public IEnumerable<string> GetSubjects(string author, string category, string taxYear)
        {
            var results = new List<string>();
            var sql = "select doc_subject from docs " +
                "where (:doc_author is NULL or doc_author = :doc_author) " +
                "and (:doc_category is NULL or doc_category = :doc_category) " +
                "and (:doc_tax_year is NULL or doc_tax_year = :doc_tax_year) " +
                "group by doc_subject";

            try
            {
                using (var connection = CreateConnection())
                {
                    using (var command = new OracleCommand(sql, connection))
                    {
                        command.BindByName = true;
                        command.Parameters.Add("doc_author", author);
                        command.Parameters.Add("doc_category", category);
                        command.Parameters.Add("doc_tax_year", taxYear);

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
            catch (OracleException ex)
            {
                throw new DatabaseException(ex.Message);
            }

            return results;
        }

        public IEnumerable<string> GetCategories(string author, string subject, string taxYear)
        {
            var results = new List<string>();
            var sql = "select doc_category from docs " +
                "where (:doc_author is NULL or doc_author = :doc_author) " +
                "and (:doc_subject is NULL or doc_subject = :doc_subject) " +
                "and (:doc_tax_year is NULL or doc_tax_year = :doc_tax_year) " +
                "group by doc_category";

            try
            {
                using (var connection = CreateConnection())
                {
                    using (var command = new OracleCommand(sql, connection))
                    {
                        command.BindByName = true;
                        command.Parameters.Add("doc_author", author);
                        command.Parameters.Add("doc_subject", subject);
                        command.Parameters.Add("doc_tax_year", taxYear);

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
            catch (OracleException ex)
            {
                throw new DatabaseException(ex.Message);
            }

            return results;
        }

        public IEnumerable<string> GetTaxYears(string author, string subject, string category)
        {
            var results = new List<string>();
            var sql = "select doc_tax_year from docs " +
               "where (:doc_author is NULL or doc_author = :doc_author) " +
               "and (:doc_subject is NULL or doc_subject = :doc_subject) " +
               "and (:doc_category is NULL or doc_category = :doc_category) " +
               "group by doc_tax_year";
            
            try
            {
                using (var connection = CreateConnection())
                {
                    using (var command = new OracleCommand(sql, connection))
                    {
                        command.BindByName = true;
                        command.Parameters.Add("doc_author", author);
                        command.Parameters.Add("doc_subject", subject);
                        command.Parameters.Add("doc_category", category);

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
            catch (OracleException ex)
            {
                throw new DatabaseException(ex.Message);
            }

            return results;
        }

        public DocumentDto GetDocument(int id, string searchTerm)
        {
            searchTerm = searchTerm ?? string.Empty;
            const string sql =
                "select doc_title,doc_author,doc_subject,doc_keywords,doc_added,doc_notes," +
                "doc_category,doc_flag,doc_tax_year,doc_text from docs where doc_id = :doc_id";

            var document = new DocumentDto
            {
                Id = id
            };

            try
            {
                using (var connection = CreateConnection())
                {
                    using (var command = new OracleCommand(sql, connection))
                    {
                        command.BindByName = true;
                        command.Parameters.Add("doc_id", id);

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
                            document.SearchTermSnippets = GetSearchTermSnippets(id, searchTerm);
                        }
                    }
                }

                document.Pdf = GetPdfWithCache(id, GetPdfHash, GetPdfBytes);
                return document;
            }
            catch (InvalidOperationException ex)
            {
                throw new DatabaseException(ex.Message);
            }
            catch (OracleException ex)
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
                      "docs_seq.NEXTVAL," +
                      ":doc_title," +
                      ":doc_author," +
                      ":doc_subject," +
                      ":doc_keywords," +
                      ":doc_added," +
                      ":doc_notes," +
                      ":doc_pdf," +
                      "''," +
                      ":doc_category," +
                      ":doc_flag," +
                      ":doc_tax_year," +
                      ":doc_text_annotations," +
                      ":doc_text)";

            try
            {
                using (var connection = CreateConnection())
                {
                    using (var command = new OracleCommand(sql, connection))
                    {
                        command.BindByName = true;
                        command.Parameters.Add("doc_title", documentDto.Title);
                        command.Parameters.Add("doc_author", documentDto.Author);
                        command.Parameters.Add("doc_subject", documentDto.Subject);
                        command.Parameters.Add("doc_keywords", documentDto.Keywords);
                        command.Parameters.Add("doc_added", documentDto.Added);
                        command.Parameters.Add("doc_notes", documentDto.Notes);
                        command.Parameters.Add(
                            "doc_pdf",
                            OracleDbType.Blob,
                            documentDto.Pdf,
                            ParameterDirection.Input);
                        command.Parameters.Add("doc_category", documentDto.Category);
                        command.Parameters.Add("doc_flag", documentDto.Flag);
                        command.Parameters.Add("doc_tax_year", documentDto.TaxYear);
                        command.Parameters.Add(
                            "doc_text_annotations",
                            OracleDbType.Clob,
                            documentDto.TextAnnotations,
                            ParameterDirection.Input);
                        command.Parameters.Add(
                            "doc_text",
                            OracleDbType.Clob,
                            documentDto.Text,
                            ParameterDirection.Input);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (OracleException ex)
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
                      "doc_title = :doc_title," +
                      "doc_author = :doc_author," +
                      "doc_subject = :doc_subject,";

            if (!updatePdf)
            {
                sql += "doc_added = :doc_added," +
                       "doc_notes = :doc_notes,";
            }
            else
            {
                sql += "doc_pdf = :doc_pdf,";
            }

            sql += "doc_dummy = ''," +
                   "doc_category = :doc_category," +
                   "doc_tax_year = :doc_tax_year," +
                   "doc_flag = :doc_flag," +
                   "doc_text_annotations = :doc_text_annotations," +
                   "doc_text = :doc_text where doc_id = :doc_id";

            try
            {
                using (var connection = CreateConnection())
                {
                    using (var command = new OracleCommand(sql, connection))
                    {
                        command.BindByName = true;
                        command.Parameters.Add("doc_title", documentDto.Title);
                        command.Parameters.Add("doc_author", documentDto.Author);
                        command.Parameters.Add("doc_subject", documentDto.Subject);
                        command.Parameters.Add("doc_added", documentDto.Added);
                        command.Parameters.Add("doc_notes", documentDto.Notes);

                        if (updatePdf)
                        {
                            command.Parameters.Add(
                                "doc_pdf",
                                OracleDbType.Blob,
                                documentDto.Pdf,
                                ParameterDirection.Input);
                        }

                        command.Parameters.Add("doc_category", documentDto.Category);
                        command.Parameters.Add("doc_tax_year", documentDto.TaxYear);
                        command.Parameters.Add("doc_flag", documentDto.Flag);
                        command.Parameters.Add(
                            "doc_text_annotations",
                            OracleDbType.Clob,
                            documentDto.TextAnnotations,
                            ParameterDirection.Input);
                        command.Parameters.Add(
                            "doc_text",
                            OracleDbType.Clob,
                            documentDto.Text,
                            ParameterDirection.Input);
                        command.Parameters.Add("doc_id", documentDto.Id);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (OracleException ex)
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
            var sql = "delete from docs where doc_id = :doc_id";

            try
            {
                using (var connection = CreateConnection())
                {
                    using (var command = new OracleCommand(sql, connection))
                    {
                        command.BindByName = true;
                        command.Parameters.Add("doc_id", id);
                        command.ExecuteNonQuery();
                    }
                }

                pdfMemoryCache.RemovePdf(id);
            }
            catch (OracleException ex)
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
            const string sql = "select doc_pdf from docs where doc_id = :doc_id";

            using (var connection = CreateConnection())
            {
                using (var command = new OracleCommand(sql, connection))
                {
                    command.BindByName = true;
                    command.Parameters.Add("doc_id", id);

                    using (var reader = command.ExecuteReader())
                    {
                        reader.Read();
                        return (byte[])reader["doc_pdf"];
                    }
                }
            }
        }

        /// <summary>
        /// Gets the search term snippets for the specified document ID and search term.
        /// </summary>
        /// <param name="id">
        /// The document ID.
        /// </param>
        /// <param name="searchTerm">
        /// The search term.
        /// </param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="searchTerm"/> is <see langword="null"/>.
        /// </exception>
        /// <exception cref="DatabaseException">
        /// Thrown when a database error occurs.
        /// </exception>
        private string GetSearchTermSnippets(int id, string searchTerm)
        {
            if (searchTerm is null)
            {
                throw new ArgumentNullException(nameof(searchTerm));
            }

            if (searchTerm.Length.Equals(0))
            {
                return string.Empty;
            }

            var indexName = $"{dbSessionManager.SchemaName}.docs_idx";
            const string sql = "select ctx_doc.snippet(:index_name, :doc_id, :doc_dummy," +
                " '[', ']', :translate, '||') " + "from dual";

            try
            {
                using (var connection = CreateConnection())
                {
                    using (var command = new OracleCommand(sql, connection))
                    {
                        command.Parameters.Add(
                            "index_name",
                            OracleDbType.Varchar2,
                            indexName,
                            ParameterDirection.Input);
                        command.Parameters.Add("doc_id", id);
                        command.Parameters.Add("doc_dummy", searchTerm);
                        command.Parameters.Add(
                            "translate",
                            OracleDbType.Boolean,
                            false,
                            ParameterDirection.Input);

                        using (var reader = command.ExecuteReader())
                        {
                            return reader.Read() ? reader.GetString(0) : string.Empty;
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                throw new DatabaseException(ex.Message);
            }
        }

        /// <summary>
        /// Creates and returns an open <see cref="OracleConnection"/> instance.
        /// </summary>
        /// <returns>
        /// An <see cref="OracleConnection"/> instance.
        /// </returns>
        private OracleConnection CreateConnection()
        {
            return (OracleConnection)dbConnectionFactory.Create();
        }
    }
}
