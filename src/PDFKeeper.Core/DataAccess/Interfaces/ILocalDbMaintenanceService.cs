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

namespace PDFKeeper.Core.DataAccess.Interfaces
{
    /// <summary>
    /// Provides an abstraction for performing maintenance operations on a local database, such as
    /// compacting, creating, and upgrading the database.
    /// </summary>
    public interface ILocalDbMaintenanceService
    {
        /// <summary>
        /// Compacts the local database to reduce its size and improve performance.
        /// </summary>
        /// <exception cref="DatabaseException">
        /// Thrown when a SQLite database exception occurs.
        /// </exception>
        void CompactDatabase();

        /// <summary>
        /// Creates a new local database if one does not exist. If a local database
        /// already exists, no action is taken.
        /// </summary>
        /// <exception cref="DatabaseException">
        /// Thrown when a SQLite database exception occurs.
        /// </exception>
        void CreateDatabase();

        /// <summary>
        /// Upgrades the local database schema to the latest version.
        /// </summary>
        /// <exception cref="DatabaseException">
        /// Thrown when a SQLite database exception occurs.
        /// </exception>
        void UpgradeDatabase();
    }
}
