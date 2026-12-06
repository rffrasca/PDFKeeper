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

using Microsoft.Data.SqlClient;
using PDFKeeper.Core.DataAccess.Exceptions;
using PDFKeeper.Core.DataAccess.Interfaces;
using PDFKeeper.Infrastructure.DataAccess.Interfaces;
using System;
using System.Data;

namespace PDFKeeper.Infrastructure.DataAccess.SqlServer
{
    /// <summary>
    /// Implements <see cref="IDbConnectionFactory"/> for SQL Server.
    /// </summary>
    [CLSCompliant(false)]
    public sealed class SqlServerDbConnectionFactory : IDbConnectionFactory
    {
        private readonly IDbSessionManager dbSessionManager;
        private static SqlCredential credential;

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlServerDbConnectionFactory"/>
        /// class.
        /// </summary>
        /// <param name="dbSessionManager">
        /// The <see cref="IDbSessionManager"/> instance.
        /// </param>
        public SqlServerDbConnectionFactory(IDbSessionManager dbSessionManager)
        {
            this.dbSessionManager = dbSessionManager;
        }

        public IDbConnection Create()
        {
            if (credential is null)
            {
                credential = new SqlCredential(
                    dbSessionManager.UserName,
                    dbSessionManager.Password);
            }

            var connectionStringBuilder = new SqlConnectionStringBuilder
            {
                // Encrypt does not need to be set since the default value is Mandatory.
                DataSource = dbSessionManager.DataSource,
                InitialCatalog = dbSessionManager.SchemaName,
                ConnectTimeout = 60,
                TrustServerCertificate = true
            };

            SqlConnection connection = null;

            try
            {
                connection = new SqlConnection(
                    connectionStringBuilder.ConnectionString,
                    credential);
                connection.Open();
                return connection;
            }
            catch (SqlException ex)
            {
                connection?.Dispose();
                throw new DatabaseException(ex.Message);
            }
        }

        /// <summary>
        /// Clears the static cached credential manually, forcing the next connection attempt 
        /// to fetch fresh credentials.
        /// </summary>
        public static void ClearCredential()
        {
            credential = null;
        }
    }
}
