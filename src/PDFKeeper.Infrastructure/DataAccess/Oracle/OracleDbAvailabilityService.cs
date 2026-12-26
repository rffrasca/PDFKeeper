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
using PDFKeeper.Infrastructure.Properties;
using System;

namespace PDFKeeper.Infrastructure.DataAccess.Oracle
{
    /// <summary>
    /// Implements <see cref="IServerDbAvailabilityService"/> for Oracle.
    /// </summary>
    [CLSCompliant(false)]
    public sealed class OracleDbAvailabilityService : IServerDbAvailabilityService
    {
        private readonly IDbSessionManager dbSessionManager;
        private readonly OracleDbConnectionFactory dbConnectionFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="OracleDbAvailabilityService"/> class.
        /// </summary>
        /// <param name="dbSessionManager">
        /// The <see cref="IDbSessionManager"/> instance.
        /// </param>
        public OracleDbAvailabilityService(IDbSessionManager dbSessionManager)
        {
            this.dbSessionManager = dbSessionManager;
            dbConnectionFactory = new OracleDbConnectionFactory(dbSessionManager);
        }

        public void VerifyConnection()
        {
            var sql = "select privilege from all_tab_privs " +
                "where grantor = :grantor " +
                "and grantee = :grantee " +
                "and table_name = upper('docs')";

            try
            {
                using (var connection = (OracleConnection)dbConnectionFactory.Create())
                {
                    using (var command = new OracleCommand(sql, connection))
                    {
                        command.BindByName = true;
                        command.Parameters.Add(
                            "grantor",
                            dbSessionManager.SchemaName.ToUpper());
                        command.Parameters.Add(
                            "grantee",
                            dbSessionManager.UserName.ToUpper());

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
                OracleDbConnectionFactory.ClearCredential();
                throw;
            }
            catch (OracleException ex)
            {
                OracleDbConnectionFactory.ClearCredential();
                throw new DatabaseException(ex.Message);
            }

            if (!dbSessionManager.SelectGranted)
            {
                OracleDbConnectionFactory.ClearCredential();
                throw new DatabaseException(Resources.NoAccessToLogin);
            }
        }
    }
}
