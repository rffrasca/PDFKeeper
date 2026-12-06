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
using PDFKeeper.Core.Upload.Interfaces;
using PDFKeeper.Core.Properties;
using PDFKeeper.Core.Upload.Models;
using System;
using System.Security;
using PDFKeeper.Core.Presentation.Enums;
using PDFKeeper.Core.Pdf.Enums;
using PDFKeeper.Core.Pdf.Models;
using PDFKeeper.Core.DataAccess.Interfaces;
using PDFKeeper.Core.Pdf.Interfaces;
using PDFKeeper.Core.Pdf.Extensions;
using PDFKeeper.Core.Pdf.Exceptions;
using PDFKeeper.Core.Presentation.Interfaces.Dialogs;
using PDFKeeper.Core.SystemServices.Interfaces;
using PDFKeeper.Core.ViewModels.Base;
using PDFKeeper.Core.DataAccess.Exceptions;
using PDFKeeper.Core.Documents.Models;

namespace PDFKeeper.Core.ViewModels
{
    /// <summary>
    /// Represents the view model for adding a PDF document to the upload staging area.
    /// </summary>
    [CLSCompliant(false)]
    public sealed class AddPdfViewModel : ColumnDataListsViewModelBase
    {
        private readonly IColumnDataService columnDataService;
        private readonly IFileDialogService fileDialogService;
        private readonly IFileNameSanitizer fileNameSanitizer;
        private readonly IFileSystemService fileSystemService;
        private readonly IMessageBoxService messageBoxService;
        private readonly IPasswordDialogService passwordDialogService;
        private readonly IPdfMetadataService pdfMetadataService;
        private readonly IPdfSecurityService pdfSecurityService;
        private readonly IPdfUploadStagingService pdfUploadStagingService;
        private readonly IPdfViewerService pdfViewerService;
        private DocumentDto documentDto;
        private UploadProfile uploadProfile;
        private string viewText;
        private string selectedPdf;
        private PdfMetadataDto pdfMetadataDto;
        private SecureString pdfOwnerPassword;

        /// <summary>
        /// Initializes a new instance of the <see cref="AddPdfViewModel"/> class.
        /// </summary>
        /// <param name="columnDataService">
        /// The <see cref="IColumnDataService"/> instance.
        /// </param>
        /// <param name="fileDialogService">
        /// The <see cref="IFileDialogService"/> instance.
        /// </param>
        /// <param name="fileNameSanitizer">
        /// The <see cref="IFileNameSanitizer"/> instance.
        /// </param>
        /// <param name="fileSystemService">
        /// The <see cref="IFileSystemService"/> instance.
        /// </param>
        /// <param name="keyedServiceResolver">
        /// The <see cref="IKeyedServiceResolver"/> instance.
        /// </param>
        /// <param name="messageBoxService">
        /// The <see cref="IMessageBoxService"/> instance.
        /// </param>
        /// <param name="passwordDialogService">
        /// The <see cref="IPasswordDialogService"/> instance.
        /// </param>
        /// <param name="pdfMetadataService">
        /// The <see cref="IPdfMetadataService"/> instance.
        /// </param>
        /// <param name="pdfSecurityService">
        /// The <see cref="IPdfSecurityService"/> instance.
        /// </param>
        /// <param name="pdfUploadStagingService">
        /// The <see cref="IPdfUploadStagingService"/> instance.
        /// </param>
        /// <param name="pdfViewerService">
        /// The <see cref="IPdfViewerService"/> instance.
        /// </param>
        public AddPdfViewModel(
            IColumnDataService columnDataService,
            IFileDialogService fileDialogService,
            IFileNameSanitizer fileNameSanitizer,
            IFileSystemService fileSystemService,
            IKeyedServiceResolver keyedServiceResolver,
            IMessageBoxService messageBoxService,
            IPasswordDialogService passwordDialogService,
            IPdfMetadataService pdfMetadataService,
            IPdfSecurityService pdfSecurityService,
            IPdfUploadStagingService pdfUploadStagingService,
            IPdfViewerService pdfViewerService)
        {
            if (keyedServiceResolver is null)
            {
                throw new ArgumentNullException(nameof(keyedServiceResolver));
            }

            this.columnDataService = columnDataService;
            this.fileDialogService = fileDialogService;
            this.fileNameSanitizer = fileNameSanitizer;
            this.fileSystemService = fileSystemService;
            this.messageBoxService = messageBoxService;
            this.passwordDialogService = passwordDialogService;
            this.pdfMetadataService = pdfMetadataService;
            this.pdfSecurityService = pdfSecurityService;
            this.pdfUploadStagingService = pdfUploadStagingService;
            this.pdfViewerService = pdfViewerService;
            InitializeCommands();            
        }

