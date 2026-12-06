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

namespace PDFKeeper.Core.SystemServices.Interfaces
{
    /// <summary>
    /// Provides an abstraction for managing system clipboard change notifications.
    /// </summary>
    public interface IClipboardListener
    {
        /// <summary>
        /// Registers a window handle to start receiving system clipboard notifications.
        /// </summary>
        /// <param name="handle">
        /// The handle to the window that will listen for notifications.
        /// </param>
        void AddListener(IntPtr handle);

        /// <summary>
        /// Unregisters a window handle from receiving system clipboard notifications.
        /// </summary>
        /// <param name="handle">
        /// The handle to the window that was listening for notifications.
        /// </param>
        void RemoveListener(IntPtr handle);
    }
}
