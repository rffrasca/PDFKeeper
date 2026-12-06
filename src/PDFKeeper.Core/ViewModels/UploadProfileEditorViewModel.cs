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
using PDFKeeper.Core.Presentation.Enums;
using PDFKeeper.Core.Properties;
using PDFKeeper.Core.Upload.Interfaces;
using PDFKeeper.Core.Upload.Models;
using System;
using System.Collections.Generic;
using PDFKeeper.Core.Pdf.Rules.Input;
using PDFKeeper.Core.Validation.Interfaces;
using PDFKeeper.Core.Presentation.Interfaces.Dialogs;
using PDFKeeper.Core.Pdf.Rules;
using PDFKeeper.Core.SystemServices.Interfaces;
using PDFKeeper.Core.ViewModels.Base;
using PDFKeeper.Core.DataAccess.Exceptions;
using PDFKeeper.Core.DataAccess.Interfaces;

namespace PDFKeeper.Core.ViewModels
{
    /// <summary>
    /// Represents the view model for managing the upload profile editor.
    /// </summary>
    [CLSCompliant(false)]
    public sealed class UploadProfileEditorViewModel : ColumnDataListsViewModelBase
    {
        private readonly IColumnDataService columnDataService;
        private readonly IFileNameSanitizer fileNameSanitizer;
        private readonly IMessageBoxService messageBoxService;
        private readonly IValidationRule<PdfMetadataRuleInput> pdfMetadataRule;
        private readonly IUploadProfileManager uploadProfileManager;
        private readonly string uploadProfileName;
        private string name;
        private UploadProfile uploadProfile;
        private IEnumerable<string> titleTokens;

        /// <summary>
        /// Initializes a new instance of the <see cref="UploadProfileEditorViewModel"/> class.
        /// </summary>
        /// <param name="columnDataService">
        /// The <see cref="IColumnDataService"/> instance.
        /// </param>
        /// <param name="fileNameSanitizer">
        /// The <see cref="IFileNameSanitizer"/> instance.
        /// </param>
        /// <param name="messageBoxService">
        /// The <see cref="IMessageBoxService"/> instance.
        /// </param>
        /// <param name="pdfMetadataRule">
        /// The <see cref="IValidationRule{PdfMetadataRuleInput}"/> instance.
        /// </param>
        /// <param name="uploadProfileManager">
        /// The <see cref="IUploadProfileManager"/> instance.
        /// </param>
        /// <param name="uploadProfileName">
        /// The name of the upload profile to edit, or null to create a new profile.
        /// </param>
        public UploadProfileEditorViewModel(
            IColumnDataService columnDataService,
            IFileNameSanitizer fileNameSanitizer,
            IMessageBoxService messageBoxService,
            IValidationRule<PdfMetadataRuleInput> pdfMetadataRule,
            IUploadProfileManager uploadProfileManager,
            string uploadProfileName = null)
        {
            this.columnDataService = columnDataService;
            this.fileNameSanitizer = fileNameSanitizer;
            this.messageBoxService = messageBoxService;
            this.pdfMetadataRule = pdfMetadataRule;
            this.uploadProfileManager = uploadProfileManager;
            this.uploadProfileName = uploadProfileName;
            name = uploadProfileName;
            SetUploadProfile();
            InitializeCommands();            
        }

        /// <summary>
        /// Gets the command that retrieves the collections of title tokens from
        /// <see cref="UploadProfileToken"/>, and retrieves authors, categories,
        /// and tax years from the database, updating the corresponding properties.
        /// </summary>
        public IRelayCommand GetCollectionsCommand { get; private set; }

        /// <summary>
        /// Gets the command that retrieves the list of subjects from the database and updates the
        /// <see cref="Subjects"/> property.
        /// </summary>
        public IRelayCommand GetSubjectsCommand { get; private set; }

        /// <summary>
        /// Gets the command that sets the author to the selected token.
        /// </summary>
        public IRelayCommand SetAuthorToTokenCommand { get; private set; }
                
        /// <summary>
        /// Gets the command that sets the subject to the selected token.
        /// </summary>
        public IRelayCommand SetSubjectToTokenCommand { get; private set; }

        /// <summary>
        /// Gets the command that sets the name of the upload profile to a sanitized combination of
        /// the author and subject.
        /// </summary>
        public IRelayCommand SetNameToAuthorAndSubjectCommand { get; private set; }

        /// <summary>
        /// Gets the command that sets the name of the upload profile to a sanitized version of the
        /// subject.
        /// </summary>
        public IRelayCommand SetNameToSubjectCommand { get; private set; }
        
        /// <summary>
        /// Gets the command that assigns keywords to the selected token.
        /// </summary>
        public IRelayCommand SetKeywordsToTokenCommand { get; private set; }

