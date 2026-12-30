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

using Microsoft.Extensions.DependencyInjection;
using PDFKeeper.Core.Presentation.Enums;
using PDFKeeper.Core.AppSystem.Interfaces;
using PDFKeeper.Core.Pdf.Rules;
using PDFKeeper.Infrastructure.Upload;
using PDFKeeper.Core.ViewModels;
using PDFKeeper.Infrastructure.Pdf.Caching;
using PDFKeeper.Infrastructure.Pdf.Splitter;
using PDFKeeper.Infrastructure.Pdf.TextExtraction;
using PDFKeeper.Infrastructure.AppSystem.ApplicationFolders;
using PDFKeeper.Infrastructure.Serialization;
using PDFKeeper.WinForms.Views;
using System;
using PDFKeeper.Core.Documents.Models;
using PDFKeeper.Core.Documents.Interfaces;
using PDFKeeper.Core.Documents.Rules;
using PDFKeeper.Core.Pdf.Interfaces.Caching;
using PDFKeeper.Core.Pdf.Interfaces;
using PDFKeeper.Core.Pdf.Interfaces.TextExtraction;
using PDFKeeper.Core.Pdf.Rules.Input;
using PDFKeeper.Core.Validation.Interfaces;
using PDFKeeper.Core.Documents.Enums;
using PDFKeeper.Core.Presentation.Interfaces;
using PDFKeeper.Core.Presentation.Interfaces.Dialogs;
using PDFKeeper.Core.Presentation.Interfaces.Help;
using PDFKeeper.Core.AppSystem.Interfaces.ApplicationFolders;
using PDFKeeper.Core.Serialization.Interfaces;
using PDFKeeper.Core.Upload.Interfaces;
using PDFKeeper.Infrastructure.SystemServices;
using PDFKeeper.Infrastructure.Presentation.Help;
using PDFKeeper.Infrastructure.Presentation;
using PDFKeeper.Infrastructure.Presentation.Dialogs;
using PDFKeeper.Infrastructure.Pdf;
using PDFKeeper.Core.Pdf.Interfaces.Splitter;
using PDFKeeper.Infrastructure.AppSystem;
using PDFKeeper.Core.SystemServices.Interfaces;
using PDFKeeper.Core.DataAccess.Interfaces;
using PDFKeeper.Infrastructure.DataAccess;
using PDFKeeper.Core.Documents.Trackers;
using PDFKeeper.Infrastructure.DataAccess.Sqlite;
using PDFKeeper.Core.DataAccess.Services;
using PDFKeeper.Core.Upload.Services;
using PDFKeeper.WinForms.Dialogs.Services;
using PDFKeeper.WinForms.Views.Services;

namespace PDFKeeper.WinForms.Composition
{
    /// <summary>
    /// Provides methods to build the dependency injection container used by the application.
    /// </summary>
    internal static class CompositionRoot
    {
        /// <summary>
        /// Builds and returns an <see cref="IServiceProvider"/> containing services
        /// required by the application.
        /// </summary>
        /// <returns>
        /// The <see cref="IServiceProvider"/> instance.
        /// </returns>
        internal static IServiceProvider BuildServiceProvider()
        {
            var services = new ServiceCollection();
            services.AddMemoryCache();
            AddSingletonServices(services);
            AddKeyedSingletonServices(services);
            AddTransientServices(services);
            return services.BuildServiceProvider();
        }

