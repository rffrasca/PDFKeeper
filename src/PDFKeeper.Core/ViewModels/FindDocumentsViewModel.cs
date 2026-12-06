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

using CommunityToolkit.Mvvm.Input;
using PDFKeeper.Core.DataAccess.Exceptions;
using PDFKeeper.Core.Documents.Enums;
using System;
using System.Collections.Generic;
using PDFKeeper.Core.AppSystem.Enums;
using PDFKeeper.Core.Documents.Models;
using PDFKeeper.Core.DataAccess.Interfaces;
using PDFKeeper.Core.AppSystem.Interfaces;
using PDFKeeper.Core.Validation.Interfaces;
using PDFKeeper.Core.Presentation.Interfaces.Dialogs;
using PDFKeeper.Core.Serialization.Interfaces;
using PDFKeeper.Core.ViewModels.Base;

namespace PDFKeeper.Core.ViewModels
{
    /// <summary>
    /// Represents the view model for managing the find documents window.
    /// </summary>
    [CLSCompliant(false)]
    public sealed class FindDocumentsViewModel : ColumnDataListsViewModelBase
    {
        private readonly IApplicationPolicyService applicationPolicyService;
        private readonly IColumnDataService columnDataService;
        private readonly IValidationRule<FindDocumentsParam> findDocumentsParamRule;
        private readonly IMessageBoxService messageBoxService;
        private readonly IObjectCloner objectCloner;
        private FindDocumentsParam findDocumentsParam;
        private readonly SearchTermHistory searchTermHistory;
        private bool searchTermEnabled;
        private IEnumerable<string> searchTerms;
        private bool clearSelectionsEnabled;
        private bool authorEnabled;
        private bool subjectEnabled;
        private bool categoryEnabled;
        private bool taxYearEnabled;
        private bool dateAddedEnabled;
        private bool allDocumentsEnabled;
        
        /// <summary>
        /// Initializes a new instance of the <see cref="FindDocumentsViewModel"/> class.
        /// </summary>
        /// <param name="applicationPolicyService">
        /// The <see cref="IApplicationPolicyService"/> instance.
        /// </param>
        /// <param name="columnDataService">
        /// The <see cref="IColumnDataService"/> instance.
        /// </param>
        /// <param name="findDocumentsParamRule">
        /// The <see cref="IValidationRule{FindDocumentsParam}"/> instance.
        /// </param>
        /// <param name="messageBoxService">
        /// The <see cref="IMessageBoxService"/> instance.
        /// </param>
        /// <param name="objectCloner">
        /// The <see cref="IObjectCloner"/> instance.
        /// </param>
        public FindDocumentsViewModel(
            IApplicationPolicyService applicationPolicyService,
            IColumnDataService columnDataService,
            IValidationRule<FindDocumentsParam> findDocumentsParamRule,
            IMessageBoxService messageBoxService,
            IObjectCloner objectCloner)
        {
            this.applicationPolicyService = applicationPolicyService;
            this.columnDataService = columnDataService;
            this.findDocumentsParamRule = findDocumentsParamRule;
            this.messageBoxService = messageBoxService;
            this.objectCloner = objectCloner;
            findDocumentsParam = new FindDocumentsParam();
            searchTermHistory = new SearchTermHistory();
            ApplyPolicy();
            InitializeCommands();            
        }

        /// <summary>
        /// Gets or sets the action to be invoked when the selected find action is changed.
        /// </summary>
        public Action OnRelaySelectedFindAction { get; set; }

        /// <summary>
        /// Gets the command that applies the find documents parameters from the shared state and
        /// updates the view accordingly.
        /// </summary>
        public IRelayCommand ApplyFindDocumentsParamObjectCommand { get; private set; }

        /// <summary>
        /// Gets the command that retrieves the search term history and restores the current search
        /// term.
        /// </summary>
        public IRelayCommand GetSearchTermHistoryCommand { get; private set; }

        /// <summary>
        /// Gets the command that clears the selections for author, subject, category, and tax year.
        /// </summary>
        public IRelayCommand ClearSelectionsCommand { get; private set; }

        /// <summary>
        /// Gets the command that retrieves the list of authors from the database and updates
        /// the <see cref="Authors"/> property.
        /// </summary>
        public IRelayCommand GetAuthorsCommand { get; private set; }

        /// <summary>
        /// Gets the command that retrieves the list of subjects from the database and updates
        /// the <see cref="Subjects"/> property.
        /// </summary>
        public IRelayCommand GetSubjectsCommand { get; private set; }

