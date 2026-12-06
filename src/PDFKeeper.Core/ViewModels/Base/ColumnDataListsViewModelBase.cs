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
using System.Collections.Generic;

namespace PDFKeeper.Core.ViewModels.Base
{
    /// <summary>
    /// Provides a base class for view models that manage lists of column data, such as
    /// authors, subjects, categories, and tax years.
    /// </summary>
    [CLSCompliant(false)]
    public abstract class ColumnDataListsViewModelBase : ViewModelBase
    {
        private IEnumerable<string> authors;
        private IEnumerable<string> subjects;
        private IEnumerable<string> categories;
        private IEnumerable<string> taxYears;

        /// <summary>
        /// Gets or sets the collection of author names.
        /// </summary>
        public IEnumerable<string> Authors
        {
            get => authors;
            set => SetProperty(ref authors, value);
        }

        /// <summary>
        /// Gets or sets the collection of subject names.
        /// </summary>
        public IEnumerable<string> Subjects
        {
            get => subjects;
            set => SetProperty(ref subjects, value);
        }

        /// <summary>
        /// Gets or sets the collection of category names.
        /// </summary>
        public IEnumerable<string> Categories
        {
            get => categories;
            set => SetProperty(ref categories, value);
        }

        /// <summary>
        /// Gets or sets the collection of tax years.
        /// </summary>
        public IEnumerable<string> TaxYears
        {
            get => taxYears;
            set => SetProperty(ref taxYears, value);
        }
    }
}