        /// <summary>
        /// Saves the upload profile.
        /// <para>The following requirements must be met for the save to be performed:</para>
        /// <list type="bullet">
        /// <c>Name</c>, <c>Title</c>, <c>Author</c>, and <c>Subject</c> cannot be blank.
        /// </list>
        /// <list type="bullet">
        /// <c>Name</c> cannot contain invalid file name characters as defined by the
        /// operating system.
        /// </list>
        /// <list type="bullet">
        /// <c>Name</c> cannot already exist when saving a new profile.
        /// </list>
        /// </summary>
        public IRelayCommand SaveUploadProfileCommand { get; private set; }

        /// <summary>
        /// Cancels the view closing operation, prompting the user for confirmation. If the user
        /// confirms, the view is closed without saving changes.
        /// </summary>
        public IRelayCommand CancelCommand { get; private set; }

        /// <summary>
        /// Gets the underlying <see cref="UploadProfile"/> instance being edited or created.
        /// </summary>
        public UploadProfile UploadProfile => uploadProfile;

        /// <summary>
        /// Gets or sets the collection of title tokens used for populating the title field in the
        /// underlying <see cref="UploadProfile"/> instance.
        /// </summary>
        public IEnumerable<string> TitleTokens
        {
            get => titleTokens;
            set => SetProperty(ref titleTokens, value);
        }

        /// <summary>
        /// Gets or sets the name of the upload profile. When set, it updates the underlying
        /// <see cref="UploadProfile"/> instance.
        /// </summary>
        public string Name
        {
            get => name;
            set => SetProperty(ref name, value);
        }

        /// <summary>
        /// Gets or sets the category associated with the upload profile. When set, it updates the
        /// underlying <see cref="UploadProfile"/> instance.
        /// </summary>
        public string Category
        {
            get => uploadProfile.Category;
            set => uploadProfile.Category = value;
        }

