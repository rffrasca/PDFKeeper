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
using PDFKeeper.Infrastructure.DataAccess.Interfaces;
using System.Data;
using System.Data.SQLite;

namespace PDFKeeper.Infrastructure.DataAccess.Sqlite
{
    /// <summary>
    /// Implements <see cref="IDbConnectionFactory"/> for SQLite.
    /// </summary>
    public sealed class SqliteDbConnectionFactory : IDbConnectionFactory
    {
        private readonly ILocalDbPathManager localDbPathManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="SqliteDbConnectionFactory"/> class.
        /// </summary>
        /// <param name="localDbPathManager">
        /// The <see cref="ILocalDbPathManager"/> instance.
        /// </param>
        public SqliteDbConnectionFactory(ILocalDbPathManager localDbPathManager)
        {
            this.localDbPathManager = localDbPathManager;
        }

        public IDbConnection Create()
        {
            var connectionStringBuilder = new SQLiteConnectionStringBuilder
            {
                DataSource = localDbPathManager.GetLocalDbPath(),
                Version = 3
            };

            SQLiteConnection connection = null;

            try
            {
                connection = new SQLiteConnection(connectionStringBuilder.ConnectionString);
                connection.Open();
                connection.EnableExtensions(true);
                connection.LoadExtension("SQLite.Interop.dll", "sqlite3_fts5_init");
                return connection;
            }
            catch (SQLiteException ex)
            {
                connection?.Dispose();
                throw new DatabaseException(ex.Message);
            }
        }
    }
}
