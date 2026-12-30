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
using System;
using System.Security;

namespace PDFKeeper.Core.DataAccess.Interfaces
{
    /// <summary>
    /// Provides an abstraction for managing the current database session.
    /// </summary>
    [CLSCompliant(false)]
    public interface IDbSessionManager
    {
        /// <summary>
        /// Gets or sets the database provider type used for the current database session.
        /// </summary>
        DbProviderType DbProvider { get; set; }

        /// <summary>
        /// Gets a value indicating whether the current database session uses a
        /// local SQLite database.
        /// </summary>
        bool IsLocalDatabase { get; }

        /// <summary>
        /// Gets or sets the database user name used for the current database session.
        /// <para>
        /// On a get, <see cref="Environment.UserName"/> will be returned when
        /// <see cref="IsLocalDatabase"/> is <see langword="true"/>.
        /// </para>
        /// </summary>
        string UserName { get; set; }

        /// <summary>
        /// Gets or sets the database password <see cref="SecureString"/> used for the current
        /// database session.
        /// <para>
        /// On a get, <see langword="null"/> will be returned when <see cref="IsLocalDatabase"/> is
        /// <see langword="true"/>.
        /// </para>
        /// </summary>
        SecureString Password { get; set; }

        /// <summary>
        /// Gets or sets the database data source used for the current database session.
        /// <para>
        /// On a get, <see langword="null"/> will be returned when <see cref="IsLocalDatabase"/> is
        /// <see langword="true"/>.
        /// </para>
        /// </summary>
        string DataSource { get; set; }

        /// <summary>
        /// Gets or sets the database schema name used for the current database session.
        /// <para>
        /// On a get, <see langword="null"/> will be returned when <see cref="IsLocalDatabase"/> is
        /// <see langword="true"/>.
        /// </para>
        /// </summary>
        string SchemaName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current database session has SELECT
        /// permission.
        /// </summary>
        bool SelectGranted { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current database session has INSERT
        /// permission.
        /// </summary>
        bool InsertGranted { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether the current database session has UPDATE
        /// permission.
        /// </summary>
        bool UpdateGranted { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current database session has DELETE
        /// permission.
        /// </summary>
        bool DeleteGranted { get; set; }

        /// <summary>
        /// Gets the Oracle wallet path used for Mutual TLS (mTLS) authentication or
        /// <see langword="null"/> when an Oracle Wallet is not setup.
        /// </summary>
        string OracleWalletPath { get; }

        /// <summary>
        /// Gets the MySQL port used for the current database session.
        /// </summary>
        uint MySqlPort { get; }

        /// <summary>
        /// Sets the database provider type for the current database session.
        /// </summary>
        /// <param name="dbManagementSystem">
        /// The name of the database management system to use.
        /// </param>
        void SetDbProvider(string dbManagementSystem);
    }
}
