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

using System;

namespace PDFKeeper.Core.DataAccess.Interfaces
{
    /// <summary>
    /// Provides an abstraction for managing the path to the local database.
    /// </summary>
    public interface ILocalDbPathManager
    {
        /// <summary>
        /// Gets or sets the action to be invoked when the local database path changes.
        /// </summary>
        Action OnLocalDbPathChanged { get; set; }

        /// <summary>
        /// Gets the local database path.
        /// </summary>
        /// <remarks>
        /// If the registry does not contain values for the local database path or file name,
        /// default values based on the application's data directory and product name are used.
        /// </remarks>
        /// <returns>
        /// The local database path.
        /// </returns>
        string GetLocalDbPath();

        /// <summary>
        /// Sets the local database path and notifies the registered listener of the change.
        /// </summary>
        /// <param name="path">
        /// The full path to the local database file including the file name and extension. If the
        /// specified path does not exist and <paramref name="moveExistingDb"/> is
        /// <see langword="true"/>, the existing database is moved to the new location. If the path
        /// does not exist and <paramref name="moveExistingDb"/> is <see langword="false"/>, a new
        /// database is created at the specified path. If the path is within the user's OneDrive
        /// directory, a text file containing the database path is also created in OneDrive.
        /// </param>
        /// <param name="moveExistingDb">
        /// A value indicating whether to move the existing database to the new location if the
        /// specified path does not exist.
        /// </param>
        /// <exception cref="DatabaseException">
        /// Thrown when the local database file specified by <paramref name="path"/> exists but
        /// does not represent a valid database file.
        /// </exception>
        /// <exception cref="FileSystemException">
        /// Thrown when the local database file cannot be moved to the file specified by
        /// <paramref name="path"/>.
        /// </exception>
        void SetLocalDbPath(string path, bool moveExistingDb = false);
    }
}
