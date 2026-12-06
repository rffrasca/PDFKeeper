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
using PDFKeeper.Core.Documents.Enums;
using PDFKeeper.Core.Presentation.Interfaces.Dialogs;
using PDFKeeper.Core.ViewModels.Base;
using System;
using System.Collections.Generic;

namespace PDFKeeper.Core.ViewModels
{
    /// <summary>
    /// Represents the view model for managing a list of column data.
    /// </summary>
    [CLSCompliant(false)]
    public sealed class ColumnDataListViewModel : ViewModelBase
    {
        private readonly IColumnDataService columnDataService;
        private readonly IMessageBoxService messageBoxService;
        private readonly ColumnDataField columnDataField;
        private IEnumerable<string> items;

        /// <summary>
        /// Initializes a new instance of the <see cref="ColumnDataListViewModel"/> class.
        /// </summary>
        /// <param name="columnDataService">
        /// The <see cref="IColumnDataService"/> instance.
        /// </param>
        /// <param name="messageBoxService">
        /// The <see cref="IMessageBoxService"/> instance.
        /// </param>
        /// <param name="columnDataField">
        /// The name of the document attribute field for column data listing.
        /// </param>
        public ColumnDataListViewModel(
            IColumnDataService columnDataService,
            IMessageBoxService messageBoxService,
            ColumnDataField columnDataField)
        {
            this.columnDataService = columnDataService;
            this.messageBoxService = messageBoxService;
            this.columnDataField = columnDataField;
            GetColumnData();
        }
        
        /// <summary>
        /// Gets or sets the collection of column data items.
        /// </summary>
        public IEnumerable<string> Items
        {
            get => items;
            set => SetProperty(ref items, value);
        }
        
        /// <summary>
        /// Retrieves the column data based on the specified column data field.
        /// </summary>
        private void GetColumnData()
        {
            try
            {
                switch (columnDataField)
                {
                    case ColumnDataField.Author:
                        Items = columnDataService.GetAuthors(null, null, null);
                        break;
                    case ColumnDataField.Subject:
                        Items = columnDataService.GetSubjects(null, null, null);
                        break;
                    case ColumnDataField.Category:
                        Items = columnDataService.GetCategories(null, null, null);
                        break;
                    case ColumnDataField.TaxYear:
                        Items = columnDataService.GetRangeOfTaxYears();
                        break;
                }
            }
            catch (DatabaseException ex)
            {
                messageBoxService.ShowMessage(ex.Message, true);
            }
        }
    }
}