        /// <summary>
        /// Adds singleton services to the <see cref="IServiceCollection"/> instance.
        /// </summary>
        /// <param name="serviceCollection">
        /// The <see cref="IServiceCollection"/> instance to populate.
        /// </param>
        private static void AddSingletonServices(IServiceCollection serviceCollection)
        {
            serviceCollection.AddSingleton<IAliasService, AliasService>();
            serviceCollection.AddSingleton<IApplicationFolderCleaner, ApplicationFolderCleaner>();
            serviceCollection.AddSingleton<
                IApplicationFolderExplorer, ApplicationFolderExplorer>();
            serviceCollection.AddSingleton<IApplicationFolderManager, ApplicationFolderManager>();
            serviceCollection.AddSingleton<IApplicationInfoService, ApplicationInfoService>();
            serviceCollection.AddSingleton<IApplicationPolicyService, ApplicationPolicyService>();
            serviceCollection.AddSingleton<
                IApplicationRegistryProvider, ApplicationRegistryProvider>();
            serviceCollection.AddSingleton<IClipboardListener, ClipboardListener>();
            serviceCollection.AddSingleton<IClipboardService, ClipboardService>();
            serviceCollection.AddSingleton<IColumnDataService, ColumnDataService>();
            serviceCollection.AddSingleton<IDbSessionManager, DbSessionManager>();
            serviceCollection.AddSingleton<IDateTimeProvider, DateTimeProvider>();
            serviceCollection.AddSingleton<IDocumentExportService, DocumentExportService>();
            serviceCollection.AddSingleton<IDocumentListStateTracker, DocumentListStateTracker>();
            serviceCollection.AddSingleton<
                IDocumentRepositoryFactory, DocumentRepositoryFactory>();
            serviceCollection.AddSingleton<IExceptionHandler, ExceptionHandler>();
            serviceCollection.AddSingleton<
                IValidationRule<ExportPdfMetadataRuleInput>, ExportPdfMetadataRule>();
            serviceCollection.AddSingleton<IFileDialogService, FileDialogService>();
            serviceCollection.AddSingleton<IFileNameSanitizer, FileNameSanitizer>();
            serviceCollection.AddSingleton<IFileSystemService, FileSystemService>();
            serviceCollection.AddSingleton<
                IValidationRule<FindDocumentsParam>, FindDocumentsParamRule>();
            serviceCollection.AddSingleton<
                IFolderBrowserDialogService, FolderBrowserDialogService>();
            serviceCollection.AddSingleton<IHelpFileResolver, HelpFileResolver>();
            serviceCollection.AddSingleton<IHelpViewer, HelpViewer>();
            serviceCollection.AddSingleton<IKeyedServiceResolver, KeyedServiceResolver>();
            serviceCollection.AddSingleton<ILocalDbPathManager, SqliteDbPathManager>();
            serviceCollection.AddSingleton<
                ILocalDbMaintenanceService, SqliteDbMaintenanceService>();
            serviceCollection.AddSingleton<IMessageBoxService, MessageBoxService>();
            serviceCollection.AddSingleton<INetworkState, NetworkState>();
            serviceCollection.AddSingleton<IObjectCloner, ObjectCloner>();
            serviceCollection.AddSingleton<IOneDriveService, OneDriveService>();
            serviceCollection.AddSingleton<IPdfAnnotationService, PdfAnnotationService>();
            serviceCollection.AddSingleton<IPdfAttachmentService, PdfAttachmentService>();
            serviceCollection.AddSingleton<IPdfFileCache, PdfFileCache>();
            serviceCollection.AddSingleton<IPdfImageService, PdfImageService>();
            serviceCollection.AddSingleton<IPdfListingService, PdfListingService>();
            serviceCollection.AddSingleton<IPdfMemoryCache, PdfMemoryCache>();
            serviceCollection.AddSingleton<
                IValidationRule<PdfMetadataRuleInput>, PdfMetadataRule>();
            serviceCollection.AddSingleton<IPdfMetadataService, PdfMetadataService>();
            serviceCollection.AddSingleton<
                IPasswordDialogService, PdfOwnerPasswordDialogService>();
            serviceCollection.AddSingleton<IPdfPreviewService, PdfPreviewService>();
            serviceCollection.AddSingleton<IPdfSecurityService, PdfSecurityService>();
            serviceCollection.AddSingleton<IPdfSplitterService, PdfSplitterService>();
            serviceCollection.AddSingleton<IPdfTextExtractionService, PdfTextExtractionService>();
            serviceCollection.AddSingleton<IPdfUploadQueryService, PdfUploadQueryService>();
            serviceCollection.AddSingleton<IPdfUploadService, PdfUploadService>();
            serviceCollection.AddSingleton<IPdfUploadStagingService, PdfUploadStagingService>();
            serviceCollection.AddSingleton<IPdfViewerService, PdfViewerService>();
            serviceCollection.AddSingleton<IProcessService, ProcessService>();
            serviceCollection.AddSingleton<ISecureDataService, SecureDataService>();
            serviceCollection.AddSingleton<IServerDbAvailabilityServiceFactory,
                ServerDbAvailabilityServiceFactory>();
            serviceCollection.AddSingleton<IUploadFolderMaintenanceService,
                UploadFolderMaintenanceService>();
            serviceCollection.AddSingleton<
                IUploadFolderShortcutService, UploadFolderShortcutService>();
            serviceCollection.AddSingleton<IUploadProfileManager, UploadProfileManager>();
            serviceCollection.AddSingleton<IVirtualKeyService, VirtualKeyService>();
            serviceCollection.AddSingleton<PdfTextExtractionStrategy>();
            serviceCollection.AddSingleton<PdfOcrTextExtractionStrategy>();
        }

