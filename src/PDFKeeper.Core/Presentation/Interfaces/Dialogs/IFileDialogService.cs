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
    /// Provides an abstraction for displaying file dialog boxes to select or save files.
    /// </summary>
    public interface IFileDialogService
    {
        /// <summary>
        /// Displays an Open File dialog to let the user select an existing file.
        /// </summary>
        /// <param name="filter">
        /// The file filter string (e.g., "PDF Files (*.pdf)|*.txt|Text Files (*.txt)|*.txt").
        /// </param>
        /// <param name="fileName">
        /// The initial file name to populate, or <see langword="null"/>.
        /// </param>
        /// <returns>
        /// The selected full file path, or <see cref="string.Empty"/> if the dialog was canceled.
        /// </returns>
        string ShowOpenFileDialog(string filter, string fileName = null);

        /// <summary>
        /// Displays a Save File dialog to let the user specify a target file location.
        /// </summary>
        /// <param name="filter">
        /// The file filter string (e.g., "PDF Files (*.pdf)").
        /// </param>
        /// <param name="defaultFileName">
        /// The initial file name to suggest, or <see langword="null"/>.
        /// </param>
        /// <returns>
        /// The targeted full file path, or <see cref="string.Empty"/> if the dialog was canceled.
        /// </returns>
        string ShowSaveFileDialog(string filter, string defaultFileName = null);
    }
}
