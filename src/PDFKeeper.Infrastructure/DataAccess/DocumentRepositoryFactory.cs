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

using PDFKeeper.Core.DataAccess.Enums;
using PDFKeeper.Core.DataAccess.Interfaces;
using PDFKeeper.Core.Documents.Interfaces;
using PDFKeeper.Core.Pdf.Interfaces.Caching;
using PDFKeeper.Core.SystemServices.Interfaces;
using PDFKeeper.Infrastructure.DataAccess.MySql;
using PDFKeeper.Infrastructure.DataAccess.Oracle;
using PDFKeeper.Infrastructure.DataAccess.Sqlite;
using PDFKeeper.Infrastructure.DataAccess.SqlServer;
using System;

namespace PDFKeeper.Infrastructure.DataAccess
{
    /// <summary>
    /// Implements <see cref="IDocumentRepositoryFactory"/>.
    /// </summary>
    [CLSCompliant(false)]
    public sealed class DocumentRepositoryFactory : IDocumentRepositoryFactory
    {
        private readonly IDbSessionManager dbSessionManager;
        private readonly IDocumentListStateTracker documentListStateTracker;
        private readonly ILocalDbPathManager localDbPathManager;
        private readonly IPdfMemoryCache pdfMemoryCache;
        private readonly ISecureDataService secureDataService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentRepositoryFactory"/> class.
        /// </summary>
        /// <param name="dbSessionManager">
        /// The <see cref="IDbSessionManager"/> instance.
        /// </param>
        /// <param name="documentListStateTracker">
        /// The <see cref="IDocumentListStateTracker"/> instance.
        /// </param>
        /// <param name="localDbPathManager">
        /// The <see cref="ILocalDbPathManager"/> instance.
        /// </param>
        /// <param name="pdfMemoryCache">
        /// The <see cref="IPdfMemoryCache"/> instance.
        /// </param>
        /// <param name="secureDataService">
        /// The <see cref="ISecureDataService"/> instance.
        /// </param>
        public DocumentRepositoryFactory(
            IDbSessionManager dbSessionManager,
            IDocumentListStateTracker documentListStateTracker,
            ILocalDbPathManager localDbPathManager,
            IPdfMemoryCache pdfMemoryCache,
            ISecureDataService secureDataService)
        {
            this.dbSessionManager = dbSessionManager;
            this.documentListStateTracker = documentListStateTracker;
            this.localDbPathManager = localDbPathManager;
            this.pdfMemoryCache = pdfMemoryCache;
            this.secureDataService = secureDataService;
        }
        
        public IDocumentRepository Create()
        {
            IDocumentRepository instance = null;

            switch (dbSessionManager.DbProvider)
            {
                case DbProviderType.Oracle:
                    instance = CreateOracleInstance();
                    break;
                case DbProviderType.Sqlite:
                    instance = CreateSqliteInstance();
                    break;
                case DbProviderType.SqlServer:
                    instance = CreateSqlServerInstance();
                    break;
                case DbProviderType.MySql:
                    instance = CreateMySqlInstance();
                    break;
            }

            return instance;
        }

        // Repository object creation has to occur outside of the GetDocumentRepository method
        // to avoid an InvalidOperationException from being thrown when the database platform
        // is SQLite.

        /// <summary>
        /// Creates an <see cref="OracleDocumentRepository"/> instance as an
        /// <see cref="IDocumentRepository"/> instance.
        /// </summary>
        /// <returns>
        /// An <see cref="OracleDocumentRepository"/> instance.
        /// </returns>
        private OracleDocumentRepository CreateOracleInstance()
        {
            return new OracleDocumentRepository(
                dbSessionManager,
                documentListStateTracker,
                pdfMemoryCache);
        }

        /// <summary>
        /// Creates a <see cref="SqliteDocumentRepository"/> instance as an
        /// <see cref="IDocumentRepository"/> instance.
        /// </summary>
        /// <returns>
        /// An <see cref="SqliteDocumentRepository"/> instance.
        /// </returns>
        private SqliteDocumentRepository CreateSqliteInstance()
        {
            return new SqliteDocumentRepository(
                documentListStateTracker,
                localDbPathManager,
                pdfMemoryCache);
        }

        /// <summary>
        /// Creates a <see cref="SqlServerDocumentRepository"/> instance as an
        /// <see cref="IDocumentRepository"/> instance.
        /// </summary>
        /// <returns>
        /// An <see cref="SqlServerDocumentRepository"/> instance.
        /// </returns>
        private SqlServerDocumentRepository CreateSqlServerInstance()
        {
            return new SqlServerDocumentRepository(
                dbSessionManager,
                documentListStateTracker,
                pdfMemoryCache);
        }

        /// <summary>
        /// Creates a <see cref="MySqlDocumentRepository"/> instance as an
        /// <see cref="IDocumentRepository"/> instance.
        /// </summary>
        /// <returns>
        /// An <see cref="MySqlDocumentRepository"/> instance.
        /// </returns>
        private MySqlDocumentRepository CreateMySqlInstance()
        {
            return new MySqlDocumentRepository(
                dbSessionManager,
                documentListStateTracker,
                pdfMemoryCache,
                secureDataService);
        }
    }
}