        /// <summary>
        /// Gets or sets the tax year associated with the upload profile. When set, it updates the
        /// underlying <see cref="UploadProfile"/> instance.
        /// </summary>
        public string TaxYear
        {
            get => uploadProfile.TaxYear;
            set => uploadProfile.TaxYear = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the document should be flagged. When set, it
        /// updates the underlying <see cref="UploadProfile"/> instance.
        /// </summary>
        public bool FlagDocument
        {
            get => uploadProfile.FlagDocument;
            set => uploadProfile.FlagDocument = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether to perform OCR on PDF text and image data
        /// pages. When set, it updates the underlying <see cref="UploadProfile"/> instance.
        /// </summary>
        public bool OcrPdfTextAndImageDataPages
        {
            get => uploadProfile.OcrPdfTextAndImageDataPages;
            set => uploadProfile.OcrPdfTextAndImageDataPages = value;
        }

        /// <summary>
        /// Gets or sets the title associated with the upload profile. When set, it updates the
        /// underlying <see cref="UploadProfile"/> instance.
        /// </summary>
        public string Title
        {
            get => uploadProfile.Title;
            set => uploadProfile.Title = value;
        }

        /// <summary>
        /// Gets or sets the author associated with the upload profile. When set, it updates the
        /// underlying <see cref="UploadProfile"/> instance.
        /// </summary>
        public string Author
        {
            get => uploadProfile.Author;
            set
            {
                uploadProfile.Author = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the subject associated with the upload profile. When set, it updates the
        /// underlying <see cref="UploadProfile"/> instance.
        /// </summary>
        public string Subject
        {
            get => uploadProfile.Subject;
            set
            {
                uploadProfile.Subject = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the keywords associated with the upload profile. When set, it updates the
        /// underlying <see cref="UploadProfile"/> instance.
        /// </summary>
        public string Keywords
        {
            get => uploadProfile.Keywords;
            set
            {
                uploadProfile.Keywords = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Initializes the commands for the view model, associating each command with its
        /// corresponding action.
        /// </summary>
        private void InitializeCommands()
        {
            GetCollectionsCommand = new RelayCommand(GetCollections);
            GetSubjectsCommand = new RelayCommand(GetSubjects);
            SetAuthorToTokenCommand = new RelayCommand(SetAuthorToToken);
            SetSubjectToTokenCommand = new RelayCommand(SetSubjectToToken);
            SetNameToAuthorAndSubjectCommand = new RelayCommand(SetNameToAuthorAndSubject);
            SetNameToSubjectCommand = new RelayCommand(SetNameToSubject);
            SetKeywordsToTokenCommand = new RelayCommand(SetKeywordsToToken);
            SaveUploadProfileCommand = new RelayCommand(SaveUploadProfile);
            CancelCommand = new RelayCommand(Cancel);
        }

        /// <summary>
        /// Sets the <see cref="uploadProfile"/> property based on the provided
        /// <see cref="uploadProfileName"/>.
        /// </summary>
        private void SetUploadProfile()
        {
            if (uploadProfileName is null)
            {
                uploadProfile = new UploadProfile();
            }
            else
            {
                uploadProfile = uploadProfileManager.GetUploadProfile(uploadProfileName);
            }
        }

        /// <summary>
        /// Retrieves the collections of title tokens from <see cref="UploadProfileToken"/>,
        /// and retrieves authors, categories, and tax years from the database, updating the
        /// corresponding properties.
        /// </summary>
        private void GetCollections()
        {
            try
            {
                TitleTokens = UploadProfileToken.GetTitleRelatedTokens();
                Authors = columnDataService.GetAuthors(null, null, null);
                Categories = columnDataService.GetCategories(null, null, null);
                TaxYears = columnDataService.GetRangeOfTaxYears();
                OnResetBindings?.Invoke();
            }
            catch (DatabaseException ex)
            {
                messageBoxService.ShowMessage(ex.Message, true);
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
                var entry = Subject;
                Subjects = columnDataService.GetSubjects(Author, null, null);
                Subject = entry;
            }
            catch (DatabaseException ex)
            {
                messageBoxService.ShowMessage(ex.Message, true);
            }
        }

        /// <summary>
        /// Sets the <see cref="Author"/> property to the value of
        /// <see cref="UploadProfileToken.AuthorToken"/>.
        /// </summary>
        private void SetAuthorToToken()
        {
            OnApplyPendingChanges?.Invoke();
            Author = UploadProfileToken.AuthorToken;
        }

        /// <summary>
        /// Sets the <see cref="Subject"/> property to the value of
        /// <see cref="UploadProfileToken.SubjectToken"/>.
        /// </summary>
        private void SetSubjectToToken()
        {
            OnApplyPendingChanges?.Invoke();
            Subject = UploadProfileToken.SubjectToken;
        }

        /// <summary>
        /// Sets the <see cref="Name"/> property to a sanitized combination of the
        /// <see cref="Author"/> and <see cref="Subject"/> properties.
        /// </summary>
        private void SetNameToAuthorAndSubject()
        {
            OnApplyPendingChanges?.Invoke();
            var sanitizedAuthor = fileNameSanitizer.RemoveInvalidFileNameChars(Author);
            var sanitizedSubject = fileNameSanitizer.RemoveInvalidFileNameChars(Subject);
            Name = $"{sanitizedAuthor} {sanitizedSubject}";
        }

        /// <summary>
        /// Sets the <see cref="Name"/> property to a sanitized version of the
        /// <see cref="Subject"/>.
        /// </summary>
        private void SetNameToSubject()
        {
            OnApplyPendingChanges?.Invoke();
            Name = fileNameSanitizer.RemoveInvalidFileNameChars(Subject);
        }

        /// <summary>
        /// Sets the <see cref="Keywords"/> property to the keywords token defined in
        /// <see cref="UploadProfileToken"/>.
        /// </summary>
        private void SetKeywordsToToken()
        {
            OnApplyPendingChanges?.Invoke();
            Keywords = UploadProfileToken.KeywordsToken;
        }

        /// <summary>
        /// Validates the upload profile and saves it if all checks pass, displaying appropriate
        /// messages for validation failures.
        /// </summary>
        /// <remarks>
        /// Invokes callbacks to apply pending changes, handle successful saves, or cancel view
        /// closure based on validation results.
        /// </remarks>
        private void SaveUploadProfile()
        {
            var error = false;
            CancelViewClosing = false;
            OnApplyPendingChanges?.Invoke();
            var ruleResult = pdfMetadataRule.Evaluate(
                PdfMetadataRuleFactory.Create(UploadProfile));

            if (string.IsNullOrEmpty(Name))
            {
                error = true;
                messageBoxService.ShowMessage(Resources.NameCannotBeBlank, true);
            }
            else if (ruleResult.ViolationFound)
            {
                error = true;
                messageBoxService.ShowMessage(ruleResult.ViolationMessage, true);
            }
            else if (fileNameSanitizer.ContainsInvalidFileNameChars(Name))
            {
                error = true;
                messageBoxService.ShowMessage(Resources.NameContainsCharsNotAllowed, true);
            }
            else if (uploadProfileManager.GetUploadProfile(Name) != null &&
                uploadProfileName is null)
            {
                error = true;
                messageBoxService.ShowMessage(Resources.UploadProfileExists, true);
            }

            if (error.Equals(false))
            {
                uploadProfileManager.SaveUploadProfile(Name, UploadProfile, uploadProfileName);
                OnCloseViewOKResult?.Invoke();
            }
            else
            {
                OnCancelCloseView?.Invoke();
            }
        }

        /// <summary>
        /// Cancels the view closing operation, prompting the user for confirmation. If the user
        /// confirms, the view is closed; otherwise, the closing operation is canceled.
        /// </summary>
        private void Cancel()
        {
            CancelViewClosing = false;

            if (messageBoxService.ShowQuestion(Resources.CancelQuestion) == QuestionResult.Yes)
            {
                OnCloseViewCancelResult?.Invoke();
            }
            else
            {
                OnCancelCloseView?.Invoke();
            }
        }
    }
}
