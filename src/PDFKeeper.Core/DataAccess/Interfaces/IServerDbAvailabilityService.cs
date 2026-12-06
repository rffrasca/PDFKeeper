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
    /// Provides an abstraction for verifying the availability of server-based
    /// database environments and loading user table permissions.
    /// </summary>
    public interface IServerDbAvailabilityService
    {
        /// <summary>
        /// Verifies the connection to the server database and populates the session grant states
        /// (Select, Insert, Update, Delete) for the current user.
        /// </summary>
        /// <exception cref="DatabaseException">
        /// Thrown when connection fails, permissions cannot be read, or required login access
        /// is missing.
        /// </exception>
        void VerifyConnection();
    }
}
