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

namespace PDFKeeper.Core.Presentation.Interfaces.Dialogs
{
    /// <summary>
    /// Provides an abstraction for displaying a folder browser dialog and retrieving the user's
    /// selection.
    /// </summary>
    public interface IFolderBrowserDialogService
    {
        /// <summary>
        /// Displays a folder browser dialog box with the specified description.
        /// </summary>
        /// <param name="description">
        /// The message or instruction displayed to the user inside the dialog box.
        /// </param>
        /// <returns>
        /// The full path of the folder selected by the user, or <see cref="string.Empty"/> if the
        /// dialog was canceled.
        /// </returns>
        string ShowDialog(string description);
    }
}