        /// <summary>
        /// Gets the command that retrieves the list of categories from the database and updates
        /// the <see cref="Categories"/> property.
        /// </summary>
        public IRelayCommand GetCategoriesCommand { get; private set; }

        /// <summary>
        /// Gets the command that retrieves the list of tax years from the database and updates
        /// the <see cref="TaxYears"/> property.
        /// </summary>
        public IRelayCommand GetTaxYearsCommand { get; private set; }

        /// <summary>
        /// Gets the command that performs the find documents operation based on the current
        /// parameters.
        /// </summary>
        public IRelayCommand FindDocumentsCommand { get; private set; }

        /// <summary>
        /// Gets the command that cancels the find documents operation and invokes the cancel
        /// result action.
        /// </summary>
        public IRelayCommand CancelCommand { get; private set; }

        /// <summary>
        /// Gets or sets the find documents parameters used for searching documents, and updates
        /// the view accordingly.
        /// </summary>
        public FindDocumentsParam FindDocumentsParam
        {
            get => findDocumentsParam;
            set
            {
                findDocumentsParam = value;
                OnPropertyChanged(nameof(FindBySearchTermChecked));
                OnPropertyChanged(nameof(SearchTerm));
                OnPropertyChanged(nameof(FindBySelectionsChecked));
                OnPropertyChanged(nameof(Author));
                OnPropertyChanged(nameof(Subject));
                OnPropertyChanged(nameof(Category));
                OnPropertyChanged(nameof(TaxYear));
                OnPropertyChanged(nameof(FindByDateAddedChecked));
                OnPropertyChanged(nameof(DateAdded));
                OnPropertyChanged(nameof(FindFlaggedDocumentsChecked));
                OnPropertyChanged(nameof(AllDocumentsChecked));
                SetFindActionSelection();
            }
        }

