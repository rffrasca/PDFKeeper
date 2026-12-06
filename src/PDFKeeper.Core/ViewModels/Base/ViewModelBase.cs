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

using CommunityToolkit.Mvvm.ComponentModel;
using System;

namespace PDFKeeper.Core.ViewModels.Base
{
    /// <summary>
    /// Provides a base class for ViewModels, implementing common UI interaction callbacks and
    /// lifecycle state flags to facilitate communication between the ViewModel and the View
    /// without direct references.
    /// </summary>
    [CLSCompliant(false)]
    public abstract class ViewModelBase : ObservableObject
    {
        /// <summary>
        /// Gets or sets an action to be invoked when a long-running operation starts, allowing
        /// the View to respond appropriately (e.g., showing a loading indicator).
        /// </summary>
        public Action OnLongOperationStarted { get; set; }

        /// <summary>
        /// Gets or sets an action to be invoked when a long-running operation finishes, allowing
        /// the View to respond appropriately (e.g., hiding a loading indicator).
        /// </summary>
        public Action OnLongOperationFinished { get; set; }

        /// <summary>
        /// Gets or sets an action to be invoked when the ViewModel requests the View to apply any
        /// pending changes, facilitating a decoupled interaction pattern.
        /// </summary>
        public Action OnApplyPendingChanges { get; set; }

        /// <summary>
        /// Gets or sets an action to be invoked when the ViewModel requests the View to reset its
        /// bindings, allowing for a decoupled way to refresh the UI state.
        /// </summary>
        public Action OnResetBindings { get; set; }

        /// <summary>
        /// Gets or sets an action to be invoked when the ViewModel requests the View to
        /// close, allowing for a decoupled interaction pattern.
        /// </summary>
        public Action OnCloseViewOKResult { get; set; }

        /// <summary>
        /// Gets or sets an action to be invoked when the ViewModel requests the View to
        /// close with a cancel result, allowing for a decoupled interaction pattern.
        /// </summary>
        public Action OnCloseViewCancelResult { get; set; }

        /// <summary>
        /// Gets or sets an action to be invoked when the ViewModel requests the View to
        /// close, allowing for a decoupled interaction pattern.
        /// </summary>
        public Action OnCloseView { get; set; }

        /// <summary>
        /// Gets or sets an action to be invoked when the ViewModel requests the View to
        /// cancel the close operation, allowing for a decoupled interaction pattern.
        /// </summary>
        public Action OnCancelCloseView { get; set; }

        /// <summary>
        /// Gets or sets an action to be invoked when the ViewModel requests the View to
        /// reset, allowing for a decoupled interaction pattern.
        /// </summary>
        public Action OnResetView { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the ViewModel requests to cancel the closing
        /// of the View.
        /// </summary>
        public bool CancelViewClosing { get; set; }
    }
}