        /// <summary>
        /// Adds keyed singleton services to the <see cref="IServiceCollection"/> instance.
        /// </summary>
        /// <param name="serviceCollection">
        /// The <see cref="IServiceCollection"/> instance to populate.
        /// </param>
        private static void AddKeyedSingletonServices(IServiceCollection serviceCollection)
        {
            serviceCollection.AddKeyedSingleton<IDialogService, AboutBoxDialogService>(
                DialogServiceKey.AboutBox);
            serviceCollection.AddKeyedSingleton<IDialogService, AddPdfDialogService>(
                DialogServiceKey.AddPdf);
            serviceCollection.AddKeyedSingleton<IDialogService, OptionsDialogService>(
                DialogServiceKey.Options);
            serviceCollection.AddKeyedSingleton<IDialogService, SetAuthorDialogService>(
                DialogServiceKey.SetAuthor);
            serviceCollection.AddKeyedSingleton<IDialogService, SetCategoryDialogService>(
                DialogServiceKey.SetCategory);
            serviceCollection.AddKeyedSingleton<IDialogService, SetDateTimeAddedDialogService>(
                DialogServiceKey.SetDateTimeAdded);
            serviceCollection.AddKeyedSingleton<
                IDialogService,
                SetPreviewPixelDensityDialogService>(DialogServiceKey.SetPreviewPixelDensity);
            serviceCollection.AddKeyedSingleton<IDialogService, SetSubjectDialogService>(
                DialogServiceKey.SetSubject);
            serviceCollection.AddKeyedSingleton<IDialogService, SetTaxYearDialogService>(
                DialogServiceKey.SetTaxYear);
            serviceCollection.AddKeyedSingleton<IDialogService, SetTitleDialogService>(
                DialogServiceKey.SetTitle);
            serviceCollection.AddKeyedSingleton<IDialogService, UploadProfileEditorDialogService>(
                DialogServiceKey.UploadProfileEditor);
            serviceCollection.AddKeyedSingleton<IValidationRule<string>, FilenameCharacterRule>(
                StringRuleKey.Filename);
            serviceCollection.AddKeyedSingleton<IValidationRule<string>, NotesSizeRule>(
                StringRuleKey.Notes);
        }

        /// <summary>
        /// Adds transient services to the <see cref="IServiceCollection"/> instance.
        /// </summary>
        /// <param name="serviceCollection">
        /// The <see cref="IServiceCollection"/> instance to populate.
        /// </param>
        private static void AddTransientServices(IServiceCollection serviceCollection)
        {
            serviceCollection.AddTransient<AddPdfForm>();
            serviceCollection.AddTransient<AddPdfViewModel>();
            serviceCollection.AddTransient<FindDocumentsForm>();
            serviceCollection.AddTransient<FindDocumentsViewModel>();
            serviceCollection.AddTransient<LoginForm>();
            serviceCollection.AddTransient<LoginViewModel>();
            serviceCollection.AddTransient<MainForm>();
            serviceCollection.AddTransient<MainViewModel>();
            serviceCollection.AddTransient<UploadProfilesForm>();
            serviceCollection.AddTransient<UploadProfilesViewModel>();
            serviceCollection.AddTransient<ITextPrintingService, TextPrintingService>();
        }
    }
}
