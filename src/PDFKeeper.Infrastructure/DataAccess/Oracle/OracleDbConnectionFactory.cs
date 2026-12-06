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
using PDFKeeper.Infrastructure.DataAccess.Interfaces;
using System;
using System.Data;

namespace PDFKeeper.Infrastructure.DataAccess.Oracle
{
    /// <summary>
    /// Implements <see cref="IDbConnectionFactory"/> for Oracle.
    /// </summary>
    [CLSCompliant(false)]
    public sealed class OracleDbConnectionFactory : IDbConnectionFactory
    {
        private readonly IDbSessionManager dbSessionManager;
        private static OracleCredential credential;

        /// <summary>
        /// Initializes a new instance of the <see cref="OracleDbConnectionFactory"/> class.
        /// </summary>
        /// <param name="dbSessionManager">
        /// The <see cref="IDbSessionManager"/> instance.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="dbSessionManager"/> is <see langword="null"/>.
        /// </exception>
        public OracleDbConnectionFactory(IDbSessionManager dbSessionManager)
        {
            this.dbSessionManager = dbSessionManager
                ?? throw new ArgumentNullException(nameof(dbSessionManager));
            
            if (dbSessionManager.OracleWalletPath != null &&
                OracleConfiguration.WalletLocation.Length == 0)
            {
                OracleConfiguration.TnsAdmin = dbSessionManager.OracleWalletPath;
                OracleConfiguration.WalletLocation = OracleConfiguration.TnsAdmin;
            }
        }

        public IDbConnection Create()
        {
            if (credential is null)
            {
                credential = new OracleCredential(
                    dbSessionManager.UserName,
                    dbSessionManager.Password);
            }

            var connectionStringBuilder = new OracleConnectionStringBuilder
            {
                DataSource = dbSessionManager.DataSource,
                ConnectionTimeout = 60
            };

            OracleConnection connection = null;

            try
            {
                connection = new OracleConnection(
                    connectionStringBuilder.ConnectionString,
                    credential);
                connection.Open();

                using (var command = connection.CreateCommand())
                {
#pragma warning disable CA2100 // Review SQL queries for security vulnerabilities
                    command.CommandText =
                        $"alter session set current_schema = {dbSessionManager.SchemaName}";
#pragma warning restore CA2100 // Review SQL queries for security vulnerabilities
                    command.ExecuteNonQuery();
                }

                return connection;
            }
            catch (OracleException ex)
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
