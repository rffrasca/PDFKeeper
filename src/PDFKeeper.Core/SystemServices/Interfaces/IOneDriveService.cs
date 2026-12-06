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

namespace PDFKeeper.Core.SystemServices.Interfaces
{
    /// <summary>
    /// Provides an abstraction for managing the local database path when stored on OneDrive.
    /// </summary>
    public interface IOneDriveService
    {
        /// <summary>
        /// Retrieves the local database file path if OneDrive is configured and accessible.
        /// </summary>
        /// <returns>
        /// The local database file path if available; otherwise, <see langword="null"/>.
        /// </returns>
        string ReadLocalDbPathIfApplicable();

        /// <summary>
        /// Writes or clears the stored local database path based on whether the database
        /// resides in OneDrive.
        /// </summary>
        /// <param name="localDbPath">
        /// The full path to the local database file.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="localDbPath"/> is <see langword="null"/>.
        /// </exception>
        void WriteLocalDbPathIfApplicable(string localDbPath);
    }
}
