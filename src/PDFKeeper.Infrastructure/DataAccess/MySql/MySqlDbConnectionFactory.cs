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

using MySql.Data.MySqlClient;
using PDFKeeper.Core.DataAccess.Exceptions;
using PDFKeeper.Core.DataAccess.Interfaces;
using PDFKeeper.Core.SystemServices.Interfaces;
using PDFKeeper.Infrastructure.DataAccess.Interfaces;
using System;
using System.Data;

namespace PDFKeeper.Infrastructure.DataAccess.MySql
{
    /// <summary>
    /// Implements <see cref="IDbConnectionFactory"/> for MySQL.
    /// </summary>
    [CLSCompliant(false)]
    public sealed class MySqlDbConnectionFactory : IDbConnectionFactory
    {
        private readonly IDbSessionManager dbSessionManager;
        private readonly ISecureDataService secureDataService;

        /// <summary>
        /// Initializes a new instance of the <see cref="MySqlDbConnectionFactory"/> class.
        /// </summary>
        /// <param name="dbSessionManager">
        /// The <see cref="IDbSessionManager"/> instance.
        /// </param>
        /// <param name="secureDataService">
        /// The <see cref="ISecureDataService"/> instance.
        /// </param>
        public MySqlDbConnectionFactory(
            IDbSessionManager dbSessionManager,
            ISecureDataService secureDataService)
        {
            this.dbSessionManager = dbSessionManager;
            this.secureDataService = secureDataService;
        }

        public IDbConnection Create()
        {
            IPinnedBytes pinnedBytes = null;
            string connectionString;

            try
            {
                pinnedBytes = secureDataService.ToPinnedByteArray(dbSessionManager.Password);

                var connectionStringBuilder = new MySqlConnectionStringBuilder
                {
                    UserID = dbSessionManager.UserName,
                    Password = pinnedBytes.GetString(),
                    Server = dbSessionManager.DataSource,
                    Port = dbSessionManager.MySqlPort,
                    Database = dbSessionManager.SchemaName,
                    SslMode = MySqlSslMode.Required,
                    ConnectionTimeout = 30
                };

                connectionString = connectionStringBuilder.ConnectionString;
            }
            finally
            {
                pinnedBytes?.Dispose();
            }

            MySqlConnection connection = null;

            try
            {
                connection = new MySqlConnection(connectionString);
                connection.Open();
                return connection;
            }
            catch (MySqlException ex)
            {
                connection?.Dispose();
                throw new DatabaseException(ex.Message);
            }
        }
    }
}
