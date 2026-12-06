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
using PDFKeeper.Core.SystemServices.Interfaces;
using PDFKeeper.Infrastructure.DataAccess.MySql;
using PDFKeeper.Infrastructure.DataAccess.Oracle;
using PDFKeeper.Infrastructure.DataAccess.SqlServer;
using System;

namespace PDFKeeper.Infrastructure.DataAccess
{
    /// <summary>
    /// Implements <see cref="IServerDbAvailabilityServiceFactory"/>.
    /// </summary>
    [CLSCompliant(false)]
    public sealed class ServerDbAvailabilityServiceFactory : IServerDbAvailabilityServiceFactory
    {
        private readonly IDbSessionManager dbSessionManager;
        private readonly ISecureDataService secureDataService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ServerDbAvailabilityServiceFactory"/>
        /// class.
        /// </summary>
        /// <param name="dbSessionManager">
        /// The <see cref="IDbSessionManager"/> instance.
        /// </param>
        /// <param name="secureDataService">
        /// The <see cref="ISecureDataService"/> instance.
        /// </param>
        public ServerDbAvailabilityServiceFactory(
            IDbSessionManager dbSessionManager,
            ISecureDataService secureDataService)
        {
            this.dbSessionManager = dbSessionManager;
            this.secureDataService = secureDataService;
        }

        public IServerDbAvailabilityService Create()
        {
            IServerDbAvailabilityService instance = null;

            switch (dbSessionManager.DbProvider)
            {
                case DbProviderType.Oracle:
                    instance = CreateOracleInstance();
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

        /// <summary>
        /// Creates an <see cref="OracleDbAvailabilityService"/> instance.
        /// </summary>
        /// <returns>
        /// An <see cref="OracleDbAvailabilityService"/> instance.
        /// </returns>
        private OracleDbAvailabilityService CreateOracleInstance()
        {
            return new OracleDbAvailabilityService(dbSessionManager);
        }

        /// <summary>
        /// Creates a <see cref="SqlServerDbAvailabilityService"/> instance.
        /// </summary>
        /// <returns>
        /// An <see cref="SqlServerDbAvailabilityService"/> instance.
        /// </returns>
        private SqlServerDbAvailabilityService CreateSqlServerInstance()
        {
            return new SqlServerDbAvailabilityService(dbSessionManager);
        }

        /// <summary>
        /// Creates a <see cref="MySqlDbAvailabilityService"/> instance.
        /// </summary>
        /// <returns>
        /// An <see cref="MySqlDbAvailabilityService"/> instance.
        /// </returns>
        private MySqlDbAvailabilityService CreateMySqlInstance()
        {
            return new MySqlDbAvailabilityService(dbSessionManager, secureDataService);
        }
    }
}