        /// <summary>
        /// Gets or sets the action to be invoked when the Title control should be selected
        /// in the view.
        /// </summary>
        public Action OnSelectTitleControl { get; set; }

        /// <summary>
        /// Gets or sets the command to prompt the user to select the PDF from the file system.
        /// If the PDF contains an <c>Owner</c> password, the user will be prompted to enter it.
        /// <para>
        /// <see cref="IRelayCommand.Execute(string)"/>: Optional initial path for the PDF file to
        /// select.
        /// </para>
        /// </summary>
        public IRelayCommand SelectPdfCommand { get; private set; }

        /// <summary>
        /// Gets or sets the command to open the selected PDF in a restricted viewer.
        /// </summary>
        public IRelayCommand ViewPdfCommand { get; private set; }
        
        /// <summary>
        /// Gets or sets the command to set the Title control to the file name of the PDF
        /// without the extension.
        /// </summary>
        public IRelayCommand SetTitleToPdfFileNameCommand { get; private set; }

        /// <summary>
        /// Gets or sets the command to populate the Subjects drop down list.
        /// </summary>
        public IRelayCommand GetSubjectsCommand { get; private set; }

        /// <summary>
        /// Adds a copy of the PDF with the specified information metadata applied and the
        /// corresponding XML containing the specified external metadata to the
        /// <c>UploadStaging</c> folder.
        /// <para>
        /// <see cref="IRelayCommand.Execute(bool)"/>: <see langword="true"/> or
        /// <see langword="false"/> to delete the source PDF to the Operating System Recycle Bin.
        /// </para>
        /// </summary>
        public IRelayCommand AddPdfCommand { get; private set; }

        /// <summary>
        /// Cancels the view closing operation, prompting the user for confirmation. If the user
        /// confirms, the view will be closed; otherwise, the operation will be canceled.
        /// </summary>
        public IRelayCommand CancelCommand { get; private set; }

        /// <summary>
        /// Gets or sets the <see cref="UploadProfile"/> instance containing the metadata for the PDF.
        /// </summary>
        public UploadProfile UploadProfile
        {
            get => uploadProfile;
            // On a set, trigger all model properties bound to the view to update.
            set => SetProperty(ref uploadProfile, value, nameof(Title));
        }

        /// <summary>
        /// Gets or sets the title text displayed in the view, indicating whether a PDF is being
        /// added or replaced.
        /// </summary>
        public string ViewText
        {
            get => viewText;
            set => SetProperty(ref viewText, value);
        }

        /// <summary>
        /// Gets or sets the path of the selected PDF file. This property is bound to the view.
        /// </summary>
        public string SelectedPdf
        {
            get => selectedPdf;
            set => SetProperty(ref selectedPdf, value);
        }

        /// <summary>
        /// Gets or sets the category associated with the PDF document. This property is bound to
        /// the view and updates the underlying <see cref="UploadProfile"/> instance.
        /// </summary>
        public string Category
        {
            get => uploadProfile.Category;
            set => uploadProfile.Category = value;
        }

