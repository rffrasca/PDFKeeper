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
using PDFKeeper.Infrastructure.Properties;
using System;

namespace PDFKeeper.Infrastructure.DataAccess.MySql
{
    /// <summary>
    /// Implements <see cref="IServerDbAvailabilityService"/> for MySQL.
    /// </summary>
    [CLSCompliant(false)]
    public sealed class MySqlDbAvailabilityService : IServerDbAvailabilityService
    {
        private readonly IDbSessionManager dbSessionManager;
        private readonly MySqlDbConnectionFactory dbConnectionFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="MySqlDbAvailabilityService"/> class.
        /// </summary>
        /// <param name="dbSessionManager">
        /// The <see cref="IDbSessionManager"/> instance.
        /// </param>
        /// <param name="secureDataService">
        /// The <see cref="ISecureDataService"/> instance.
        /// </param>
        public MySqlDbAvailabilityService(
            IDbSessionManager dbSessionManager,
            ISecureDataService secureDataService)
        {
            this.dbSessionManager = dbSessionManager;
            dbConnectionFactory = new MySqlDbConnectionFactory(
                dbSessionManager,
                secureDataService);
        }

        public void VerifyConnection()
        {
            var sql = "show grants for current_user";

            try
            {
                using (var connection = (MySqlConnection)dbConnectionFactory.Create())
                {
                    using (var command = new MySqlCommand(sql, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            dbSessionManager.SelectGranted = false;
                            dbSessionManager.InsertGranted = false;
                            dbSessionManager.UpdateGranted = false;
                            dbSessionManager.DeleteGranted = false;

                            while (reader.Read())
                            {
                                var result = reader.GetString(0);

                                if (result.Contains("pdfkeeper") &&
                                    result.Contains("docs") ||
                                    result.Contains("*"))
                                {
                                    if (result.Contains("ALL PRIVILEGES"))
                                    {
                                        dbSessionManager.SelectGranted = true;
                                        dbSessionManager.InsertGranted = true;
                                        dbSessionManager.UpdateGranted = true;
                                        dbSessionManager.DeleteGranted = true;
                                    }
                                    else
                                    {
                                        dbSessionManager.SelectGranted = result.Contains("SELECT");
                                        dbSessionManager.InsertGranted = result.Contains("INSERT");
                                        dbSessionManager.UpdateGranted = result.Contains("UPDATE");
                                        dbSessionManager.DeleteGranted = result.Contains("DELETE");
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (DatabaseException)
            {
                throw;
            }
            catch (MySqlException ex)
            {
                throw new DatabaseException(ex.Message);
            }

            if (!dbSessionManager.SelectGranted)
            {
                throw new DatabaseException(Resources.NoAccessToLogin);
            }
        }
    }
}