        /// <summary>
        /// Gets the selected find action based on the current state.
        /// </summary>
        public FindDocumentsMode FindActionSelected { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether the "Find by Search Term" option is checked in
        /// the find documents parameters and in the view.
        /// </summary>
        public bool FindBySearchTermChecked
        {
            get => findDocumentsParam.FindBySearchTermChecked;
            set
            {
                findDocumentsParam.FindBySearchTermChecked = value;
                OnPropertyChanged();                
                SearchTermEnabled = value;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the "Search Term" option is enabled in the
        /// view.
        /// </summary>
        public bool SearchTermEnabled
        {
            get => searchTermEnabled;
            set => SetProperty(ref searchTermEnabled, value);
        }

        /// <summary>
        /// Gets or sets the collection of search terms in the view.
        /// </summary>
        public IEnumerable<string> SearchTerms
        {
            get => searchTerms;
            set => SetProperty(ref searchTerms, value);
        }

        /// <summary>
        /// Gets or sets the search term value in the find documents parameters and in the view.
        /// </summary>
        public string SearchTerm
        {
            get => findDocumentsParam.SearchTerm;
            set
            {
                findDocumentsParam.SearchTerm = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the "Find by Selections" option is checked in
        /// the find documents parameters and in the view.
        /// </summary>
        public bool FindBySelectionsChecked
        {
            get => findDocumentsParam.FindBySelectionsChecked;
            set
            {
                findDocumentsParam.FindBySelectionsChecked = value;
                OnPropertyChanged();                
                ClearSelectionsEnabled = value;
                AuthorEnabled = value;
                SubjectEnabled = value;
                CategoryEnabled = value;
                TaxYearEnabled = value;
            }
        }
        
        /// <summary>
        /// Gets or sets a value indicating whether the "Clear Selections" control is enabled in
        /// the view.
        /// </summary>
        public bool ClearSelectionsEnabled
        {
            get => clearSelectionsEnabled;
            set => SetProperty(ref clearSelectionsEnabled, value);
        }

        /// <summary>
        /// Gets or sets a value indicating whether the "Author" option is enabled in the find
        /// documents parameters and in the view.
        /// </summary>
        public bool AuthorEnabled
        {
            get => authorEnabled;
            set => SetProperty(ref authorEnabled, value);
        }

        /// <summary>
        /// Gets or sets the author value in the find documents parameters and in the view.
        /// </summary>
        public string Author
        {
            get => findDocumentsParam.Author;
            set
            {
                findDocumentsParam.Author = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the "Subject" option is enabled in the find
        /// documents parameters and in the view.
        /// </summary>
        public bool SubjectEnabled
        {
            get => subjectEnabled;
            set => SetProperty(ref subjectEnabled, value);
        }

        /// <summary>
        /// Gets or sets the subject value in the find documents parameters and in the view.
        /// </summary>
        public string Subject
        {
            get => findDocumentsParam.Subject;
            set
            {
                findDocumentsParam.Subject = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the "Category" option is enabled in the find
        /// documents parameters and in the view.
        /// </summary>
        public bool CategoryEnabled
        {
            get => categoryEnabled;
            set => SetProperty(ref categoryEnabled, value);
        }

        /// <summary>
        /// Gets or sets the category value in the find documents parameters and in the view.
        /// </summary>
        public string Category
        {
            get => findDocumentsParam.Category;
            set
            {
                findDocumentsParam.Category = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the "Tax Year" option is enabled in the find
        /// documents parameters and in the view.
        /// </summary>
        public bool TaxYearEnabled
        {
            get => taxYearEnabled;
            set => SetProperty(ref taxYearEnabled, value);
        }

        /// <summary>
        /// Gets or sets the tax year value in the find documents parameters and in the view.
        /// </summary>
        public string TaxYear
        {
            get => findDocumentsParam.TaxYear;
            set
            {
                findDocumentsParam.TaxYear = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the "Date Added" option is checked in the find
        /// documents parameters and in the view.
        /// </summary>
        public bool FindByDateAddedChecked
        {
            get => findDocumentsParam.FindByDateAddedChecked;
            set
            {
                findDocumentsParam.FindByDateAddedChecked = value;
                OnPropertyChanged();                
                DateAddedEnabled = value;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the "Date Added" option is enabled in the find
        /// documents parameters and in the view.
        /// </summary>
        public bool DateAddedEnabled
        {
            get => dateAddedEnabled;
            set => SetProperty(ref dateAddedEnabled, value);
        }

        /// <summary>
        /// Gets or sets the date added value in the find documents parameters and in the view.
        /// </summary>
        public string DateAdded
        {
            get => findDocumentsParam.DateAdded;
            set
            {
                findDocumentsParam.DateAdded = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the "Find Flagged Documents" option is checked
        /// in the find documents parameters and in the view.
        /// </summary>
        public bool FindFlaggedDocumentsChecked
        {
            get => findDocumentsParam.FindFlaggedDocumentsChecked;
            set
            {
                findDocumentsParam.FindFlaggedDocumentsChecked = value;
                OnPropertyChanged();                
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the "All Documents" option is enabled in the
        /// find documents parameters and in the view.
        /// </summary>
        public bool AllDocumentsEnabled
        {
            get => allDocumentsEnabled;
            set => SetProperty(ref allDocumentsEnabled, value);
        }

        /// <summary>
        /// Gets or sets a value indicating whether the "All Documents" option is checked in the
        /// find documents parameters and in the view.
        /// </summary>
        public bool AllDocumentsChecked
        {
            get => findDocumentsParam.AllDocumentsChecked;
            set
            {
                findDocumentsParam.AllDocumentsChecked = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Applies the application policy to determine whether all documents listing is enabled or
        /// disabled.
        /// </summary>
        private void ApplyPolicy() =>
            AllDocumentsEnabled = !applicationPolicyService.GetPolicyValue(
                ApplicationPolicy.DisableAllDocumentsListing);

        /// <summary>
        /// Initializes the commands for the view model, associating each command with its
        /// corresponding action.
        /// </summary>
        private void InitializeCommands()
        {
            ApplyFindDocumentsParamObjectCommand = new RelayCommand(ApplyFindDocumentsParamObject);
            GetSearchTermHistoryCommand = new RelayCommand(GetSearchTermHistory);
            ClearSelectionsCommand = new RelayCommand(ClearSelections);
            GetAuthorsCommand = new RelayCommand(GetAuthors);
            GetSubjectsCommand = new RelayCommand(GetSubjects);
            GetCategoriesCommand = new RelayCommand(GetCategories);
            GetTaxYearsCommand = new RelayCommand(GetTaxYears);
            FindDocumentsCommand = new RelayCommand(FindDocuments);
            CancelCommand = new RelayCommand(Cancel);
        }

        /// <summary>
        /// Applies the find documents parameters from the shared state, cloning the parameters to
        /// avoid modifying the original state.
        /// </summary>
        private void ApplyFindDocumentsParamObject()
        {
            if (FindDocumentsState.FindDocumentsParam != null)
            {
                FindDocumentsParam = objectCloner.Clone(FindDocumentsState.FindDocumentsParam);
            }
            else
            {
                SetFindActionSelection();
            }
        }

        /// <summary>
        /// Retrieves the search term history and restores the current search term.
        /// </summary>
        private void GetSearchTermHistory()
        {
            var entry = SearchTerm;
            SearchTerms = searchTermHistory.GetSearchTerms();
            SearchTerm = entry;
        }

        /// <summary>
        /// Clears the selections for author, subject, category, and tax year in the find documents
        /// parameters.
        /// </summary>
        private void ClearSelections()
        {
            Author = null;
            Subject = null;
            Category = null;
            TaxYear = null;
        }

        /// <summary>
        /// Retrieves the list of authors from the database and updates the <see cref="Authors"/>
        /// property.
        /// </summary>
        private void GetAuthors()
        {
            try
            {
                OnLongOperationStarted?.Invoke();
                var selection = Author;
                Authors = columnDataService.GetAuthors(Subject, Category, TaxYear);
                Author = selection;
            }
            catch (DatabaseException ex)
            {
                messageBoxService.ShowMessage(ex.Message, true);
            }
            finally
            {
                OnLongOperationFinished?.Invoke();
            }
        }

        /// <summary>
        /// Retrieves the list of subjects from the database and updates the <see cref="Subjects"/>
        /// property.
        /// </summary>
        private void GetSubjects()
        {
            try
            {
                OnLongOperationStarted?.Invoke();
                var selection = Subject;
                Subjects = columnDataService.GetSubjects(Author, Category, TaxYear);
                Subject = selection;
            }
            catch (DatabaseException ex)
            {
                messageBoxService.ShowMessage(ex.Message, true);
            }
            finally
            {
                OnLongOperationFinished?.Invoke();
            }
        }

        /// <summary>
        /// Retrieves the list of categories from the database and updates the
        /// <see cref="Categories"/> property.
        /// </summary>
        private void GetCategories()
        {
            try
            {
                OnLongOperationStarted?.Invoke();
                var selection = Category;
                Categories = columnDataService.GetCategories(Author, Subject, TaxYear);
                Category = selection;
            }
            catch (DatabaseException ex)
            {
                messageBoxService.ShowMessage(ex.Message, true);
            }
            finally
            {
                OnLongOperationFinished?.Invoke();
            }
        }

        /// <summary>
        /// Retrieves the list of tax years from the database and updates the
        /// <see cref="TaxYears"/> property.
        /// </summary>
        private void GetTaxYears()
        {
            try
            {
                OnLongOperationStarted?.Invoke();
                var selection = TaxYear;
                TaxYears = columnDataService.GetTaxYears(Author, Subject, Category);
                TaxYear = selection;
            }
            catch (DatabaseException ex)
            {
                messageBoxService.ShowMessage(ex.Message, true);
            }
            finally
            {
                OnLongOperationFinished?.Invoke();
            }
        }

        /// <summary>
        /// Performs the find documents operation based on the current parameters, validates the
        /// parameters, and invokes the appropriate result actions.
        /// </summary>
        private void FindDocuments()
        {
            CancelViewClosing = false;
            OnApplyPendingChanges?.Invoke();
            var ruleResult = findDocumentsParamRule.Evaluate(FindDocumentsParam);
            
            if (!ruleResult.ViolationFound)
            {
                FindDocumentsState.FindDocumentsParam = objectCloner.Clone(FindDocumentsParam);

                if (FindBySearchTermChecked)
                {
                    searchTermHistory.Add(SearchTerm);
                }

                OnCloseViewOKResult?.Invoke();
            }
            else
            {
                messageBoxService.ShowMessage(ruleResult.ViolationMessage, true);
                OnCancelCloseView?.Invoke();
            }
        }

        /// <summary>
        /// Cancels the find documents operation and invokes the cancel result action.
        /// </summary>
        private void Cancel()
        {
            CancelViewClosing = false;
            OnCloseViewCancelResult?.Invoke();
        }

        /// <summary>
        /// Sets the selected find action based on the current state of the find documents
        /// parameters.
        /// </summary>
        private void SetFindActionSelection()
        {
            if (FindBySearchTermChecked)
            {
                FindActionSelected = FindDocumentsMode.FindBySearchTerm;
            }
            else if (FindBySelectionsChecked)
            {
                FindActionSelected = FindDocumentsMode.FindBySelections;
            }
            else if (FindByDateAddedChecked)
            {
                FindActionSelected = FindDocumentsMode.FindByDateAdded;
            }
            else if (FindFlaggedDocumentsChecked)
            {
                FindActionSelected = FindDocumentsMode.FindFlaggedDocuments;
            }
            else if (AllDocumentsChecked)
            {
                FindActionSelected = FindDocumentsMode.AllDocuments;
            }
            else
            {
                FindActionSelected = FindDocumentsMode.FindBySearchTerm;
            }

            OnRelaySelectedFindAction?.Invoke();
        }
    }
}