        /// <summary>
        /// Gets or sets the tax year associated with the PDF document. This property is bound to
        /// the view and updates the underlying <see cref="UploadProfile"/> instance.
        /// </summary>
        public string TaxYear
        {
            get => uploadProfile.TaxYear;
            set => uploadProfile.TaxYear = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the document should be flagged. This property
        /// is bound to the view and updates the underlying <see cref="UploadProfile"/> instance.
        /// </summary>
        public bool FlagDocument
        {
            get => uploadProfile.FlagDocument;
            set => uploadProfile.FlagDocument = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether to perform OCR on PDF text and
        /// image data pages. This property is bound to the view and updates the underlying
        /// <see cref="UploadProfile"/> instance.
        /// </summary>
        public bool OcrPdfTextAndImageDataPages
        {
            get => uploadProfile.OcrPdfTextAndImageDataPages;
            set => uploadProfile.OcrPdfTextAndImageDataPages = value;
        }
        
        /// <summary>
        /// Gets or sets the title of the PDF document. This property is bound to the view and
        /// updates the underlying <see cref="UploadProfile"/> instance.
        /// </summary>
        public string Title
        {
            get => uploadProfile.Title;
            set
            {
                uploadProfile.Title = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the author of the PDF document. This property is bound to the view and
        /// updates the underlying <see cref="UploadProfile"/> instance.
        /// </summary>
        public string Author
        {
            get => uploadProfile.Author;
            set => uploadProfile.Author = value;
        }

        /// <summary>
        /// Gets or sets the subject of the PDF document. This property is bound to the view and
        /// updates the underlying <see cref="UploadProfile"/> instance.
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
        /// Gets or sets the keywords associated with the PDF document. This property is bound to
        /// the view and updates the underlying <see cref="UploadProfile"/> instance.
        /// </summary>
        public string Keywords
        {
            get => uploadProfile.Keywords;
            set => uploadProfile.Keywords = value;
        }

        /// <summary>
        /// Sets the <see cref="DocumentDto"/> representing the document being replaced.
        /// This method is called only when the PDF in an existing database record is
        /// being replaced.
        /// </summary>
        /// <param name="documentDto">
        /// The <see cref="DocumentDto"/> instance that represents the document being replaced.
        /// </param>
        public void SetDocument(DocumentDto documentDto)
        {
            this.documentDto = documentDto;
        }

        /// <summary>
        /// Initializes the commands for the view model, associating each command with its
        /// corresponding action.
        /// </summary>
        private void InitializeCommands()
        {
            SelectPdfCommand = new RelayCommand<string>(SelectPdf);
            ViewPdfCommand = new RelayCommand(ViewPdf);
            SetTitleToPdfFileNameCommand = new RelayCommand(SetTitleToPdfFileName);
            GetSubjectsCommand = new RelayCommand(GetSubjects);
            AddPdfCommand = new RelayCommand<bool>(AddPdf);
            CancelCommand = new RelayCommand(Cancel);
        }

        /// <summary>
        /// Opens a dialog to select a PDF file, handles password protection if present, loads PDF
        /// metadata, and updates related properties and collections.
        /// </summary>
        /// <param name="pdfPath">
        /// Optional initial path for the PDF file to select.
        /// </param>
        /// <exception cref="ArgumentException">
        /// Thrown when the selected PDF file path is invalid.
        /// </exception>
        /// <exception cref="IOException">
        /// Thrown when an I/O error occurs while accessing the PDF file.
        /// </exception>
        /// <exception cref="UnauthorizedAccessException">
        /// Thrown when access to the PDF file is denied.
        /// </exception>
        private void SelectPdf(string pdfPath = null)
        {
            var selectedPdfPath = !string.IsNullOrEmpty(pdfPath)
                ? pdfPath
                : fileDialogService.ShowOpenFileDialog(Resources.PdfFilter);

            if (selectedPdfPath.Length > 0)
            {
                try
                {
                    var passwordType = pdfSecurityService.GetPasswordType(selectedPdfPath);
    
                    switch (passwordType)
                    {
                        case PdfPasswordType.None:
                            pdfMetadataDto = pdfMetadataService.Read(selectedPdfPath);
                            SelectedPdf = selectedPdfPath;
                            SetUploadProfile();
                            GetCollections();
                            break;
                        case PdfPasswordType.Owner:
                            pdfOwnerPassword = passwordDialogService.ShowDialog();

                            if (pdfOwnerPassword != null)
                            {
                                if (pdfOwnerPassword.Length > 0)
                                {
                                    pdfMetadataDto = pdfMetadataService.Read(
                                        selectedPdfPath,
                                        pdfOwnerPassword);
                                    SelectedPdf = selectedPdfPath;
                                    SetUploadProfile();
                                    GetCollections();
                                    pdfOwnerPassword.MakeReadOnly();
                                }
                                else
                                {
                                    messageBoxService.ShowMessage(
                                        Resources.PdfOwnerPasswordRequired,
                                        true);
                                    OnCloseView?.Invoke();
                                }
                            }
                            else
                            {
                                OnCloseView?.Invoke();
                            }

                            break;
                        case PdfPasswordType.User:
                            messageBoxService.ShowMessage(Resources.PdfContainsUserPassword, true);
                            OnCloseView?.Invoke();
                            break;
                        case PdfPasswordType.Unknown:
                            messageBoxService.ShowMessage(Resources.PdfInvalid, true);
                            OnCloseView?.Invoke();
                            break;
                    }
                }
                catch (Exception ex) when (
                    ex is ArgumentException ||
                    ex is UnauthorizedAccessException)
                {
                    messageBoxService.ShowMessage(ex.Message, true);
                    OnCloseView?.Invoke();
                }
            }
            else
            {
                OnCloseView?.Invoke();
            }
        }

        /// <summary>
        /// Displays the selected PDF in a restricted viewer.
        /// </summary>
        private void ViewPdf() => pdfViewerService.OpenPdfInRestrictedViewer(SelectedPdf);

        /// <summary>
        /// Sets the Title control to the file name of the selected PDF without the extension and
        /// selects the Title control.
        /// </summary>
        private void SetTitleToPdfFileName()
        {
            OnApplyPendingChanges?.Invoke();
            Title = fileNameSanitizer.GetFileNameWithoutExtension(SelectedPdf);
            OnSelectTitleControl?.Invoke();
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
        /// Adds a copy of the PDF with the specified information metadata applied and the
        /// corresponding XML containing the specified external metadata to the
        /// <c>UploadStaging</c> folder. If <paramref name="deleteSourcePdf"/> is
        /// <see langword="true"/>, the source PDF is deleted to the Operating System Recycle Bin.
        /// </summary>
        /// <param name="deleteSourcePdf">
        /// If <see langword="true"/>, the source PDF is deleted to the
        /// Operating System Recycle Bin.
        /// </param>
        private void AddPdf(bool deleteSourcePdf = false)
        {
            CancelViewClosing = false;
            OnApplyPendingChanges?.Invoke();
            pdfMetadataDto.ToPdfMetadataDto(UploadProfile);
            pdfViewerService.CloseRestrictedViewer();

            try
            {
                var modifiedPdfPath = pdfMetadataService.Write(
                    SelectedPdf,
                    pdfMetadataDto,
                    pdfOwnerPassword);
                pdfUploadStagingService.StagePdf(modifiedPdfPath);

                if (deleteSourcePdf)
                {
                    fileSystemService.DeleteToRecycleBin(SelectedPdf);
                }

                OnCloseViewOKResult?.Invoke();
            }
            catch (Exception ex) when (ex is NullReferenceException || ex is PdfDocumentException)
            {
                messageBoxService.ShowMessage(ex.Message, true);
                OnCloseView?.Invoke();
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
                pdfViewerService.CloseRestrictedViewer();
                OnCloseViewCancelResult?.Invoke();
            }
            else
            {
                OnCancelCloseView?.Invoke();
            }
        }

        /// <summary>
        /// Retrieves and updates the collections of authors, categories, and tax years, and
        /// resets data bindings.
        /// </summary>
        private void GetCollections()
        {
            try
            {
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
        /// Sets the <see cref="UploadProfile"/> properties based on the selected PDF's metadata or
        /// the existing document's metadata if replacing a PDF.
        /// </summary>
        private void SetUploadProfile()
        {
            if (documentDto != null)
            {
                ViewText = Resources.ReplacePdf;
                pdfMetadataDto.Id = documentDto.Id;
                
                UploadProfile = new UploadProfile
                {
                    Title = documentDto.Title,
                    Author = documentDto.Author,
                    Subject = documentDto.Subject,
                    Keywords = documentDto.Keywords,
                    Category = documentDto.Category,
                    TaxYear = documentDto.TaxYear,
                    FlagDocument = Convert.ToBoolean(documentDto.Flag),
                };
            }
            else
            {
                UploadProfile = pdfMetadataDto.ToUploadProfile();
            }
        }
    }
}
