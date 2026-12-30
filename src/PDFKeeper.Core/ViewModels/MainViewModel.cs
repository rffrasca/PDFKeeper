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
using PDFKeeper.Core.AppSystem.Enums;
using PDFKeeper.Core.AppSystem.Interfaces;
using PDFKeeper.Core.AppSystem.Interfaces.ApplicationFolders;
using PDFKeeper.Core.AppSystem.Models;
using PDFKeeper.Core.Common.Extensions;
using PDFKeeper.Core.DataAccess.Enums;
using PDFKeeper.Core.DataAccess.Exceptions;
using PDFKeeper.Core.DataAccess.Interfaces;
using PDFKeeper.Core.Documents.Enums;
using PDFKeeper.Core.Documents.Extensions;
using PDFKeeper.Core.Documents.Interfaces;
using PDFKeeper.Core.Documents.Models;
using PDFKeeper.Core.Pdf.Enums;
using PDFKeeper.Core.Pdf.Interfaces;
using PDFKeeper.Core.Pdf.Interfaces.Caching;
using PDFKeeper.Core.Pdf.Interfaces.Splitter;
using PDFKeeper.Core.Presentation.Enums;
using PDFKeeper.Core.Presentation.Interfaces;
using PDFKeeper.Core.Presentation.Interfaces.Dialogs;
using PDFKeeper.Core.Properties;
using PDFKeeper.Core.SystemServices.Exceptions;
using PDFKeeper.Core.SystemServices.Interfaces;
using PDFKeeper.Core.Upload.Interfaces;
using PDFKeeper.Core.Validation.Interfaces;
using PDFKeeper.Core.ViewModels.Base;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PDFKeeper.Core.ViewModels
{
    /// <summary>
    /// Represents the view model for managing the main application window.
    /// </summary>
    [CLSCompliant(false)]
    public sealed class MainViewModel : ViewModelBase
    {
        private readonly IAliasService aliasService;
        private readonly IApplicationFolderExplorer applicationFolderExplorer;
        private readonly IApplicationPolicyService applicationPolicyService;
        private readonly IClipboardListener clipboardListener;
        private readonly IClipboardService clipboardService;
        private readonly IDbSessionManager dbSessionManager;
        private readonly IDateTimeProvider dateTimeProvider;
        private readonly IDocumentExportService documentExportService;
        private readonly IDocumentListStateTracker documentListStateTracker;
        private readonly IDocumentRepositoryFactory documentRepositoryFactory;
        private readonly IFileDialogService fileDialogService;
        private readonly IFileNameSanitizer fileNameSanitizer;
        private readonly IFileSystemService fileSystemService;
        private readonly IFolderBrowserDialogService folderBrowserDialogService;
        private readonly IKeyedServiceResolver keyedServiceResolver;
        private readonly ILocalDbMaintenanceService localDbMaintenanceService;
        private readonly ILocalDbPathManager localDbPathManager;
        private readonly IMessageBoxService messageBoxService;
        private readonly INetworkState networkState;
        private readonly IPdfAttachmentService pdfAttachmentService;
        private readonly IPdfFileCache pdfFileCache;
        private readonly IPdfPreviewService pdfPreviewService;
        private readonly IPdfSplitterService pdfSplitterService;
        private readonly IPdfUploadQueryService pdfUploadQueryService;
        private readonly IPdfUploadService pdfUploadService;
        private readonly IPdfViewerService pdfViewerService;
        private readonly ITextPrintingService textPrintingService;
        private readonly IUploadFolderMaintenanceService uploadFolderMaintenanceService;
        private readonly ApplicationInfoDto applicationInfo;
        private IDialogService addPdfDialogService;
        private IDialogService setTitleDialogService;
        private IDialogService setAuthorDialogService;
        private IDialogService setSubjectDialogService;
        private IDialogService setCategoryDialogService;
        private IDialogService setTaxYearDialogService;
        private IDialogService setDateTimeAddedDialogService;
        private IDialogService setPreviewPixelDensityDialogService;
        private IDialogService optionsDialogService;
        private IDialogService aboutBoxDialogService;
        private IValidationRule<string> notesSizeRule;
        private string viewTitleText;
        private bool toolStripVisible;
        private bool statusStripVisible;
        private bool fileAddMenuEnabled;
        private bool fileOpenMenuEnabled;
        private bool fileSaveMenuEnabled;
        private bool fileSaveAsMenuEnabled;
        private bool fileBurstMenuEnabled;
        private bool fileExtractMenuEnabled;
        private bool fileExtractAllAttachmentsMenuEnabled;
        private bool fileExtractAllEmbeddedFilesMenuEnabled;
        private bool fileCopyPdfToClipboardEnabled;
        private bool filePrintMenuEnabled;
        private bool filePrintPreviewMenuEnabled;
        private bool fileDatabaseMenuVisible;
        private bool fileExportMenuEnabled;
        private bool editUndoMenuEnabled;
        private bool editCutMenuEnabled;
        private bool editCopyMenuEnabled;
        private bool editPasteMenuEnabled;
        private bool editSelectAllMenuEnabled;
        private bool editRestoreMenuEnabled;
        private bool editAppendDateTimeMenuEnabled;
        private bool editAppendTextMenuEnabled;
        private bool editReplacePdfMenuEnabled;
        private bool editFlagDocumentMenuEnabled;
        private bool editFlagDocumentMenuChecked;
        private bool documentsFindMenuEnabled;
        private bool documentsSelectMenuEnabled;
        private bool documentsSetTitleMenuEnabled;
        private bool documentsSetAuthorMenuEnabled;
        private bool documentsSetSubjectMenuEnabled;
        private bool documentsSetCategoryMenuEnabled;
        private bool documentsSetTaxYearMenuEnabled;
        private bool documentsSetDateTimeAddedMenuEnabled;
        private bool documentsDeleteMenuEnabled;
        private bool viewSetPreviewPixelDensityMenuEnabled;
        private bool viewToolBarChecked;
        private bool viewStatusBarChecked;
        private bool toolsUploadProfilesMenuEnabled;
        private string idColumnHeaderValue;
        private string titleColumnHeaderValue;
        private string authorColumnHeaderValue;
        private string subjectColumnHeaderValue;
        private string categoryColumnHeaderValue;
        private string taxYearColumnHeaderValue;
        private string addedColumnHeaderValue;
        private IEnumerable<DocumentListItemDto> documents;
        private readonly Collection<int> checkedDocumentIds;
        private bool documentsEnabled;
        private int currentDocumentId;
        private bool documentDataEnabled;
        private string notes;
        private string selectedNotes;
        private bool notesFocused;
        private bool notesReadOnly;
        private string keywords;
        private string selectedKeywords;
        private bool keywordsFocused;
        private string text;
        private string selectedText;
        private bool textFocused;
        private string searchTermSnippets;
        private string selectedSearchTermSnippets;
        private bool searchTermSnippetsFocused;
        private bool searchTermSnippetsVisible;
        private byte[] preview;
        private bool documentsProgressBarVisible;
        private int documentsProgressBarMinimum;
        private int documentsProgressBarMaximum;
        private bool uploadProgressBarVisible;
        private bool refreshingDocumentsImageVisible;
        private bool flagImageVisible;
        private bool uploadRejectedImageVisible;
        private DocumentDto currentDocument;
        private int documentsListRefreshInterval;
        private int documentsListRefreshIntervalMin;
        private int documentsListRefreshIntervalMax;

        /// <summary>
        /// Initializes a new instance of the <see cref="MainViewModel"/> class.
        /// </summary>
        /// <param name="aliasService">
        /// The <see cref="IAliasService"/> instance.
        /// </param>
        /// <param name="applicationFolderExplorer">
        /// The <see cref="IApplicationFolderExplorer"/> instance.
        /// </param>
        /// <param name="applicationInfoService">
        /// The <see cref="IApplicationInfoService"/> instance.
        /// </param>
        /// <param name="clipboardListener">
        /// The <see cref="IClipboardListener"/> instance.
        /// </param>
        /// <param name="clipboardService">
        /// The <see cref="IClipboardService"/> instance.
        /// </param>
        /// <param name="applicationPolicyService">
        /// The <see cref="IApplicationPolicyService"/> instance.
        /// </param>
        /// <param name="dbSessionManager">
        /// The <see cref="IDbSessionManager"/> instance.
        /// </param>
        /// <param name="dateTimeProvider">
        /// The <see cref="IDateTimeProvider"/> instance.
        /// </param>
        /// <param name="documentExportService">
        /// The <see cref="IDocumentExportService"/> instance.
        /// </param>
        /// <param name="documentListStateTracker">
        /// The <see cref="IDocumentListStateTracker"/> instance.
        /// </param>
        /// <param name="documentRepositoryFactory">
        /// The <see cref="IDocumentRepositoryFactory"/> instance.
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
        /// <param name="folderBrowserDialogService">
        /// The <see cref="IFolderBrowserDialogService"/> instance.
        /// </param>
        /// <param name="keyedServiceResolver">
        /// The <see cref="IKeyedServiceResolver"/> instance.
        /// </param>
        /// <param name="localDbMaintenanceService">
        /// The <see cref="ILocalDbMaintenanceService"/> instance.
        /// </param>
        /// <param name="localDbPathManager">
        /// The <see cref="ILocalDbPathManager"/> instance.
        /// </param>
        /// <param name="messageBoxService">
        /// The <see cref="IMessageBoxService"/> instance.
        /// </param>
        /// <param name="networkState">
        /// The <see cref="INetworkState"/> instance.
        /// </param>
        /// <param name="pdfAttachmentService">
        /// The <see cref="IPdfAttachmentService"/> instance.
        /// </param>
        /// <param name="pdfFileCache">
        /// The <see cref="IPdfFileCache"/> instance.
        /// </param>
        /// <param name="pdfPreviewService">
        /// The <see cref="IPdfPreviewService"/> instance.
        /// </param>
        /// <param name="pdfSplitterService">
        /// The <see cref="IPdfSplitterService"/> instance.
        /// </param>
        /// <param name="pdfUploadQueryService">
        /// The <see cref="IPdfUploadQueryService"/> instance.
        /// </param>
        /// <param name="pdfUploadService">
        /// The <see cref="IPdfUploadService"/> instance.
        /// </param>
        /// <param name="pdfViewerService">
        /// The <see cref="IPdfViewerService"/> instance.
        /// </param>
        /// <param name="textPrintingService">
        /// The <see cref="ITextPrintingService"/> instance.
        /// </param>
        /// <param name="uploadFolderMaintenanceService">
        /// The <see cref="IUploadFolderMaintenanceService"/> instance.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="applicationInfoService"/> is <c>null</c>.
        /// </exception>
        public MainViewModel(
            IAliasService aliasService,
            IApplicationFolderExplorer applicationFolderExplorer,
            IApplicationInfoService applicationInfoService,
            IApplicationPolicyService applicationPolicyService,
            IClipboardListener clipboardListener,
            IClipboardService clipboardService,
            IDbSessionManager dbSessionManager,
            IDateTimeProvider dateTimeProvider,
            IDocumentExportService documentExportService,
            IDocumentListStateTracker documentListStateTracker,
            IDocumentRepositoryFactory documentRepositoryFactory,
            IFileDialogService fileDialogService,
            IFileNameSanitizer fileNameSanitizer,
            IFileSystemService fileSystemService,
            IFolderBrowserDialogService folderBrowserDialogService,
            IKeyedServiceResolver keyedServiceResolver,
            ILocalDbMaintenanceService localDbMaintenanceService,
            ILocalDbPathManager localDbPathManager,
            IMessageBoxService messageBoxService,
            INetworkState networkState,
            IPdfAttachmentService pdfAttachmentService,
            IPdfFileCache pdfFileCache,
            IPdfPreviewService pdfPreviewService,
            IPdfSplitterService pdfSplitterService,
            IPdfUploadQueryService pdfUploadQueryService,
            IPdfUploadService pdfUploadService,
            IPdfViewerService pdfViewerService,
            ITextPrintingService textPrintingService,
            IUploadFolderMaintenanceService uploadFolderMaintenanceService)
        {
            this.aliasService = aliasService;
            this.applicationFolderExplorer = applicationFolderExplorer;
            this.applicationPolicyService = applicationPolicyService;
            this.clipboardListener = clipboardListener;
            this.clipboardService = clipboardService;
            this.dbSessionManager = dbSessionManager;
            this.dateTimeProvider = dateTimeProvider;
            this.documentExportService = documentExportService;
            this.documentListStateTracker = documentListStateTracker;
            this.documentRepositoryFactory = documentRepositoryFactory;
            this.fileDialogService = fileDialogService;
            this.fileNameSanitizer = fileNameSanitizer;
            this.fileSystemService = fileSystemService;
            this.folderBrowserDialogService = folderBrowserDialogService;
            this.keyedServiceResolver = keyedServiceResolver;
            this.localDbMaintenanceService = localDbMaintenanceService;
            this.localDbPathManager = localDbPathManager;
            this.messageBoxService = messageBoxService;
            this.networkState = networkState;
            this.pdfAttachmentService = pdfAttachmentService;
            this.pdfFileCache = pdfFileCache;
            this.pdfPreviewService = pdfPreviewService;
            this.pdfSplitterService = pdfSplitterService;
            this.pdfUploadQueryService = pdfUploadQueryService;
            this.pdfUploadService = pdfUploadService;
            this.pdfViewerService = pdfViewerService;
            this.textPrintingService = textPrintingService;
            this.uploadFolderMaintenanceService = uploadFolderMaintenanceService;
            applicationInfo = applicationInfoService?.GetApplicationInfo() ??
                throw new ArgumentNullException(nameof(applicationInfoService));
            ResolveKeyedServices();            
            SetActions();
            checkedDocumentIds = new Collection<int>();
            InitializeCommands();
            SetViewTitleText();
            InitializeDocumentsListRefresh();
        }

        /// <summary>
        /// Gets or sets the callback used to retrieve the host window handle.
        /// </summary>
        public Func<IntPtr> GetWindowHandle { get; set; }

        /// <summary>
        /// Gets or sets the callback invoked when application or view settings change.
        /// </summary>
        public Action OnSettingsChanged { get; set; }

        /// <summary>
        /// Gets or sets the callback invoked to check for an available application update.
        /// </summary>
        public Action OnCheckForUpdate { get; set; }

        /// <summary>
        /// Gets or sets the callback invoked to retrieve the current view state.
        /// </summary>
        public Action OnGetViewState { get; set; }

        /// <summary>
        /// Gets or sets the callback invoked to undo the last edit in the notes text control.
        /// </summary>
        public Action OnUndoNotes { get; set; }

        /// <summary>
        /// Gets or sets the callback invoked to cut the selected text from the notes text control.
        /// </summary>
        public Action OnCutNotes { get; set; }

        /// <summary>
        /// Gets or sets the callback invoked to copy selected text to the clipboard.
        /// </summary>
        public Action OnCopyText { get; set; }

        /// <summary>
        /// Gets or sets the callback invoked to paste clipboard content into the notes
        /// text control.
        /// </summary>
        public Action OnPasteNotes { get; set; }

        /// <summary>
        /// Gets or sets the callback invoked to select all text in the text control that
        /// has focus.
        /// </summary>
        public Action OnSelectAllText { get; set; }

        /// <summary>
        /// Gets or sets the callback invoked to open the find documents view.
        /// </summary>
        public Action OnFindDocuments { get; set; }

        /// <summary>
        /// Gets or sets the callback invoked to select (check) or deselect (uncheck) all
        /// documents in the view.
        /// </summary>
        public Action<bool> OnSelectAllDocuments { get; set; }

        /// <summary>
        /// Gets or sets the callback invoked to open the upload profiles view.
        /// </summary>
        public Action OnManageUploadProfiles { get; set; }

        /// <summary>
        /// Gets or sets the callback invoked to display applicatin help.
        /// </summary>
        public Action OnShowHelp { get; set; }

        /// <summary>
        /// Gets or sets the callback invoked to initiate a drag-and-drop operation for the
        /// specified PDF file path.
        /// </summary>
        public Action<string> OnPdfDoDragDrop { get; set; }

        /// <summary>
        /// Gets or sets the callback invoked to scroll to the end of the notes text control.
        /// </summary>
        public Action OnScrollToEndOfNotesText { get; set; }

        /// <summary>
        /// Gets or sets the callback invoked when a blocking upload operation starts.
        /// </summary>
        public Action OnBlockingUploadStarted { get; set; }

        /// <summary>
        /// Gets or sets the callback invoked when a blocking upload operation finishes.
        /// </summary>
        public Action OnBlockingUploadFinished { get; set; }

        /// <summary>
        /// Gets or sets the callback invoked to advance the progress indicator by one step.
        /// </summary>        
        public Action OnProgressBarPerformStep { get; set; }

        /// <summary>
        /// Gets or sets the callback invoked after all checked documents have been processed.
        /// </summary>
        public Action OnCheckedDocumentsProcessed { get; set; }

        /// <summary>
        /// Gets or sets the callback invoked when checking for flagged documents starts.
        /// </summary>
        public Action OnCheckForFlaggedDocumentsStarted { get; set; }

        /// <summary>
        /// Gets or sets the callback invoked when checking for flagged documents finishes.
        /// </summary>
        public Action OnCheckForFlaggedDocumentsFinished { get; set; }

        /// <summary>
        /// Gets or sets the callback invoked when checking for document list changes starts.
        /// </summary>
        public Action OnCheckForDocumentsListChangesStarted { get; set; }

        /// <summary>
        /// Gets or sets the callback invoked when checking for document list changes finishes.
        /// </summary>
        public Action OnCheckForDocumentsListChangesFinished { get; set; }

        /// <summary>
        /// Gets or sets the callback invoked when PDF file upload workflow starts.
        /// </summary>
        public Action OnUploadPdfFilesStarted { get; set; }

        /// <summary>
        /// Gets or sets the callback invoked when PDF file upload workflow finishes.
        /// </summary>
        public Action OnUploadPdfFilesFinished { get; set; }

        /// <summary>
        /// Gets or sets the callback invoked when updating the documents list changes flag starts.
        /// </summary>
        public Action OnSetDocumentsListHasChangesStarted { get; set; }

        /// <summary>
        /// Gets or sets the callback invoked when updating the documents list changes flag
        /// finishes.
        /// </summary>
        public Action OnSetDocumentsListHasChangesFinished { get; set; }

        /// <summary>
        /// Gets or sets the callback invoked to save the view state settings.
        /// </summary>
        public Action OnSetViewState { get; set; }

        /// <summary>
        /// Gets the command executed when clipboard state updates are handled.
        /// </summary>
        public IRelayCommand ClipboardUpdateCommand { get; private set; }

        /// <summary>
        /// Gets the command executed when the view loads to run initial startup actions.
        /// <para>
        /// <see cref="IRelayCommand.Execute(object)"/> parameter (<see cref="StartupAction"/>):
        /// The <see cref="StartupAction"/> to perform.
        /// </para>
        /// </summary>
        public IRelayCommand ViewLoadCommand { get; private set; }

        /// <summary>
        /// Gets the command used to add a PDF.
        /// <para>
        /// <see cref="IRelayCommand.Execute(object)"/> parameter (<see cref="string"/>):
        /// The optional file path of the PDF to add.
        /// </para>
        /// </summary>
        public IRelayCommand AddPdfCommand { get; private set; }

        /// <summary>
        /// Gets the command that opens the PDF for each currently selected (checked) document in
        /// the view.
        /// </summary>
        public IRelayCommand OpenPdfForEachSelectedDocumentCommand { get; private set; }

        /// <summary>
        /// Gets the command that saves changes made to the notes for the current document.
        /// </summary>
        public IRelayCommand SaveNotesCommand { get; private set; }

        /// <summary>
        /// Gets the command that saves the current PDF or text content for the current document
        /// to a chosen file path.
        /// </summary>
        public IRelayCommand PdfOrTextSaveAsCommand { get; private set; }

        /// <summary>
        /// Gets the asynchronous command that splits or bursts the current document's PDF into
        /// pages or sections into the chosen folder path.
        /// </summary>
        public IAsyncRelayCommand BurstCurrentDocumentPdfCommand { get; private set; }

        /// <summary>
        /// Gets the asynchronous command that extracts all attached files from the PDF of the
        /// current document.
        /// <para>
        /// <see cref="IRelayCommand.Execute(object)"/> parameter 
        /// (<see cref="PdfAttachmentType"/>): The <see cref="PdfAttachmentType"/> to extract from
        /// the PDF.
        /// </para>
        /// </summary>
        public IAsyncRelayCommand ExtractAllAttachedFromCurrentDocumentPdfCommand
        { get; private set; }

        /// <summary>
        /// Gets the command that copies the current document's PDF to the clipboard.
        /// </summary>
        public IRelayCommand CopyCurrentDocumentPdfToClipboardCommand { get; private set; }

        /// <summary>
        /// Gets the command that prints the document text data to the selected printer.
        /// </summary>
        public IRelayCommand PrintDocumentDataTextCommand { get; private set; }

        /// <summary>
        /// Gets the command that opens a print preview for the document text data.
        /// </summary>
        public IRelayCommand PrintDocumentDataTextWithPreviewCommand { get; private set; }

        /// <summary>
        /// Gets the command that creates a local document database.
        /// </summary>
        /// <remarks>
        /// This command is only available when the <see cref="DbProviderType"/> is
        /// <see cref="DbProviderType.Sqlite"/>.
        /// </remarks>
        public IRelayCommand AddLocalDatabaseCommand { get; private set; }

        /// <summary>
        /// Gets the command that opens an existing local document database.
        /// </summary>
        /// <remarks>
        /// This command is only available when the <see cref="DbProviderType"/> is
        /// <see cref="DbProviderType.Sqlite"/>.
        /// </remarks>
        public IRelayCommand OpenLocalDatabaseCommand { get; private set; }

        /// <summary>
        /// Gets the command that moves the local document database to a new location.
        /// </summary>
        /// <remarks>
        /// This command is only available when the <see cref="DbProviderType"/> is
        /// <see cref="DbProviderType.Sqlite"/>.
        /// </remarks>
        public IRelayCommand MoveLocalDatabaseCommand { get; private set; }

        /// <summary>
        /// Gets the command that exports each currently selected (checked) document in the view.
        /// </summary>
        public IRelayCommand ExportEachSelectedDocumentCommand { get; private set; }

        /// <summary>
        /// Gets the command that closes the application view.
        /// </summary>
        public IRelayCommand CloseCommand { get; private set; }

        /// <summary>
        /// Gets the command that undoes the last edit in the notes text control.
        /// </summary>
        public IRelayCommand UndoNotesCommand { get; private set; }

        /// <summary>
        /// Gets the command that cuts the selected text from the notes text control.
        /// </summary>
        public IRelayCommand CutNotesCommand { get; private set; }

        /// <summary>
        /// Gets the command that copies selected text to the clipboard.
        /// </summary>
        public IRelayCommand CopyTextCommand { get; private set; }

        /// <summary>
        /// Gets the command that pastes clipboard content into the notes text control.
        /// </summary>
        public IRelayCommand PasteNotesCommand { get; private set; }

        /// <summary>
        /// Gets the command that selects all text in the active text control.
        /// </summary>
        public IRelayCommand SelectAllTextCommand { get; private set; }

        /// <summary>
        /// Gets the command that restores notes content to its previous or saved state.
        /// </summary>
        public IRelayCommand RestoreNotesCommand { get; private set; }

        /// <summary>
        /// Gets the command that appends the current date and time into the notes text control.
        /// </summary>
        public IRelayCommand AppendDateTimeIntoNotesCommand { get; private set; }

        /// <summary>
        /// Gets the command that appends text from an external file into the notes text control.
        /// </summary>
        public IRelayCommand AppendTextFromFileIntoNotesCommand { get; private set; }

        /// <summary>
        /// Gets the command that replaces the PDF associated with the current document.
        /// </summary>
        public IRelayCommand ReplaceCurrentDocumentPdfCommand { get; private set; }

        /// <summary>
        /// Gets the command that updates the flag state of the current document.
        /// </summary>
        public IRelayCommand UpdateCurrentDocumentFlagStateCommand { get; private set; }

        /// <summary>
        /// Gets the command that opens the Find Documents dialog.
        /// </summary>
        public IRelayCommand FindDocumentsCommand { get; private set; }

        /// <summary>
        /// Gets the command that selects (checks) all documents in the list.
        /// </summary>
        public IRelayCommand SelectAllDocumentsCommand { get; private set; }

        /// <summary>
        /// Gets the command that clears (unchecks) all documents in the list.
        /// </summary>
        public IRelayCommand SelectNoDocumentsCommand { get; private set; }

        /// <summary>
        /// Gets the command that sets or updates the title on each selected (checked) document
        /// in the view.
        /// </summary>
        public IRelayCommand SetTitleOnEachSelectedDocumentCommand { get; private set; }

        /// <summary>
        /// Gets the command that sets or updates the author on each selected (checked) document
        /// in the view.
        /// </summary>
        public IRelayCommand SetAuthorOnEachSelectedDocumentCommand { get; private set; }

        /// <summary>
        /// Gets the command that sets or updates the subject on each selected (checked) document
        /// in the view.
        /// </summary>
        public IRelayCommand SetSubjectOnEachSelectedDocumentCommand { get; private set; }

        /// <summary>
        /// Gets the command that sets or updates the category on each selected (checked) document
        /// in the view.
        /// </summary>
        public IRelayCommand SetCategoryOnEachSelectedDocumentCommand { get; private set; }

        /// <summary>
        /// Gets the command that sets or updates the tax year on each selected (checked) document
        /// in the view.
        /// </summary>
        public IRelayCommand SetTaxYearOnEachSelectedDocumentCommand { get; private set; }

        /// <summary>
        /// Gets the command that sets or updates the date and time added on each selected
        /// (checked) document in the view.
        /// </summary>
        public IRelayCommand SetDateTimeAddedOnEachSelectedDocumentCommand { get; private set; }

        /// <summary>
        /// Gets the command that deletes each currently selected (checked) document in the view.
        /// </summary>
        public IRelayCommand DeleteEachSelectedDocumentCommand { get; private set; }

        /// <summary>
        /// Gets the command that synchronizes checked states on view menu items.
        /// </summary>
        public IRelayCommand SetViewMenuItemsCheckedStateCommand { get; private set; }

        /// <summary>
        /// Gets the command that opens the set preview pixel density dialog.
        /// </summary>
        public IRelayCommand SetPreviewPixelDensityCommand { get; private set; }

        /// <summary>
        /// Gets the command that toggles visibility of the tool strip.
        /// </summary>
        public IRelayCommand ToggleToolStripVisibleStateCommand { get; private set; }

        /// <summary>
        /// Gets the command that toggles visibility of the status strip.
        /// </summary>
        public IRelayCommand ToggleStatusStripVisibleStateCommand { get; private set; }

        /// <summary>
        /// Gets the command that opens the options dialog.
        /// </summary>
        public IRelayCommand ShowOptionsCommand { get; private set; }

        /// <summary>
        /// Gets the command that opens the upload profiles view.
        /// </summary>
        public IRelayCommand ManageUploadProfilesCommand { get; private set; }

        /// <summary>
        /// Gets the command that displays application help.
        /// </summary>
        public IRelayCommand ShowHelpCommand { get; private set; }

        /// <summary>
        /// Gets the command that displays the About box.
        /// </summary>
        public IRelayCommand ShowAboutBoxCommand { get; private set; }

        /// <summary>
        /// Gets the command that updates display header labels across document grid view columns.
        /// </summary>
        public IRelayCommand SetHeaderValueOnColumnsCommand { get; private set; }

        /// <summary>
        /// Gets the command that sets a collection of checked document ID's and sets menu state on
        /// applicable menu items.
        /// <para>
        /// <see cref="IRelayCommand.Execute(object)"/> parameter (<see cref="Collection{T}"/>):
        /// The <see cref="Collection{T}"/> of document ID's, where <c>T</c> is <see cref="int"/>.
        /// </para>
        /// </summary>
        public IRelayCommand SetCheckedDocumentIdsCommand { get; private set; }

        /// <summary>
        /// Gets the command that opens the PDF for the current document.
        /// <para>
        /// <see cref="IRelayCommand.Execute(object)"/> parameter (<see cref="bool"/>):
        /// <see langword="true"/> or <see langword="false"/> to show PDF with default application.
        /// </para>
        /// </summary>
        public IRelayCommand OpenPdfForCurrentDocumentCommand { get; private set; }

        /// <summary>
        /// Gets the command that starts a drag-and-drop operation for the current document's PDF.
        /// </summary>
        public IRelayCommand DoDragDropPdfForCurrentDocumentCommand { get; private set; }

        /// <summary>
        /// Gets the command that sets the state for a text box enter event.
        /// <para>
        /// <see cref="IRelayCommand.Execute(object)"/> parameter (<see cref="bool"/>):
        /// <see langword="true"/> or <see langword="false"/> if the user can undo the previous
        /// operation.
        /// </para>
        /// </summary>
        public IRelayCommand SetStateOnTextBoxEnterEventCommand { get; private set; }

        /// <summary>
        /// Gets the command that is to be called when the notes text changes.
        /// <para>
        /// <see cref="IRelayCommand.Execute(object)"/> parameter (<see cref="bool"/>):
        /// <see langword="true"/> or <see langword="false"/> if the user can undo the previous
        /// operation.
        /// </para>
        /// </summary>
        public IRelayCommand NotesTextChangedCommand { get; private set; }

        /// <summary>
        /// Gets the command that updates state based on the current text selection in a text
        /// control.
        /// </summary>
        public IRelayCommand SetStateForTextBoxSelectedTextCommand { get; private set; }

        /// <summary>
        /// Gets the command that updates state when focus leaves a text control.
        /// </summary>
        public IRelayCommand SetStateOnTextBoxLeaveEventCommand { get; private set; }

        /// <summary>
        /// Gets the command that opens the folder containing rejected upload files.
        /// </summary>
        public IRelayCommand OpenUploadRejectedFolderCommand { get; private set; }

        /// <summary>
        /// Gets the asynchronous command that checks for flagged documents.
        /// </summary>
        public IAsyncRelayCommand CheckForFlaggedDocumentsCommand { get; private set; }

        /// <summary>
        /// Gets the command that checks for changes in the documents list.
        /// </summary>
        public IRelayCommand CheckForDocumentsListChangesCommand { get; private set; }

        /// <summary>
        /// Gets the asynchronous command that uploads PDF files.
        /// </summary>
        public IAsyncRelayCommand UploadPdfFilesCommand { get; private set; }

        /// <summary>
        /// Gets the command that updates the state indicating whether the documents list
        /// has changes.
        /// </summary>
        public IRelayCommand SetDocumentsListHasChangesCommand { get; private set; }

        /// <summary>
        /// Gets the command executed before the view closes to handle pre-close checks or cleanup.
        /// </summary>
        public IRelayCommand BeforeViewClosingCommand { get; private set; }

        /// <summary>
        /// Gets the command executed when the view is closing to perform final teardown.
        /// </summary>
        public IRelayCommand ViewClosingCommand { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether the view is currently minimized.
        /// </summary>
        public bool ViewMinimized { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the local database is compacted after a delete
        /// operation.
        /// </summary>
        /// <remarks>
        /// This command is only available when the <see cref="DbProviderType"/> is
        /// <see cref="DbProviderType.Sqlite"/>.
        /// </remarks>
        public bool CompactLocalDatabaseAfterDelete { get; set; }

        /// <summary>
        /// Gets or sets the pixel density used when rendering document previews.
        /// </summary>
        public decimal PreviewPixelDensity { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether PDFs open using the system's default
        /// application.
        /// </summary>
        public bool OpenPdfWithDefaultApplication { get; set; }

        /// <summary>
        /// Gets or sets the title text displayed for the view.
        /// </summary>
        public string ViewTitleText
        {
            get => viewTitleText;
            set => viewTitleText = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the tool strip is visible, synchronizing
        /// <see cref="ViewToolBarChecked"/>.
        /// </summary>
        public bool ToolStripVisible
        {
            get => toolStripVisible;
            set
            {
                toolStripVisible = value;
                OnPropertyChanged();
                ViewToolBarChecked = value;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the status strip is visible, synchronizing
        /// <see cref="ViewStatusBarChecked"/>.
        /// </summary>
        public bool StatusStripVisible
        {
            get => statusStripVisible;
            set
            {
                statusStripVisible = value;
                OnPropertyChanged();
                ViewStatusBarChecked = value;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the File Add menu item is enabled.
        /// </summary>
        public bool FileAddMenuEnabled
        {
            get => fileAddMenuEnabled;
            set
            {
                fileAddMenuEnabled = CheckInsertGranted(value);
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the File Open menu item is enabled.
        /// </summary>
        public bool FileOpenMenuEnabled
        {
            get => fileOpenMenuEnabled;
            set
            {
                fileOpenMenuEnabled = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the File Save menu item is enabled.
        /// </summary>
        public bool FileSaveMenuEnabled
        {
            get => fileSaveMenuEnabled;
            set
            {
                fileSaveMenuEnabled = CheckUpdateGranted(value);
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the File Save As menu item is enabled.
        /// </summary>
        public bool FileSaveAsMenuEnabled
        {
            get => fileSaveAsMenuEnabled;
            set
            {
                fileSaveAsMenuEnabled = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the File Burst menu item is enabled.
        /// </summary>
        public bool FileBurstMenuEnabled
        {
            get => fileBurstMenuEnabled;
            set
            {
                fileBurstMenuEnabled = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the File Extract menu item is enabled.
        /// </summary>
        public bool FileExtractMenuEnabled
        {
            get => fileExtractMenuEnabled;
            set
            {
                fileExtractMenuEnabled = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the File Extract All Attachments menu item is
        /// enabled.
        /// </summary>
        public bool FileExtractAllAttachmentsMenuEnabled
        {
            get => fileExtractAllAttachmentsMenuEnabled;
            set
            {
                fileExtractAllAttachmentsMenuEnabled = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the File Extract All Embedded Files menu item
        /// is enabled.
        /// </summary>
        public bool FileExtractAllEmbeddedFilesMenuEnabled
        {
            get => fileExtractAllEmbeddedFilesMenuEnabled;
            set
            {
                fileExtractAllEmbeddedFilesMenuEnabled = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether File Copy PDF to Clipboard menu item is
        /// enabled.
        /// </summary>
        public bool FileCopyPdfToClipboardEnabled
        {
            get => fileCopyPdfToClipboardEnabled;
            set
            {
                fileCopyPdfToClipboardEnabled = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the File Print menu item is enabled.
        /// </summary>
        public bool FilePrintMenuEnabled
        {
            get => filePrintMenuEnabled;
            set
            {
                filePrintMenuEnabled = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the File Print Preview menu item is enabled.
        /// </summary>
        public bool FilePrintPreviewMenuEnabled
        {
            get => filePrintPreviewMenuEnabled;
            set
            {
                filePrintPreviewMenuEnabled = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the File Database menu is visible.
        /// </summary>
        /// <remarks>
        /// This menu item is only visible when the <see cref="DbProviderType"/> is
        /// <see cref="DbProviderType.Sqlite"/>.
        /// </remarks>
        public bool FileDatabaseMenuVisible
        {
            get => fileDatabaseMenuVisible;
            set
            {
                fileDatabaseMenuVisible = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the File Export menu item is enabled.
        /// </summary>
        public bool FileExportMenuEnabled
        {
            get => fileExportMenuEnabled;
            set
            {
                fileExportMenuEnabled = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the Edit Undo menu item is enabled.
        /// </summary>
        public bool EditUndoMenuEnabled
        {
            get => editUndoMenuEnabled;
            set
            {
                editUndoMenuEnabled = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the Edit Cut menu item is enabled.
        /// </summary>
        public bool EditCutMenuEnabled
        {
            get => editCutMenuEnabled;
            set
            {
                editCutMenuEnabled = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the Edit Copy menu item is enabled.
        /// </summary>
        public bool EditCopyMenuEnabled
        {
            get => editCopyMenuEnabled;
            set
            {
                editCopyMenuEnabled = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the Edit Paste menu item is enabled.
        /// </summary>
        public bool EditPasteMenuEnabled
        {
            get => editPasteMenuEnabled;
            set
            {
                editPasteMenuEnabled = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the Edit Select All menu item is enabled.
        /// </summary>
        public bool EditSelectAllMenuEnabled
        {
            get => editSelectAllMenuEnabled;
            set
            {
                editSelectAllMenuEnabled = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the Edit Restore menu item is enabled.
        /// </summary>
        public bool EditRestoreMenuEnabled
        {
            get => editRestoreMenuEnabled;
            set
            {
                editRestoreMenuEnabled = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the Edit Append Date/Time menu item is enabled.
        /// </summary>
        public bool EditAppendDateTimeMenuEnabled
        {
            get => editAppendDateTimeMenuEnabled;
            set
            {
                editAppendDateTimeMenuEnabled = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the Edit Append Text menu item is enabled.
        /// </summary>
        public bool EditAppendTextMenuEnabled
        {
            get => editAppendTextMenuEnabled;
            set
            {
                editAppendTextMenuEnabled = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the Edit Replace PDF menu item is enabled.
        /// </summary>
        public bool EditReplacePdfMenuEnabled
        {
            get => editReplacePdfMenuEnabled;
            set
            {
                editReplacePdfMenuEnabled = CheckUpdateGranted(value);
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the Edit Flag Document menu item is enabled.
        /// </summary>
        public bool EditFlagDocumentMenuEnabled
        {
            get => editFlagDocumentMenuEnabled;
            set
            {
                editFlagDocumentMenuEnabled = CheckUpdateGranted(value);
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the Edit Flag Document menu item is checked.
        /// </summary>
        public bool EditFlagDocumentMenuChecked
        {
            get => editFlagDocumentMenuChecked;
            set
            {
                editFlagDocumentMenuChecked = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the Documents Find menu item is enabled.
        /// </summary>
        public bool DocumentsFindMenuEnabled
        {
            get => documentsFindMenuEnabled;
            set => SetProperty(ref documentsFindMenuEnabled, value);
        }

        /// <summary>
        /// Gets or sets a value indicating whether the Documents Select menu item is enabled.
        /// </summary>
        public bool DocumentsSelectMenuEnabled
        {
            get => documentsSelectMenuEnabled;
            set
            {
                documentsSelectMenuEnabled = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the Documents Set Title menu item is enabled.
        /// </summary>
        public bool DocumentsSetTitleMenuEnabled
        {
            get => documentsSetTitleMenuEnabled;
            set
            {
                documentsSetTitleMenuEnabled = CheckUpdateGranted(value);
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the Documents Set Author menu item is enabled.
        /// </summary>
        public bool DocumentsSetAuthorMenuEnabled
        {
            get => documentsSetAuthorMenuEnabled;
            set
            {
                documentsSetAuthorMenuEnabled = CheckUpdateGranted(value);
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the Documents Set Subject menu item is enabled.
        /// </summary>
        public bool DocumentsSetSubjectMenuEnabled
        {
            get => documentsSetSubjectMenuEnabled;
            set
            {
                documentsSetSubjectMenuEnabled = CheckUpdateGranted(value);
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the Documents Set Category menu item is
        /// enabled.
        /// </summary>
        public bool DocumentsSetCategoryMenuEnabled
        {
            get => documentsSetCategoryMenuEnabled;
            set
            {
                documentsSetCategoryMenuEnabled = CheckUpdateGranted(value);
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the Documents Set Tax Year menu item is
        /// enabled.
        /// </summary>
        public bool DocumentsSetTaxYearMenuEnabled
        {
            get => documentsSetTaxYearMenuEnabled;
            set
            {
                documentsSetTaxYearMenuEnabled = CheckUpdateGranted(value);
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the Documents Set Date/Time Added menu item is
        /// enabled.
        /// </summary>
        public bool DocumentsSetDateTimeAddedMenuEnabled
        {
            get => documentsSetDateTimeAddedMenuEnabled;
            set
            {
                documentsSetDateTimeAddedMenuEnabled = CheckUpdateGranted(value);
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the Documents Delete menu item is enabled.
        /// </summary>
        public bool DocumentsDeleteMenuEnabled
        {
            get => documentsDeleteMenuEnabled;
            set
            {
                documentsDeleteMenuEnabled = CheckDeleteGranted(value);
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the View Set Preview Pixel Density menu item is
        /// enabled.
        /// </summary>
        public bool ViewSetPreviewPixelDensityMenuEnabled
        {
            get => viewSetPreviewPixelDensityMenuEnabled;
            set
            {
                viewSetPreviewPixelDensityMenuEnabled = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the View Tool Bar menu item is checked.
        /// </summary>
        public bool ViewToolBarChecked
        {
            get => viewToolBarChecked;
            set
            {
                viewToolBarChecked = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the View Status Bar menu item is checked.
        /// </summary>
        public bool ViewStatusBarChecked
        {
            get => viewStatusBarChecked;
            set
            {
                viewStatusBarChecked = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the Tools Upload Profiles menu item is enabled.
        /// </summary>
        public bool ToolsUploadProfilesMenuEnabled
        {
            get => toolsUploadProfilesMenuEnabled;
            set
            {
                toolsUploadProfilesMenuEnabled = CheckInsertGranted(value);
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the header label for the document identifier column in the documents
        /// view control.
        /// </summary>
        public string IdColumnHeaderValue
        {
            get => idColumnHeaderValue;
            set
            {
                idColumnHeaderValue = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the header label for the document title column in the documents
        /// view control.
        /// </summary>
        public string TitleColumnHeaderValue
        {
            get => titleColumnHeaderValue;
            set
            {
                titleColumnHeaderValue = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the header label for the document author column in the documents
        /// view control.
        /// </summary>
        public string AuthorColumnHeaderValue
        {
            get => authorColumnHeaderValue;
            set
            {
                authorColumnHeaderValue = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the header label for the document subject column in the documents
        /// view control.
        /// </summary>
        public string SubjectColumnHeaderValue
        {
            get => subjectColumnHeaderValue;
            set
            {
                subjectColumnHeaderValue = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the header label for the document category column in the documents
        /// view control.
        /// </summary>
        public string CategoryColumnHeaderValue
        {
            get => categoryColumnHeaderValue;
            set
            {
                categoryColumnHeaderValue = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the header label for the tax year column in the documents view control.
        /// </summary>
        public string TaxYearColumnHeaderValue
        {
            get => taxYearColumnHeaderValue;
            set
            {
                taxYearColumnHeaderValue = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the header label for the date added column in the documents view control.
        /// </summary>
        public string AddedColumnHeaderValue
        {
            get => addedColumnHeaderValue;
            set
            {
                addedColumnHeaderValue = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the collection of items in the documents view control, and updates whether
        /// document selection menu actions are enabled.
        /// </summary>
        public IEnumerable<DocumentListItemDto> Documents
        {
            get => documents;
            set
            {
                SetProperty(ref documents, value);
                DocumentsSelectMenuEnabled = documents != null && documents.Any();
            }
        }

        /// <summary>
        /// Gets the collection of identifiers for documents currently checked in the view.
        /// </summary>
        public Collection<int> CheckedDocumentIds => checkedDocumentIds;

        /// <summary>
        /// Gets or sets a value indicating whether the documents view control is enabled.
        /// </summary>
        public bool DocumentsEnabled
        {
            get => documentsEnabled;
            set
            {
                documentsEnabled = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the identifier of the currently selected document and triggers
        /// selection-change handling.
        /// </summary>
        public int CurrentDocumentId 
        {
            get => currentDocumentId;
            set
            {
                SetProperty(ref currentDocumentId, value);
                OnDocumentSelectionChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether document-level data operations and dependent
        /// file, edit, and view menu actions are enabled.
        /// </summary>
        public bool DocumentDataEnabled
        {
            get => documentDataEnabled;
            set
            {
                SetProperty(ref documentDataEnabled, value);
                FileOpenMenuEnabled = documentDataEnabled;
                FileSaveAsMenuEnabled = documentDataEnabled;
                FileBurstMenuEnabled = documentDataEnabled;
                FileCopyPdfToClipboardEnabled = documentDataEnabled;
                EditReplacePdfMenuEnabled = documentDataEnabled;
                EditFlagDocumentMenuEnabled = documentDataEnabled;
                ViewSetPreviewPixelDensityMenuEnabled = documentDataEnabled;
            }
        }

        /// <summary>
        /// Gets or sets the notes text associated with the selected document.
        /// </summary>
        public string Notes
        {
            get => notes;
            set
            {
                notes = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the currently selected text in the notes text control.
        /// </summary>
        public string SelectedNotes
        {
            get => selectedNotes;
            set
            {
                selectedNotes = value;
                SetStateForTextBoxSelectedText();
            }
        }

        /// <summary>
        /// Gets or sets the previous notes text used for change or undo tracking.
        /// </summary>
        public string PreviousNotes { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the notes text has changed.
        /// </summary>
        public bool NotesChanged { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the notes text control is read-only based on
        /// update permissions.
        /// </summary>
        public bool NotesReadOnly
        {
            get => notesReadOnly;
            set => notesReadOnly = !CheckUpdateGranted(value);
        }

        /// <summary>
        /// Gets or sets a value indicating whether the notes text control has focus.
        /// </summary>
        public bool NotesFocused
        {
            get => notesFocused;
            set => notesFocused = value;            
        }

        /// <summary>
        /// Gets or sets the keywords associated with the selected document.
        /// </summary>
        public string Keywords
        {
            get => keywords;
            set => SetProperty(ref keywords, value);
        }

        /// <summary>
        /// Gets or sets the currently selected text in the keywords control.
        /// </summary>
        public string SelectedKeywords
        {
            get => selectedKeywords;
            set
            {
                selectedKeywords = value;
                SetStateForTextBoxSelectedText();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the keywords text control has focus.
        /// </summary>
        public bool KeywordsFocused
        {
            get => keywordsFocused;
            set => keywordsFocused = value;
        }

        /// <summary>
        /// Gets or sets the extracted text associated with the selected document.
        /// </summary>
        public string Text
        {
            get => text;
            set => SetProperty(ref text, value);
        }

        /// <summary>
        /// Gets or sets the currently selected text in the text control.
        /// </summary>
        public string SelectedText
        {
            get => selectedText;
            set
            {
                selectedText = value;
                SetStateForTextBoxSelectedText();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the text control has focus.
        /// </summary>
        public bool TextFocused
        {
            get => textFocused;
            set => textFocused = value;
        }

        /// <summary>
        /// Gets or sets the matching search term snippets text for the selected document.
        /// </summary>
        public string SearchTermSnippets
        {
            get => searchTermSnippets;
            set => SetProperty(ref searchTermSnippets, value);
        }

        /// <summary>
        /// Gets or sets the currently selected text in the search term snippets control.
        /// </summary>
        public string SelectedSearchTermSnippets
        {
            get => selectedSearchTermSnippets;
            set
            {
                selectedSearchTermSnippets = value;
                SetStateForTextBoxSelectedText();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the search term snippets text control
        /// has focus.
        /// </summary>
        public bool SearchTermSnippetsFocused
        {
            get => searchTermSnippetsFocused;
            set => searchTermSnippetsFocused = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the Search Term Snippets tab page is visible
        /// in the view.
        /// </summary>
        public bool SearchTermSnippetsVisible
        {
            get => searchTermSnippetsVisible;
            set
            {
                searchTermSnippetsVisible = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the rendered preview image bytes for the selected document.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage(
            "Performance",
            "CA1819:Properties should not return arrays",
            Justification = "Required for UI binding and binary buffer compatibility.")]
        public byte[] Preview
        {
            get => preview;
            set => SetProperty(ref preview, value);
        }

        /// <summary>
        /// Gets or sets a value indicating whether the documents processing progress bar is
        /// visible on the status bar in the view.
        /// </summary>
        public bool DocumentsProgressBarVisible
        {
            get => documentsProgressBarVisible;
            set
            {
                SetProperty(ref documentsProgressBarVisible, value);
                DocumentsFindMenuEnabled = !value;
            }
        }

        /// <summary>
        /// Gets or sets the minimum value of the documents processing progress bar on the
        /// status bar in the view.
        /// </summary>
        public int DocumentsProgressBarMinimum
        {
            get => documentsProgressBarMinimum;
            set => SetProperty(ref documentsProgressBarMinimum, value);
        }

        /// <summary>
        /// Gets or sets the maximum value of the documents processing progress bar on the
        /// status bar in the view.
        /// </summary>
        public int DocumentsProgressBarMaximum
        {
            get => documentsProgressBarMaximum;
            set => SetProperty(ref documentsProgressBarMaximum, value);
        }

        /// <summary>
        /// Gets or sets a value indicating whether the upload progress bar is visible on the
        /// status bar in the view.
        /// </summary>
        public bool UploadProgressBarVisible
        {
            get => uploadProgressBarVisible;
            set => SetProperty(ref uploadProgressBarVisible, value);
        }

        /// <summary>
        /// Gets or sets a value indicating whether the refreshing documents image is visible on
        /// the status bar in the view.
        /// </summary>
        public bool RefreshingDocumentsImageVisible
        {
            get => refreshingDocumentsImageVisible;
            set => SetProperty(ref refreshingDocumentsImageVisible, value);
        }

        /// <summary>
        /// Gets or sets a value indicating whether the flag image is visible on the status bar in
        /// the view.
        /// </summary>
        public bool FlagImageVisible
        {
            get => flagImageVisible;
            set => SetProperty(ref flagImageVisible, value);
        }

        /// <summary>
        /// Gets or sets a value indicating whether the upload rejected image is visible on the
        /// status bar in the view.
        /// </summary>
        public bool UploadRejectedImageVisible
        {
            get => uploadRejectedImageVisible;
            set => SetProperty(ref uploadRejectedImageVisible, value);
        }

        /// <summary>
        /// Gets or sets the interval, in milliseconds, at which the documents list is refreshed
        /// to check for changes.
        /// </summary>
        public int DocumentsListRefreshInterval
        {
            get => documentsListRefreshInterval;
            set => SetProperty(ref documentsListRefreshInterval, value);
        }

        /// <summary>
        /// Resolves the keyed services required by the view model, retrieving instances of dialog
        /// services and validation rules using the <see cref="IKeyedServiceResolver"/>.
        /// </summary>
        private void ResolveKeyedServices()
        {
            addPdfDialogService = keyedServiceResolver.GetRequiredKeyedService<
                IDialogService>(DialogServiceKey.AddPdf);
            setTitleDialogService = keyedServiceResolver.GetRequiredKeyedService<
                IDialogService>(DialogServiceKey.SetTitle);
            setAuthorDialogService = keyedServiceResolver.GetRequiredKeyedService<
                IDialogService>(DialogServiceKey.SetAuthor);
            setSubjectDialogService = keyedServiceResolver.GetRequiredKeyedService<
                IDialogService>(DialogServiceKey.SetSubject);
            setCategoryDialogService = keyedServiceResolver.GetRequiredKeyedService<
                IDialogService>(DialogServiceKey.SetCategory);
            setTaxYearDialogService = keyedServiceResolver.GetRequiredKeyedService<
                IDialogService>(DialogServiceKey.SetTaxYear);
            setDateTimeAddedDialogService = keyedServiceResolver.GetRequiredKeyedService<
                IDialogService>(DialogServiceKey.SetDateTimeAdded);
            setPreviewPixelDensityDialogService = keyedServiceResolver.GetRequiredKeyedService<
                IDialogService>(DialogServiceKey.SetPreviewPixelDensity);
            optionsDialogService = keyedServiceResolver.GetRequiredKeyedService<
                IDialogService>(DialogServiceKey.Options);
            aboutBoxDialogService = keyedServiceResolver.GetRequiredKeyedService<
                IDialogService>(DialogServiceKey.AboutBox);
            notesSizeRule = keyedServiceResolver.GetRequiredKeyedService<
                IValidationRule<string>>(StringRuleKey.Notes);
        }

        /// <summary>
        /// Sets the actions to be performed when certain events occur, such as changes to the
        /// local database path or changes to the parameters for finding documents. These actions
        /// include updating the view title text and reloading documents as necessary.
        /// </summary>
        private void SetActions()
        {
            localDbPathManager.OnLocalDbPathChanged = () =>
            {
                SetViewTitleText();
                OnResetBindings?.Invoke();
            };

            FindDocumentsState.OnFindDocumentsParamChanged = () => LoadDocuments(false);
        }

        /// <summary>
        /// Initializes the commands used in the view model, associating each command with its
        /// corresponding action method.
        /// </summary>
        private void InitializeCommands()
        {
            ClipboardUpdateCommand = new RelayCommand(
                OnClipboardUpdate);
            ViewLoadCommand = new RelayCommand<StartupAction>(
                OnViewLoad);
            AddPdfCommand = new RelayCommand<string>(
                AddPdf);
            OpenPdfForEachSelectedDocumentCommand = new RelayCommand(
                OpenPdfForEachSelectedDocument);
            SaveNotesCommand = new RelayCommand(
                SaveNotes);
            PdfOrTextSaveAsCommand = new RelayCommand(
                PdfOrTextSaveAs);
            BurstCurrentDocumentPdfCommand = new AsyncRelayCommand(
                BurstCurrentDocumentPdf);
            ExtractAllAttachedFromCurrentDocumentPdfCommand = 
                new AsyncRelayCommand<PdfAttachmentType>(
                    ExtractAllAttachedFromCurrentDocumentPdf);
            CopyCurrentDocumentPdfToClipboardCommand = new RelayCommand(
                CopyCurrentDocumentPdfToClipboard);
            PrintDocumentDataTextCommand = new RelayCommand(
                PrintDocumentDataText);
            PrintDocumentDataTextWithPreviewCommand = new RelayCommand(
                PrintDocumentDataTextWithPreview);
            AddLocalDatabaseCommand = new RelayCommand(
                AddLocalDatabase);
            OpenLocalDatabaseCommand = new RelayCommand(
                OpenLocalDatabase);
            MoveLocalDatabaseCommand = new RelayCommand(
                MoveLocalDatabase);
            ExportEachSelectedDocumentCommand = new RelayCommand(
                ExportEachSelectedDocument);
            CloseCommand = new RelayCommand(
                Close);
            UndoNotesCommand = new RelayCommand(
                UndoNotes);
            CutNotesCommand = new RelayCommand(
                CutNotes);
            CopyTextCommand = new RelayCommand(
                CopyText);
            PasteNotesCommand = new RelayCommand(
                PasteNotes);
            SelectAllTextCommand = new RelayCommand(
                SelectAllText);
            RestoreNotesCommand = new RelayCommand(
                RestoreNotes);
            AppendDateTimeIntoNotesCommand = new RelayCommand(
                AppendDateTimeIntoNotes);
            AppendTextFromFileIntoNotesCommand = new RelayCommand(
                AppendTextFromFileIntoNotes);
            ReplaceCurrentDocumentPdfCommand = new RelayCommand(
                ReplaceCurrentDocumentPdf);
            UpdateCurrentDocumentFlagStateCommand = new RelayCommand(
                UpdateCurrentDocumentFlagState);
            FindDocumentsCommand = new RelayCommand(
                FindDocuments);
            SelectAllDocumentsCommand = new RelayCommand(
                SelectAllDocuments);
            SelectNoDocumentsCommand = new RelayCommand(
                SelectNoDocuments);
            SetTitleOnEachSelectedDocumentCommand = new RelayCommand(
                SetTitleOnEachSelectedDocument);
            SetAuthorOnEachSelectedDocumentCommand = new RelayCommand(
                SetAuthorOnEachSelectedDocument);
            SetSubjectOnEachSelectedDocumentCommand = new RelayCommand(
                SetSubjectOnEachSelectedDocument);
            SetCategoryOnEachSelectedDocumentCommand = new RelayCommand(
                SetCategoryOnEachSelectedDocument);
            SetTaxYearOnEachSelectedDocumentCommand = new RelayCommand(
                SetTaxYearOnEachSelectedDocument);
            SetDateTimeAddedOnEachSelectedDocumentCommand = new RelayCommand(
                SetDateTimeAddedOnEachSelectedDocument);
            DeleteEachSelectedDocumentCommand = new RelayCommand(
                DeleteEachSelectedDocument);
            SetPreviewPixelDensityCommand = new RelayCommand(
                SetPreviewPixelDensity);
            ToggleToolStripVisibleStateCommand = new RelayCommand(
                ToggleToolStripVisibleState);
            ToggleStatusStripVisibleStateCommand = new RelayCommand(
                ToggleStatusStripVisibleState);
            ShowOptionsCommand = new RelayCommand(
                ShowOptions);
            ManageUploadProfilesCommand = new RelayCommand(
                ManageUploadProfiles);
            ShowHelpCommand = new RelayCommand(
                ShowHelp);
            ShowAboutBoxCommand = new RelayCommand(
                ShowAboutBox);
            SetHeaderValueOnColumnsCommand = new RelayCommand(
                SetHeaderValueOnColumns);
            SetCheckedDocumentIdsCommand = new RelayCommand<Collection<int>>(
                SetCheckedDocumentIds);
            OpenPdfForCurrentDocumentCommand = new RelayCommand<bool>(
                OpenPdfForCurrentDocument);
            DoDragDropPdfForCurrentDocumentCommand = new RelayCommand(
                DoDragDropPdfForCurrentDocument);
            SetStateOnTextBoxEnterEventCommand = new RelayCommand<bool>(
                SetStateOnTextBoxEnterEvent);
            NotesTextChangedCommand = new RelayCommand<bool>(
                OnNotesTextChanged);
            SetStateForTextBoxSelectedTextCommand = new RelayCommand(
                SetStateForTextBoxSelectedText);
            SetStateOnTextBoxLeaveEventCommand = new RelayCommand(
                SetStateOnTextBoxLeaveEvent);
            OpenUploadRejectedFolderCommand = new RelayCommand(
                OpenUploadRejectedFolder);
            CheckForFlaggedDocumentsCommand = new AsyncRelayCommand(
                CheckForFlaggedDocuments);
            CheckForDocumentsListChangesCommand = new RelayCommand(
                CheckForDocumentsListChanges);
            UploadPdfFilesCommand = new AsyncRelayCommand(
                UploadPdfFiles);
            SetDocumentsListHasChangesCommand = new RelayCommand(
                SetDocumentsListHasChanges);
            BeforeViewClosingCommand = new RelayCommand(
                OnBeforeViewClosing);
            ViewClosingCommand = new RelayCommand(
                OnViewClosing);
        }

        /// <summary>
        /// Sets the view title text based on the application name and database full path name
        /// when <see cref="IDbSessionManager.IsLocalDatabase"/> is <see langword="true"/>.
        /// </summary>
        private void SetViewTitleText()
        {
            var appName = applicationInfo.ProductName;

            if (dbSessionManager.IsLocalDatabase)
            {
                var databaseName = localDbPathManager.GetLocalDbPath();
                ViewTitleText = $"{appName} - {databaseName}";
            }
            else
            {
                ViewTitleText = appName;
            }
        }

        /// <summary>
        /// Initializes the minimum and maximum intervals for refreshing the documents list, and
        /// sets the refresh interval to the minimum value.
        /// </summary>
        private void InitializeDocumentsListRefresh()
        {
            documentsListRefreshIntervalMin = 10000;
            documentsListRefreshIntervalMax = 60000;
            DocumentsListRefreshInterval = documentsListRefreshIntervalMin;
        }

        /// <summary>
        /// Updates the state of the <c>Paste</c> menu based on whether the <c>Notes</c> control is
        /// focused and the clipboard contains text.
        /// </summary>
        private void OnClipboardUpdate()
        {
            if (NotesFocused)
            {
                EditPasteMenuEnabled = clipboardService.ContainsText();
            }
        }

        /// <summary>
        /// Performs initialization tasks when the view is loaded, including adding a clipboard
        /// listener, checking for updates, and loading documents based on the specified
        /// <see cref="StartupAction"/>.
        /// </summary>
        /// <param name="startupAction">
        /// The <see cref="StartupAction"/> to perform.
        /// </param>
        private void OnViewLoad(StartupAction startupAction)
        {
            clipboardListener.AddListener(GetWindowHandle.Invoke());
            OnSettingsChanged?.Invoke();
            OnCheckForUpdate?.Invoke();
            OnGetViewState?.Invoke();
            SetInitialState();

            if (!startupAction.Equals(StartupAction.None))
            {
                var findDocumentsParam = new FindDocumentsParam();

                switch (startupAction)
                {
                    case StartupAction.FindFlaggedDocuments:
                        findDocumentsParam.FindFlaggedDocumentsChecked = true;
                        break;
                    case StartupAction.ShowAllDocuments:
                        findDocumentsParam.AllDocumentsChecked = true;
                        break;
                }

                FindDocumentsState.FindDocumentsParam = findDocumentsParam;
                LoadDocuments(false);
            }
        }

        /// <summary>
        /// Opens the Add PDF dialog to add a PDF file to the database.
        /// </summary>
        /// <param name="pdfPath">
        /// The optional file path of the PDF to add.
        /// </param>
        private void AddPdf(string pdfPath = null)
        {
            addPdfDialogService.ShowDialog(pdfPath);
        }

        /// <summary>
        /// Opens the PDF for each selected document, up to a maximum of 12 documents.
        /// </summary>
        private void OpenPdfForEachSelectedDocument()
        {
            if (CheckedDocumentIds.Count > 0)
            {
                var openMaximum = 12;
                var count = 0;

                foreach (int id in CheckedDocumentIds)
                {
                    count += 1;
                    
                    if (count <= openMaximum)
                    {
                        try
                        {
                            DocumentDto currentDocument;
                            var documentRepository = documentRepositoryFactory.Create();
                            currentDocument = documentRepository.GetDocument(id, null);
                            pdfFileCache.StorePdf(currentDocument.Id, currentDocument.Pdf);
                            pdfViewerService.OpenPdf(
                                currentDocument.Id,
                                OpenPdfWithDefaultApplication);
                        }
                        catch (DatabaseException ex)
                        {
                            var message = Resources.ResourceManager.GetFormattedString(
                                "DefaultDocumentException",
                                ex.Message,
                                id.ToString());
                            messageBoxService.ShowMessage(message, true);
                        }
                    }
                }

                if (count > openMaximum)
                {
                    var message = Resources.ResourceManager.GetFormattedString(
                        "OpenCheckedDocumentsMaximumReached",
                        openMaximum.ToString());
                    messageBoxService.ShowMessage(message);
                }

                OnCheckedDocumentsProcessed();
            }
            else
            {
                OpenPdfForCurrentDocument(OpenPdfWithDefaultApplication);
            }
        }

        /// <summary>
        /// Saves the notes for the current document to the database, if they have changed and
        /// are valid.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage(
            "Usage",
            "CA2245:Do not assign a property to itself",
            Justification = "Needed to trigger Notes update on the view.")]
        private void SaveNotes()
        {
            var ruleResult = notesSizeRule.Evaluate(Notes);

            if (!ruleResult.ViolationFound)
            {
                var documentRepository = documentRepositoryFactory.Create();
                var document = documentRepository.GetDocument(CurrentDocumentId, null);
                var notesInDatabase = document.Notes;
                Notes = Notes.Trim();

                if (document.Notes.Equals(PreviousNotes, StringComparison.Ordinal))
                {
                    try
                    {
                        OnLongOperationStarted?.Invoke();
                        PreviousNotes = Notes;
                        document.Notes = Notes;
                        documentRepository.UpdateDocument(document);
                        Notes = Notes;  // CA2245 suppressed.
                    }
                    catch (IndexOutOfRangeException ex)
                    {
                        var message = Resources.ResourceManager.GetFormattedString(
                            "DocumentMayHaveBeenDeletedException",
                            ex.Message);
                        messageBoxService.ShowMessage(message, true);
                    }
                    catch (DatabaseException ex)
                    {
                        PreviousNotes = Notes;
                        Notes = notesInDatabase;
                        messageBoxService.ShowMessage(ex.Message, true);
                    }
                    finally
                    {
                        OnLongOperationFinished?.Invoke();
                    }
                }
                else
                {
                    clipboardService.SetText(Notes);
                    PreviousNotes = Notes;
                    Notes = notesInDatabase;
                    messageBoxService.ShowMessage(Resources.UnableToSaveNotes, true);
                }

                SetStateForTextBoxSelectedText();
            }
            else
            {
                messageBoxService.ShowMessage(ruleResult.ViolationMessage, true);
            }
        }

        /// <summary>
        /// Saves the PDF or text of the currently focused document data type for the selected
        /// document to a file chosen by the user.
        /// </summary>
        private void PdfOrTextSaveAs()
        {
            var text = GetDocumentDataText(GetFocusedDocumentDataType());
            string filter;
            
            if (string.IsNullOrEmpty(text))
            {
                filter = Resources.PdfFilter;
            }
            else
            {
                filter = Resources.TextFilter;
            }

            var targetFilePath = fileDialogService.ShowSaveFileDialog(
                filter,
                currentDocument.Title);
            
            if (!string.IsNullOrEmpty(targetFilePath))
            {
                if (string.IsNullOrEmpty(text))
                {
                    fileSystemService.CopyFile(
                        pdfFileCache.GetPdfPath(currentDocument.Id),
                        targetFilePath,
                        true);
                }
                else
                {
                    fileSystemService.WriteText(targetFilePath, text);
                }
            }
        }

        /// <summary>
        /// Bursts the PDF of the current document into separate files, using
        /// <see cref="IPdfSplitterService"/>.
        /// </summary>
        /// <returns>
        /// A task representing the asynchronous operation.
        /// </returns>
        private async Task BurstCurrentDocumentPdf()
        {
            var selectedPath = folderBrowserDialogService.ShowDialog(Resources.SelectBurstFolder);

            if (selectedPath.Length > 0)
            {
                var pdfPath = pdfFileCache.GetPdfPath(CurrentDocumentId);
            
                try
                {
                    await Task.Run(() => pdfSplitterService.SplitPdf(
                        pdfPath,
                        selectedPath)).ConfigureAwait(true);
                }
                catch (UnauthorizedAccessException ex)
                {
                    messageBoxService.ShowMessage(ex.Message, true);
                }
            }
        }

        /// <summary>
        /// Extracts all attachments of the specified <see cref="PdfAttachmentType"/> from the
        /// PDF of the current document.
        /// </summary>
        /// <param name="attachedFilesType">
        /// The <see cref="PdfAttachmentType"/> of the attachment in the PDF to extract.
        /// </param>
        private async Task ExtractAllAttachedFromCurrentDocumentPdf(
            PdfAttachmentType pdfAttachmentType)
        {
            string resource = null;

            switch (pdfAttachmentType)
            {
                case PdfAttachmentType.Attachment:
                    resource = Resources.ExtractAttachments;
                    break;
                case PdfAttachmentType.EmbeddedFile:
                    resource = Resources.ExtractEmbeddedFiles;
                    break;
            }

            try
            {
                var pdfPath = pdfFileCache.GetPdfPath(CurrentDocumentId);

                switch (messageBoxService.ShowQuestion(resource, true))
                {
                    case QuestionResult.Yes:
                        var zipPath = fileDialogService.ShowSaveFileDialog(
                            Resources.ZipFilter,
                            currentDocument.Title);

                        if (!string.IsNullOrEmpty(zipPath))
                        {
                            await Task.Run(() => pdfAttachmentService.ExtractAllToZip(
                                pdfPath,
                                pdfAttachmentType,
                                zipPath)).ConfigureAwait(true);
                        }
                        
                        break;
                    case QuestionResult.No:
                        var selectedPath = folderBrowserDialogService.ShowDialog(
                            Resources.SelectExtractFolder);
                        
                        if (selectedPath.Length > 0)
                        {
                            await Task.Run(() => pdfAttachmentService.ExtractAllToFolder(
                                pdfPath,
                                pdfAttachmentType,
                                selectedPath)).ConfigureAwait(true);
                        }

                        break;
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                messageBoxService.ShowMessage(ex.Message, true);
            }
        }

        /// <summary>
        /// Copies the PDF file of the current document to the clipboard.
        /// </summary>
        private void CopyCurrentDocumentPdfToClipboard()
        {
            var pdfPath = pdfFileCache.GetPdfPath(CurrentDocumentId);
            clipboardService.CopyFile(pdfPath);
        }

        /// <summary>
        /// Prepares the text from the currently focused document data type and sends it to the
        /// selected printer.
        /// </summary>
        private void PrintDocumentDataText()
        {
            textPrintingService.PrintText(GetDocumentDataText(GetFocusedDocumentDataType()));
        }

        /// <summary>
        /// Prepares the text from the currently focused document data type and shows a
        /// print preview dialog using <see cref="ITextPrintingService"/>.
        /// </summary>
        private void PrintDocumentDataTextWithPreview()
        {
            textPrintingService.ShowPrintPreview(
                GetDocumentDataText(GetFocusedDocumentDataType()));
        }

        /// <summary>
        /// Adds a new local database using <see cref="ILocalDbPathManager"/> that was specified
        /// by the user.
        /// </summary>
        private void AddLocalDatabase()
        {
            var targetFilePath = fileDialogService.ShowSaveFileDialog(
                Resources.SqliteFilter,
                $"{applicationInfo.ProductName}-New.sqlite");

            if (targetFilePath != null)
            {
                try
                {
                    OnLongOperationStarted?.Invoke();
                    WaitForUploadToFinish();
                    localDbPathManager.SetLocalDbPath(targetFilePath);
                }
                catch (Exception ex) when (ex is DatabaseException || ex is FileSystemException)
                {
                    messageBoxService.ShowMessage(ex.Message, true);
                }
                finally
                {
                    OnLongOperationFinished?.Invoke();
                }
            }
        }

        /// <summary>
        /// Opens an existing local database using <see cref="ILocalDbPathManager"/> that was
        /// selected by the user.
        /// </summary>
        private void OpenLocalDatabase()
        {
            var selectedFilePath = fileDialogService.ShowOpenFileDialog(Resources.SqliteFilter);

            if (!string.IsNullOrEmpty(selectedFilePath))
            {
                try
                {
                    OnLongOperationStarted?.Invoke();
                    WaitForUploadToFinish();
                    localDbPathManager.SetLocalDbPath(selectedFilePath);
                }
                catch (Exception ex) when (ex is DatabaseException || ex is FileSystemException)
                {
                    messageBoxService.ShowMessage(ex.Message, true);
                }
                finally
                {
                    OnLongOperationFinished?.Invoke();
                }
            }
        }

        /// <summary>
        /// Moves the local database to a folder chosen by the user, using the
        /// <see cref="ILocalDbPathManager"/>.
        /// </summary>
        private void MoveLocalDatabase()
        {
            var selectedFolderPath = folderBrowserDialogService.ShowDialog(
                Resources.SelectDatabaseDestFolder);

            if (selectedFolderPath.Length > 0)
            {
                try
                {
                    OnLongOperationStarted?.Invoke();
                    WaitForUploadToFinish();
                    var targetDbPath = fileNameSanitizer.CombinePath(
                        selectedFolderPath,
                        fileNameSanitizer.GetFileName(
                            localDbPathManager.GetLocalDbPath()));
                    localDbPathManager.SetLocalDbPath(targetDbPath, true);
                }
                catch (Exception ex) when (ex is DatabaseException || ex is FileSystemException)
                {
                    messageBoxService.ShowMessage(ex.Message, true);
                }
                finally
                {
                    OnLongOperationFinished?.Invoke();
                }
            }
        }

        /// <summary>
        /// Exports each selected document to a folder chosen by the user, creating a subfolder
        /// with the current date and time.
        /// </summary>
        private void ExportEachSelectedDocument()
        {
            var selectedPath = folderBrowserDialogService.ShowDialog(Resources.SelectExportFolder);

            if (selectedPath.Length > 0)
            {
                selectedPath = fileNameSanitizer.CombinePath(
                    selectedPath,
                    string.Concat(
                        applicationInfo.ProductName,
                        "-",
                        Resources.Export,
                        "_",
                        dateTimeProvider.Now.ToString("yyyy-MM-dd_HH.mm",
                            CultureInfo.CurrentCulture)));
                fileSystemService.CreateDirectory(selectedPath);
                ProcessEachCheckedDocument(CheckedDocumentAction.Export, selectedPath);
            }
        }

        /// <summary>
        /// Closes the view using the <see cref="OnCloseView"/> action.
        /// </summary>
        private void Close() => OnCloseView?.Invoke();

        /// <summary>
        /// Undoes the last action in the currently focused text box, using the
        /// <see cref="OnUndoNotes"/> action.
        /// </summary>
        private void UndoNotes() => OnUndoNotes?.Invoke();

        /// <summary>
        /// Cuts the selected text from the currently focused text box into the clipboard, using
        /// the <see cref="OnCutNotes"/> action.
        /// </summary>
        private void CutNotes() => OnCutNotes?.Invoke();

        /// <summary>
        /// Copies the selected text from the currently focused text box into the clipboard, using
        /// the <see cref="OnCopyText"/> action.
        /// </summary>
        private void CopyText() => OnCopyText?.Invoke();

        /// <summary>
        /// Pastes the text from the clipboard into the <c>Notes</c> for the current document,
        /// using the <see cref="OnPasteNotes"/> action.
        /// </summary>
        private void PasteNotes() => OnPasteNotes?.Invoke();

        /// <summary>
        /// Selects all text in the currently focused text box, using the
        /// <see cref="OnSelectAllText"/> action.
        /// </summary>
        private void SelectAllText() => OnSelectAllText?.Invoke();

        /// <summary>
        /// Restores the <c>Notes</c> for the current document to the previous value, which is
        /// stored in the <see cref="PreviousNotes"/> property.
        /// </summary>
        private void RestoreNotes()
        {
            var originalNotes = PreviousNotes;
            PreviousNotes = originalNotes;
            Notes = PreviousNotes;
        }

        /// <summary>
        /// Appends the current date and time, along with the user name, into the <c>Notes</c> for
        /// the current document.
        /// </summary>
        private void AppendDateTimeIntoNotes()
        {
            string notes = null;
            var newLine = Environment.NewLine;
            OnScrollToEndOfNotesText?.Invoke();

            if (Notes.Length > 0)
            {
                notes = string.Concat(Notes, newLine, newLine);
            }

            Notes = string.Concat(
                notes,
                "--- ",
                dateTimeProvider.Now,
                " (",
                dbSessionManager.UserName,
                ") ---",
                newLine);
            OnScrollToEndOfNotesText?.Invoke();
        }

        /// <summary>
        /// Appends the text from the selected file into the <c>Notes</c> for the current document.
        /// </summary>
        private void AppendTextFromFileIntoNotes()
        {
            var textFilePath = fileDialogService.ShowOpenFileDialog(Resources.TextFilter);

            if (textFilePath.Length > 0)
            {
                OnScrollToEndOfNotesText?.Invoke();
                Notes = fileSystemService.AppendTextFile(textFilePath, Notes);

                if (messageBoxService.ShowQuestion(
                    Resources.ResourceManager.GetFormattedString(
                        "DeleteToRecycleBin",
                        textFilePath)
                    ) == QuestionResult.Yes)
                {
                    fileSystemService.DeleteToRecycleBin(textFilePath);
                }

                OnScrollToEndOfNotesText?.Invoke();
            }
        }

        /// <summary>
        /// Shows the Add PDF dialog to replace the PDF for the current document, using an
        /// <see cref="IDialogService"/>.
        /// </summary>
        private void ReplaceCurrentDocumentPdf()
        {
            var documentRepository = documentRepositoryFactory.Create();

            try
            {
                var documentDto = documentRepository.GetDocument(CurrentDocumentId, null);
                addPdfDialogService.ShowDialog(null, documentDto);
            }
            catch (DatabaseException ex)
            {
                messageBoxService.ShowMessage(ex.Message, true);
                return;
            }
        }

        /// <summary>
        /// Updates the flag state of the current document in the database.
        /// </summary>
        private void UpdateCurrentDocumentFlagState()
        {
            var documentRepository = documentRepositoryFactory.Create();
            var document = documentRepository.GetDocument(CurrentDocumentId, null);
            document.Flag = Convert.ToInt32(!EditFlagDocumentMenuChecked);

            try
            {
                OnLongOperationStarted?.Invoke();
                documentRepository.UpdateDocument(document);
            }
            catch (IndexOutOfRangeException ex)
            {
                var message = Resources.ResourceManager.GetFormattedString(
                    "DocumentMayHaveBeenDeletedException",
                    ex.Message);
                messageBoxService.ShowMessage(message, true);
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
        /// Shows the Find Documents dialog using the <see cref="OnFindDocuments"/> action.
        /// </summary>
        private void FindDocuments() => OnFindDocuments?.Invoke();

        /// <summary>
        /// Sets the checked state of all documents in the list to checked.        /// 
        /// </summary>
        private void SelectAllDocuments()
        {
            OnLongOperationStarted?.Invoke();
            OnSelectAllDocuments?.Invoke(true);
            OnLongOperationFinished?.Invoke();
        }

        /// <summary>
        /// Sets the checked state of all documents in the list to unchecked.
        /// </summary>
        private void SelectNoDocuments()
        {
            OnLongOperationStarted?.Invoke();
            OnSelectAllDocuments?.Invoke(false);
            OnLongOperationFinished?.Invoke();
        }

        /// <summary>
        /// Sets the title for each selected document, using a dialog to get the new value from
        /// the user.
        /// </summary>
        private void SetTitleOnEachSelectedDocument()
        {
            var value = setTitleDialogService.ShowDialog();

            if (value != null)
            {
                ProcessEachCheckedDocument(CheckedDocumentAction.SetTitle, value);
            }
        }

        /// <summary>
        /// Sets the author for each selected document, using a dialog to get the new value from
        /// the user.
        /// </summary>
        private void SetAuthorOnEachSelectedDocument()
        {
            var value = setAuthorDialogService.ShowDialog();

            if (value != null)
            {
                ProcessEachCheckedDocument(CheckedDocumentAction.SetAuthor, value);
            }
        }

        /// <summary>
        /// Sets the subject for each selected document, using a dialog to get the new value from
        /// the user.
        /// </summary>
        private void SetSubjectOnEachSelectedDocument()
        {
            var value = setSubjectDialogService.ShowDialog();

            if (value != null)
            {
                ProcessEachCheckedDocument(CheckedDocumentAction.SetSubject, value);
            }
        }

        /// <summary>
        /// Sets the category for each selected document, using a dialog to get the new value from
        /// the user.
        /// </summary>
        private void SetCategoryOnEachSelectedDocument()
        {
            var value = setCategoryDialogService.ShowDialog();

            if (value != null)
            {
                ProcessEachCheckedDocument(CheckedDocumentAction.SetCategory, value);
            }
        }

        /// <summary>
        /// Sets the tax year for each selected document, using a dialog to get the new value from
        /// the user.
        /// </summary>
        private void SetTaxYearOnEachSelectedDocument()
        {
            var value = setTaxYearDialogService.ShowDialog();
            
            if (value != null)
            {
                ProcessEachCheckedDocument(CheckedDocumentAction.SetTaxYear, value);
            }
        }

        /// <summary>
        /// Sets the date and time added for each selected document, using a dialog to get the
        /// new value from the user.
        /// </summary>
        private void SetDateTimeAddedOnEachSelectedDocument()
        {
            var value = setDateTimeAddedDialogService.ShowDialog();

            if (value != null)
            {
                ProcessEachCheckedDocument(CheckedDocumentAction.SetDateTimeAdded, value);
            }
        }

        /// <summary>
        /// Deletes each selected document after confirming the action with the user, and
        /// optionally compacts the local database if <see cref="IDbSessionManager.DbProvider"/>
        /// is <see cref="DbProviderType.Sqlite"/> and the corresponding setting is enabled.
        /// </summary>
        private void DeleteEachSelectedDocument()
        {
            if (messageBoxService.ShowQuestion(
                Resources.DeleteSelectedDocuments) == QuestionResult.Yes)
            {
                ProcessEachCheckedDocument(CheckedDocumentAction.Delete, null);

                if (dbSessionManager.DbProvider == DbProviderType.Sqlite
                    && CompactLocalDatabaseAfterDelete)
                {
                    try
                    {
                        localDbMaintenanceService.CompactDatabase();
                    }
                    catch (DatabaseException ex)
                    {
                        messageBoxService.ShowMessage(ex.Message, true);
                    }
                }
            }
        }

        /// <summary>
        /// Shows a dialog to set the preview pixel density using an <see cref="IDialogService"/>,
        /// updates the settings, and refreshes the preview image for the current document.
        /// </summary>
        private void SetPreviewPixelDensity()
        {
            setPreviewPixelDensityDialogService.ShowDialog();
            OnSettingsChanged?.Invoke();
            SetPreviewImageForCurrentDocument();
        }

        /// <summary>
        /// Toggles the visibility state of the tool strip in the UI.
        /// </summary>
        private void ToggleToolStripVisibleState() => ToolStripVisible = !ToolStripVisible;

        /// <summary>
        /// Toggles the visibility state of the status strip in the UI.
        /// </summary>
        private void ToggleStatusStripVisibleState() => StatusStripVisible = !StatusStripVisible;

        /// <summary>
        /// Shows the Options dialog using an <see cref="IDialogService"/> and updates the
        /// column headers.
        /// </summary>
        private void ShowOptions()
        {
            optionsDialogService.ShowDialog();
            SetHeaderValueOnColumns();
            OnSettingsChanged?.Invoke();
        }

        /// <summary>
        /// Shows the Upload Profiles dialog using the <see cref="OnManageUploadProfiles"/> action.
        /// </summary>
        private void ManageUploadProfiles() => OnManageUploadProfiles?.Invoke();

        /// <summary>
        /// Shows the help dialog using the <see cref="OnShowHelp"/> action.
        /// </summary>
        private void ShowHelp() => OnShowHelp?.Invoke();

        /// <summary>
        /// Shows the about box dialog using an <see cref="IDialogService"/>.
        /// </summary>
        private void ShowAboutBox() => aboutBoxDialogService.ShowDialog();

        /// <summary>
        /// Sets the header values for the columns in the documents data grid view, using localized
        /// resources and aliases for specific fields.
        /// </summary>
        private void SetHeaderValueOnColumns()
        {
            IdColumnHeaderValue = Resources.ID;
            TitleColumnHeaderValue = Resources.Title;
            AuthorColumnHeaderValue = aliasService.GetAlias("Author");
            SubjectColumnHeaderValue = aliasService.GetAlias("Subject");
            CategoryColumnHeaderValue = aliasService.GetAlias("Category");
            TaxYearColumnHeaderValue = aliasService.GetAlias("Tax Year");
            AddedColumnHeaderValue = Resources.Added;
        }

        /// <summary>
        /// Sets a collection of checked document ID's in the <see cref="CheckedDocumentIds"/>
        /// property and sets the state on applicable menu data bound properties.
        /// </summary>
        /// <param name="ids">
        /// The collection of checked document ID's to set in <see cref="CheckedDocumentIds"/>.
        /// </param>
        private void SetCheckedDocumentIds(Collection<int> ids)
        {
            if (ids is null)
            {
                throw new ArgumentNullException(nameof(ids));
            }

            bool enabled = false;
            CheckedDocumentIds.Clear();

            if (ids.Count > 0)
            {
                enabled = true;

                foreach (int id in ids)
                {
                    CheckedDocumentIds.Add(id);
                }
            }

            DocumentsSetTitleMenuEnabled = enabled;
            DocumentsSetAuthorMenuEnabled = enabled;
            DocumentsSetSubjectMenuEnabled = enabled;
            DocumentsSetCategoryMenuEnabled = enabled;
            DocumentsSetTaxYearMenuEnabled = enabled;
            DocumentsSetDateTimeAddedMenuEnabled = enabled;
            DocumentsDeleteMenuEnabled = enabled;
            FileExportMenuEnabled = enabled;

            if (CheckedDocumentIds.Contains(CurrentDocumentId))
            {
                EditReplacePdfMenuEnabled = false;
                EditFlagDocumentMenuEnabled = false;
            }
            else if (CurrentDocumentId > 0)
            {
                EditReplacePdfMenuEnabled = true;
                EditFlagDocumentMenuEnabled = true;
            }
        }

        /// <summary>
        /// Opens the PDF for the selected document.
        /// </summary>
        /// <param name="openPdfWithDefaultApplication">
        /// <see langword"true"/> or <see langword"false"/> to open the PDF with
        /// default application.
        /// </param>
        private void OpenPdfForCurrentDocument(bool openPdfWithDefaultApplication) =>
            pdfViewerService.OpenPdf(CurrentDocumentId, openPdfWithDefaultApplication);

        /// <summary>
        /// Performs a drag-and-drop operation for the PDF of the selected document, invoking the
        /// <see cref="OnPdfDoDragDrop"/> action with the PDF path from the cache.
        /// </summary>
        private void DoDragDropPdfForCurrentDocument()
        {
            OnPdfDoDragDrop?.Invoke(pdfFileCache.GetPdfPath(CurrentDocumentId));
        }

        /// <summary>
        /// Sets the state of the view on a <c>TextBox</c> <c>Enter</c> event.
        /// </summary>
        /// <param name="canUndo">
        /// <see langword"true"/> or <see langword"false"/> if the user can undo the
        /// previous operation.
        /// </param>
        private void SetStateOnTextBoxEnterEvent(bool canUndo)
        {
            var focusedDocumentDataType = GetFocusedDocumentDataType();
            var documentData = GetDocumentDataText(focusedDocumentDataType);
            var printable = false;

            if (focusedDocumentDataType != DocumentDataType.Keywords)
            {
                if (documentData.Length > 0)
                {
                    printable = true;
                }
            }

            FilePrintMenuEnabled = printable;
            FilePrintPreviewMenuEnabled = printable;
            EditUndoMenuEnabled = false;
            EditCutMenuEnabled = false;
            EditCopyMenuEnabled = false;

            if (documentData.Length > 0)
            {
                EditSelectAllMenuEnabled = true;
            }
            else
            {
                EditSelectAllMenuEnabled = false;
            }

            NotesReadOnly = true;

            if (focusedDocumentDataType.Equals(DocumentDataType.Notes) && !NotesReadOnly)
            {
                EditAppendDateTimeMenuEnabled = true;
                EditAppendTextMenuEnabled = true;
                EditPasteMenuEnabled = clipboardService.ContainsText();
                SetStateForNotesChanged(NotesChanged, canUndo);
            }
            else
            {
                EditAppendDateTimeMenuEnabled = false;
                EditAppendTextMenuEnabled = false;
            }
        }

        /// <summary>
        /// Sets the state of the view when the <c>Notes</c> <c>TextBox</c> text has changed.
        /// </summary>
        /// <param name="canUndo">
        /// <see langword"true"/> or <see langword"false"/> if the user can undo the
        /// previous operation.
        /// </param>
        private void OnNotesTextChanged(bool canUndo)
        {
            NotesChanged = Notes != PreviousNotes;
            var documentsEnabled = false;

            if (!NotesChanged)
            {
                documentsEnabled = true;

                if (CheckedDocumentIds.Count > 0)
                {
                    DocumentsSetTitleMenuEnabled = true;
                    DocumentsSetAuthorMenuEnabled = true;
                    DocumentsSetSubjectMenuEnabled = true;
                    DocumentsSetCategoryMenuEnabled = true;
                    DocumentsSetTaxYearMenuEnabled = true;
                    DocumentsSetDateTimeAddedMenuEnabled = true;
                    DocumentsDeleteMenuEnabled = true;
                    FileExportMenuEnabled = true;
                }
            }

            // The "if" checks are needed to prevent user from having to check / uncheck checkbox
            // in DocumentsDataGridView when Notes length > 0.

            if (NotesFocused)
            {
                DocumentsEnabled = documentsEnabled;
            }

            if (CurrentDocumentId > 0)
            {
                SetStateForNotesChanged(NotesChanged, canUndo);
            }
        }

        /// <summary>
        /// Sets the state of the view when text is selected in a <c>TextBox</c>.
        /// </summary>
        private void SetStateForTextBoxSelectedText()
        {
            var focusedDocumentDataType = GetFocusedDocumentDataType();
            var documentData = GetDocumentDataText(focusedDocumentDataType);
            var selectedDocumentData = GetDocumentDataSelectedText(focusedDocumentDataType);
            var readOnly = !focusedDocumentDataType.Equals(
                DocumentDataType.Notes) || NotesReadOnly;

            if (!string.IsNullOrEmpty(selectedDocumentData))
            {
                EditCutMenuEnabled = !readOnly;
                EditCopyMenuEnabled = true;
            }
            else
            {
                EditCutMenuEnabled = false;
                EditCopyMenuEnabled = false;
            }

            if (!string.IsNullOrEmpty(documentData))
            {
                EditSelectAllMenuEnabled = !documentData.Length.Equals(
                    selectedDocumentData.Length);
            }
            else
            {
                EditSelectAllMenuEnabled = false;
            }
        }

        /// <summary>
        /// Sets the state of the view on a <c>TextBox</c> <c>Leave</c> event.
        /// </summary>
        private void SetStateOnTextBoxLeaveEvent()
        {
            FilePrintMenuEnabled = false;
            FilePrintPreviewMenuEnabled = false;
            EditUndoMenuEnabled = false;
            EditCutMenuEnabled = false;
            EditCopyMenuEnabled = false;
            EditPasteMenuEnabled = false;
            EditSelectAllMenuEnabled = false;
            EditRestoreMenuEnabled = false;
            EditAppendDateTimeMenuEnabled = false;
            EditAppendTextMenuEnabled = false;
        }

        /// <summary>
        /// Opens the upload rejected folder in the file explorer.
        /// </summary>
        private void OpenUploadRejectedFolder()
        {
            applicationFolderExplorer.ExploreFolder(ApplicationFolder.UploadRejected);
        }

        /// <summary>
        /// Checks for flagged documents in the database and updates the visibility
        /// of the flag image in the UI accordingly, while managing UI state and invoking
        /// corresponding events.
        /// </summary>
        /// <returns>
        /// A <see cref="Task"/> representing the asynchronous operation.
        /// </returns>
        private async Task CheckForFlaggedDocuments()
        {
            if (!ViewMinimized)
            {
                OnCheckForFlaggedDocumentsStarted?.Invoke();
                
                try
                {
                    int count;
                    var documentRepository = documentRepositoryFactory.Create();
                    count = await Task.Run(() => documentRepository
                        .GetFlaggedDocuments()
                        .Count())
                        .ConfigureAwait(true);
                    FlagImageVisible = count > 0;
                }
                catch (DatabaseException ex)
                {
                    if (!ShouldSuppressError())
                    {
                        messageBoxService.ShowMessage(ex.Message, true);
                    }
                }

                OnCheckForFlaggedDocumentsFinished?.Invoke();
            }
        }

        /// <summary>
        /// Checks for changes in the documents list and reloads the documents if necessary, while
        /// managing UI state and invoking corresponding events.
        /// </summary>
        private void CheckForDocumentsListChanges()
        {
            if (DocumentsEnabled &&
                CheckedDocumentIds.Count.Equals(0) &&
                !ViewMinimized &&
                documentListStateTracker.HasChanges)
            {
                OnCheckForDocumentsListChangesStarted?.Invoke();
                LoadDocuments(true);
                documentListStateTracker.HasChanges = false;
                OnCheckForDocumentsListChangesFinished?.Invoke();
            }
        }

        /// <summary>
        /// Uploads PDF files from the upload folder to the database, handling UI state changes and
        /// exceptions during the process.
        /// </summary>
        /// <returns>
        /// A <see cref="Task"/> representing the asynchronous operation.
        /// </returns>
        private async Task UploadPdfFiles()
        {
            OnUploadPdfFilesStarted?.Invoke();
            await Task.Run(uploadFolderMaintenanceService.PerformMaintenance).ConfigureAwait(true);

            if (pdfUploadQueryService.HasPendingUploads())
            {
                try
                {
                    if (applicationPolicyService.GetPolicyValue(
                        ApplicationPolicy.BlockUIDuringUpload))
                    {
                        OnBlockingUploadStarted?.Invoke();
                    }
                    else
                    {
                        UploadProgressBarVisible = true;
                    }

                    await Task.Run(pdfUploadService.Upload).ConfigureAwait(true);
                }
                catch (Exception ex) when (ex is ArgumentException || ex is DatabaseException)
                {
                    messageBoxService.ShowMessage(ex.Message, true);
                }
                finally
                {
                    if (applicationPolicyService.GetPolicyValue(
                        ApplicationPolicy.BlockUIDuringUpload))
                    {
                        OnBlockingUploadFinished?.Invoke();
                    }
                    else
                    {
                        UploadProgressBarVisible = false;
                    }
                }
            }

            UploadRejectedImageVisible = pdfUploadQueryService.HasRejectedUploads();
            OnUploadPdfFilesFinished?.Invoke();
        }

        /// <summary>
        /// Sets the <see cref="IDocumentListStateTracker.HasChanges"/> property to
        /// <see langword="true"/> if <see cref="IDbSessionManager.IsLocalDatabase"/> is
        /// <see langword="false"/>, and invokes the corresponding events to indicate the
        /// start and finish of this operation.
        /// </summary>
        private void SetDocumentsListHasChanges()
        {
            if (!dbSessionManager.IsLocalDatabase)
            {
                OnSetDocumentsListHasChangesStarted?.Invoke();
                documentListStateTracker.HasChanges = true;
                OnSetDocumentsListHasChangesFinished?.Invoke();
            }
        }

        /// <summary>
        /// Prompts the user to save or restore notes if they have changed before closing the view.
        /// </summary>
        private void OnBeforeViewClosing()
        {
            if (NotesChanged)
            {
                var choice = messageBoxService.ShowQuestion(Resources.NotesModified, true);

                switch (choice)
                {
                    case QuestionResult.Yes:
                        SaveNotes();
                        CancelViewClosing = false;
                        break;
                    case QuestionResult.No:
                        RestoreNotes();
                        CancelViewClosing = false;
                        break;
                    default:
                        CancelViewClosing = true;
                        break;
                }
            }
        }

        /// <summary>
        /// Handles view closure by ensuring uploads complete, removing the clipboard listener, and
        /// updating the view state.
        /// </summary>
        private void OnViewClosing()
        {
            WaitForUploadToFinish();
            clipboardListener.RemoveListener(GetWindowHandle.Invoke());
            OnSetViewState?.Invoke();
        }

        /// <summary>
        /// Sets the initial state of the view model properties, including menu and
        /// tool bar items, document data, and visibility of certain UI elements.
        /// </summary>
        private void SetInitialState()
        {
            FileAddMenuEnabled = true;
            FileOpenMenuEnabled = false;
            FileSaveMenuEnabled = false;
            FileSaveAsMenuEnabled = false;
            FileBurstMenuEnabled = false;
            FileExtractMenuEnabled = false;
            FileExtractAllAttachmentsMenuEnabled = false;
            FileExtractAllEmbeddedFilesMenuEnabled = false;
            FileCopyPdfToClipboardEnabled = false;
            FilePrintMenuEnabled = false;
            FilePrintPreviewMenuEnabled = false;
            FileExportMenuEnabled = false;
            EditUndoMenuEnabled = false;
            EditCutMenuEnabled = false;
            EditCopyMenuEnabled = false;
            EditPasteMenuEnabled = false;
            EditSelectAllMenuEnabled = false;
            EditRestoreMenuEnabled = false;
            EditAppendDateTimeMenuEnabled = false;
            EditAppendTextMenuEnabled = false;
            EditReplacePdfMenuEnabled = false;
            EditFlagDocumentMenuEnabled = false;
            DocumentsSelectMenuEnabled = false;
            DocumentsSetTitleMenuEnabled = false;
            DocumentsSetAuthorMenuEnabled = false;
            DocumentsSetSubjectMenuEnabled = false;
            DocumentsSetCategoryMenuEnabled = false;
            DocumentsSetTaxYearMenuEnabled = false;
            DocumentsSetDateTimeAddedMenuEnabled = false;
            DocumentsDeleteMenuEnabled = false;
            ViewSetPreviewPixelDensityMenuEnabled = false;
            ToolsUploadProfilesMenuEnabled = true;
            DocumentsEnabled = true;
            FileDatabaseMenuVisible = dbSessionManager.IsLocalDatabase;
            var documentRepository = documentRepositoryFactory.Create();
            SearchTermSnippetsVisible = documentRepository.HasSearchTermSnippets;
        }

        /// <summary>
        /// Checks if the user has insert permission and returns the value of the parameter
        /// if <see langword"true"/>, otherwise returns <see langword"false"/>.
        /// </summary>
        /// <param name="value">
        /// The value to return if the user has insert permission.
        /// </param>
        /// <returns>
        /// <see langword"true"/> if the user has insert permission, otherwise
        /// <see langword"false"/>.
        /// </returns>
        private bool CheckInsertGranted(bool value)
        {
            if (dbSessionManager.InsertGranted)
            {
                return value;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Checks if the user has update permission and returns the value of the parameter
        /// if <see langword"true"/>, otherwise returns <see langword"false"/>.
        /// </summary>
        /// <param name="value">
        /// The value to return if the user has update permission.
        /// </param>
        /// <returns>
        /// <see langword"true"/> if the user has update permission, otherwise
        /// <see langword"false"/>.
        /// </returns>
        private bool CheckUpdateGranted(bool value)
        {
            if (dbSessionManager.UpdateGranted)
            {
                return value;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Checks if the user has delete permission and returns the value of the parameter
        /// if <see langword"true"/>, otherwise returns <see langword"false"/>.
        /// </summary>
        /// <param name="value">
        /// The value to return if the user has delete permission.
        /// </param>
        /// <returns>
        /// <see langword"true"/> if the user has delete permission, otherwise
        /// <see langword"false"/>.
        /// </returns>
        private bool CheckDeleteGranted(bool value)
        {
            if (dbSessionManager.DeleteGranted)
            {
                return value;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Handles changes to the current document selection by loading document details, 
        /// caching its PDF file, updating UI state properties, and configuring attachment options.
        /// Clears document data and disables menus if no document is selected.
        /// </summary>
        private void OnDocumentSelectionChanged()
        {
            NotesChanged = false;

            if (CurrentDocumentId > 0)
            {
                try
                {
                    OnLongOperationStarted?.Invoke();
                    var documentRepository = documentRepositoryFactory.Create();

                    if (FindDocumentsState.FindDocumentsParam.FindBySearchTermChecked)
                    {
                        currentDocument = documentRepository.GetDocument(
                            CurrentDocumentId,
                            FindDocumentsState.FindDocumentsParam.SearchTerm);
                    }
                    else
                    {
                        currentDocument = documentRepository.GetDocument(
                            CurrentDocumentId,
                            null);
                    }

                    var cachePdfTask = Task.Run(() => pdfFileCache.StorePdf(
                        currentDocument.Id,
                        currentDocument.Pdf));
                    EditFlagDocumentMenuChecked = Convert.ToBoolean(currentDocument.Flag);
                    PreviousNotes = currentDocument.Notes;  // Must be set before Notes.
                    Notes = currentDocument.Notes;
                    Keywords = currentDocument.Keywords;
                    Text = currentDocument.Text;
                    SearchTermSnippets = currentDocument.SearchTermSnippets;
                    DocumentDataEnabled = true;
                    cachePdfTask.Wait();
                    var pdfPath = pdfFileCache.GetPdfPath(currentDocument.Id);
                    FileExtractMenuEnabled = 
                        pdfAttachmentService.GetAttachmentCount(pdfPath) > 0 ||
                        pdfAttachmentService.GetEmbeddedFileCount(pdfPath) > 0;
                    FileExtractAllAttachmentsMenuEnabled = pdfAttachmentService.GetAttachmentCount(
                        pdfPath) > 0;
                    FileExtractAllEmbeddedFilesMenuEnabled =
                        pdfAttachmentService.GetEmbeddedFileCount(pdfPath) > 0;
                    SetPreviewImageForCurrentDocument();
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
            else
            {
                PreviousNotes = null;
                EditFlagDocumentMenuChecked = false;
                DocumentDataEnabled = false;
                FileExtractMenuEnabled = false;
                FileExtractAllAttachmentsMenuEnabled = false;
                FileExtractAllEmbeddedFilesMenuEnabled = false;
                Notes = null;
                Keywords = null;
                Text = null;
                SearchTermSnippets = null;
                Preview = null;
            }
        }

        /// <summary>
        /// Sets the preview image for the current document in the data-bound control.
        /// </summary>
        private void SetPreviewImageForCurrentDocument()
        {
            OnLongOperationStarted?.Invoke();
            Preview = pdfPreviewService.CreatePreviewImageAsync(
                pdfFileCache.GetPdfPath(CurrentDocumentId),
                PreviewPixelDensity).GetAwaiter().GetResult();
            OnLongOperationFinished?.Invoke();
        }

        /// <summary>
        /// Sets the menu and tool bar items state based on if <c>Notes</c> text changed and if the
        /// <c>Notes</c> text can be undone.
        /// </summary>
        /// <param name="notesChanged">
        /// <see langword="true"/> or <see langword="false"/> if <c>Notes</c> text changed.
        /// </param>
        /// <param name="canUndo">
        /// <see langword="true"/> or <see langword="false"/> if the user can <c>Undo</c> the
        /// previous operation.
        /// </param>
        private void SetStateForNotesChanged(bool notesChanged, bool canUndo)
        {
            FileSaveMenuEnabled = notesChanged;
            DocumentsSelectMenuEnabled = !notesChanged;

            if (notesChanged)
            {
                FileExportMenuEnabled = false;
                DocumentsFindMenuEnabled = false;
                DocumentsSetTitleMenuEnabled = false;
                DocumentsSetAuthorMenuEnabled = false;
                DocumentsSetSubjectMenuEnabled = false;
                DocumentsSetCategoryMenuEnabled = false;
                DocumentsSetTaxYearMenuEnabled = false;
                DocumentsSetDateTimeAddedMenuEnabled = false;
                DocumentsDeleteMenuEnabled = false;
            }
            else
            {
                DocumentsFindMenuEnabled = true;
            }
            
            EditUndoMenuEnabled = canUndo;
            EditRestoreMenuEnabled = notesChanged;
            EditFlagDocumentMenuEnabled = !notesChanged;
        }

        /// <summary>
        /// Loads the list of documents based on the properties in
        /// <see cref="FindDocumentsParam"/>.
        /// </summary>
        /// <param name="selectCurrentDocument">
        /// <see langword="true"/> or <see langword="false"/> to select the current document after
        /// getting documents.
        /// </param>
        private void LoadDocuments(bool selectCurrentDocument)
        {
            var findDocumentsParam = FindDocumentsState.FindDocumentsParam;

            if (findDocumentsParam != null)
            {
                var currentDocumentId = CurrentDocumentId;
            
                try
                {
                    OnLongOperationStarted?.Invoke();
                    DocumentsFindMenuEnabled = false;
                    RefreshingDocumentsImageVisible = true;
                    IEnumerable<DocumentListItemDto> documents =
                        Enumerable.Empty<DocumentListItemDto>();
                    var documentRepository = documentRepositoryFactory.Create();

                    if (findDocumentsParam.FindBySearchTermChecked)
                    {
                        documents = documentRepository.GetDocumentsBySearchTerm(
                            findDocumentsParam.SearchTerm);
                    }
                    else if (findDocumentsParam.FindBySelectionsChecked)
                    {
                        documents = documentRepository.GetDocumentsByCriteria(
                            findDocumentsParam.Author,
                            findDocumentsParam.Subject,
                            findDocumentsParam.Category,
                            findDocumentsParam.TaxYear);
                    }
                    else if (findDocumentsParam.FindByDateAddedChecked)
                    {
                        documents = documentRepository.GetDocumentsByDateAdded(
                            findDocumentsParam.DateAdded);
                    }
                    else if (findDocumentsParam.FindFlaggedDocumentsChecked)
                    {
                        documents = documentRepository.GetFlaggedDocuments();
                    }
                    else if (findDocumentsParam.AllDocumentsChecked)
                    {
                        documents = documentRepository.GetAllDocuments();
                    }

                    if (selectCurrentDocument &&
                        !Documents.AreEqual(documents) ||
                        !selectCurrentDocument)
                    {
                        Documents = documents;
                        DocumentsListRefreshInterval = documentsListRefreshIntervalMin;
                    }
                    else
                    {
                        DocumentsListRefreshInterval = Math.Min(
                            documentsListRefreshIntervalMax,
                            DocumentsListRefreshInterval + 10000);
                    }
                }
                catch (DatabaseException ex)
                {
                    if (!ShouldSuppressError())
                    {
                        messageBoxService.ShowMessage(ex.Message, true);
                    }
                }
                finally
                {
                    if (selectCurrentDocument)
                    {
                        bool documentExists = Documents.Any(doc => doc.Id == currentDocumentId);

                        if (documentExists)
                        {
                            CurrentDocumentId = currentDocumentId;
                        }
                    }
                    
                    RefreshingDocumentsImageVisible = false;
                    DocumentsFindMenuEnabled = true;
                    OnLongOperationFinished?.Invoke();
                }
            }
        }

        /// <summary>
        /// Processes each checked document.
        /// </summary>
        /// <param name="checkedDocumentAction">
        /// The <see cref="CheckedDocumentAction"/>.
        /// </param>
        /// <param name="value">
        /// The value to be applied to each document processeed or <see langword="null"/>
        /// (Category and Tax Year only). When performing an export, this value must be
        /// the export target directory.
        /// </param>
        private void ProcessEachCheckedDocument(
            CheckedDocumentAction checkedDocumentAction,
            string value)
        {
            OnLongOperationStarted?.Invoke();
            DocumentsEnabled = false;
            DocumentsProgressBarVisible = true;
            DocumentsProgressBarMinimum = 0;
            DocumentsProgressBarMaximum = CheckedDocumentIds.Count;
            var documentRepository = documentRepositoryFactory.Create();

            foreach (int id in CheckedDocumentIds)
            {
                var error = false;

                try
                {
                    var document = documentRepository.GetDocument(id, null);

                    switch (checkedDocumentAction)
                    {
                        case CheckedDocumentAction.SetTitle:
                            document.Title = value;
                            documentRepository.UpdateDocument(document);
                            break;
                        case CheckedDocumentAction.SetAuthor:
                            document.Author = value;
                            documentRepository.UpdateDocument(document);
                            break;
                        case CheckedDocumentAction.SetSubject:
                            document.Subject = value;
                            documentRepository.UpdateDocument(document);
                            break;
                        case CheckedDocumentAction.SetCategory:
                            document.Category = value;
                            documentRepository.UpdateDocument(document);
                            break;
                        case CheckedDocumentAction.SetTaxYear:
                            document.TaxYear = value;
                            documentRepository.UpdateDocument(document);
                            break;
                        case CheckedDocumentAction.SetDateTimeAdded:
                            document.Added = value;
                            documentRepository.UpdateDocument(document);
                            break;
                        case CheckedDocumentAction.Delete:
                            documentRepository.DeleteDocument(id);
                            pdfFileCache.DeletePdf(id);
                            break;
                        case CheckedDocumentAction.Export:
                            documentExportService.ExportDocument(id, value);
                            break;
                    }
                }
                catch (InvalidOperationException ex)
                {
                    error = true;
                    OnLongOperationFinished?.Invoke();
                    var message = Resources.ResourceManager.GetFormattedString(
                        "DocumentMayHaveBeenDeletedException",
                        ex.Message,
                        id.ToString());
                    messageBoxService.ShowMessage(message, true);
                }
                catch (IndexOutOfRangeException ex)
                {
                    error = true;
                    OnLongOperationFinished?.Invoke();
                    var message = Resources.ResourceManager.GetFormattedString(
                        "DocumentMayHaveBeenDeletedException",
                        ex.Message,
                        id.ToString());
                    messageBoxService.ShowMessage(message, true);
                }
                catch (DatabaseException ex)
                {
                    error = true;
                    OnLongOperationFinished?.Invoke();
                    var message = Resources.ResourceManager.GetFormattedString(
                        "DefaultDocumentException",
                        ex.Message,
                        id.ToString());
                    messageBoxService.ShowMessage(message, true);
                }
                finally
                {
                    if (error)
                    {
                        OnLongOperationStarted?.Invoke();
                    }

                    OnProgressBarPerformStep?.Invoke();
                }
            }

            OnCheckedDocumentsProcessed?.Invoke();
            DocumentsProgressBarVisible = false;
            DocumentsEnabled = true;
            OnLongOperationFinished?.Invoke();
        }

        /// <summary>
        /// Gets the <see cref="DocumentDataType"/> member for the data bound property of the
        /// <c>TextBox</c> with focus.
        /// </summary>
        /// <returns>
        /// The <see cref="DocumentDataType"/> member.
        /// </returns>
        private DocumentDataType GetFocusedDocumentDataType()
        {
            DocumentDataType documentDataType = DocumentDataType.None;
            
            if (NotesFocused)
            {
                documentDataType = DocumentDataType.Notes;
            }
            else if (KeywordsFocused)
            {
                documentDataType = DocumentDataType.Keywords;
            }
            else if (TextFocused)
            {
                documentDataType = DocumentDataType.Text;
            }
            else if (SearchTermSnippetsFocused)
            {
                documentDataType = DocumentDataType.SearchTermSnippets;
            }

            return documentDataType;
        }

        /// <summary>
        /// Gets the text for the <see cref="DocumentDataType"/> member.
        /// </summary>
        /// <param name="documentDataType">
        /// The <see cref="DocumentDataType"/> member.
        /// </param>
        /// <returns>
        /// The text for the <see cref="DocumentDataType"/> member.
        /// </returns>
        private string GetDocumentDataText(DocumentDataType documentDataType)
        {
            string result = null;
            
            switch (documentDataType)
            {
                case DocumentDataType.Notes:
                    result = Notes;
                    break;
                case DocumentDataType.Keywords:
                    result = Keywords;
                    break;
                case DocumentDataType.Text:
                    result = Text;
                    break;
                case DocumentDataType.SearchTermSnippets:
                    result = SearchTermSnippets;
                    break;
            }
            
            return result;
        }

        /// <summary>
        /// Gets the selected text for the <see cref="DocumentDataType"/> member.
        /// </summary>
        /// <param name="documentDataType">
        /// The <see cref="DocumentDataType"/> member.
        /// </param>
        /// <returns>
        /// The selected text for the <see cref="DocumentDataType"/> member.
        /// </returns>
        private string GetDocumentDataSelectedText(DocumentDataType documentDataType)
        {
            string result = null;

            switch (documentDataType)
            {
                case DocumentDataType.Notes:
                    result = SelectedNotes;
                    break;
                case DocumentDataType.Keywords:
                    result = SelectedKeywords;
                    break;
                case DocumentDataType.Text:
                    result = SelectedText;
                    break;
                case DocumentDataType.SearchTermSnippets:
                    result = SelectedSearchTermSnippets;
                    break;
            }

            return result;
        }

        /// <summary>
        /// Determines whether the caller should suppress an error when
        /// <see cref="IDbSessionManager.IsLocalDatabase"/> and
        /// <see cref="INetworkState.IsNetworkAvailable"/> are both <see langword="false"/>.
        /// </summary>
        /// <returns>
        /// <see langword="true"/> if the error should be suppressed, otherwise <see langword="false"/>.
        /// </returns>
        private bool ShouldSuppressError() => !dbSessionManager.IsLocalDatabase
            && !networkState.IsNetworkAvailable;

        /// <summary>
        /// Waits for the upload to finish before allowing the view to close.
        /// </summary>
        private void WaitForUploadToFinish()
        {
            while (UploadProgressBarVisible)
            {
                Thread.Sleep(5000);
            }
        }
    }
}
