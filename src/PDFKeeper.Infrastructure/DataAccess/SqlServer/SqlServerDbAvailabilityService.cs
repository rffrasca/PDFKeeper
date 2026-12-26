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
using PDFKeeper.Infrastructure.Properties;
using System;
using System.Data.SqlClient;

namespace PDFKeeper.Infrastructure.DataAccess.SqlServer
{
    /// <summary>
    /// Implements <see cref="IServerDbAvailabilityService"/> for SQL Server.
    /// </summary>
    [CLSCompliant(false)]
    public sealed class SqlServerDbAvailabilityService : IServerDbAvailabilityService
    {
        private readonly IDbSessionManager dbSessionManager;
        private readonly SqlServerDbConnectionFactory dbConnectionFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlServerDbAvailabilityService"/>
        /// class.
        /// </summary>
        /// <param name="dbSessionManager">
        /// The <see cref="IDbSessionManager"/> instance.
        /// </param>
        public SqlServerDbAvailabilityService(IDbSessionManager dbSessionManager)
        {
            this.dbSessionManager = dbSessionManager;
            dbConnectionFactory = new SqlServerDbConnectionFactory(dbSessionManager);
        }

        public void VerifyConnection()
        {
            var sql = "select permission_name from fn_my_permissions('docs', 'OBJECT') " +
                "where subentity_name = ''";

            try
            {
                using (var connection = (SqlConnection)dbConnectionFactory.Create())
                {
                    using (var command = new SqlCommand(sql, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            dbSessionManager.SelectGranted = false;
                            dbSessionManager.InsertGranted = false;
                            dbSessionManager.UpdateGranted = false;
                            dbSessionManager.DeleteGranted = false;

                            while (reader.Read())
                            {
                                switch (reader.GetString(0))
                                {
                                    case "SELECT":
                                        dbSessionManager.SelectGranted = true;
                                        break;
                                    case "INSERT":
                                        dbSessionManager.InsertGranted = true;
                                        break;
                                    case "UPDATE":
                                        dbSessionManager.UpdateGranted = true;
                                        break;
                                    case "DELETE":
                                        dbSessionManager.DeleteGranted = true;
                                        break;
                                }
                            }
                        }
                    }
                }
            }
            catch (DatabaseException)
            {
                SqlServerDbConnectionFactory.ClearCredential();
                throw;
            }
            catch (SqlException ex)
            {
                SqlServerDbConnectionFactory.ClearCredential();
                throw new DatabaseException(ex.Message);
            }

            if (!dbSessionManager.SelectGranted)
            {
                SqlServerDbConnectionFactory.ClearCredential();
                throw new DatabaseException(Resources.NoAccessToLogin);
            }
        }
    }
}
