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
using System;
using System.Collections.Generic;
using System.Linq;
using PDFKeeper.Core.AppSystem.Enums;
using PDFKeeper.Core.Presentation.Interfaces.Dialogs;
using PDFKeeper.Core.AppSystem.Interfaces.ApplicationFolders;
using PDFKeeper.Core.Upload.Interfaces;
using PDFKeeper.Core.Common.Extensions;
using PDFKeeper.Core.SystemServices.Interfaces;
using PDFKeeper.Core.ViewModels.Base;

namespace PDFKeeper.Core.ViewModels
{
    /// <summary>
    /// Represents the view model for managing upload profiles.
    /// </summary>
    [CLSCompliant(false)]
    public sealed class UploadProfilesViewModel : ViewModelBase
    {
        private readonly IApplicationFolderManager applicationFolderManager;
        private readonly IMessageBoxService messageBoxService;
        private readonly IDialogService uploadProfileEditorDialogService;
        private readonly IUploadProfileManager uploadProfileManager;
        private IEnumerable<string> uploadProfileNames;
        private bool editEnabled;
        private bool deleteEnabled;

        /// <summary>
        /// Initializes a new instance of the <see cref="UploadProfilesViewModel"/> class.
        /// </summary>
        /// <param name="applicationFolderManager">
        /// The <see cref="IApplicationFolderManager"/> instance.
        /// </param>
        /// <param name="keyedServiceResolver">
        /// The <see cref="IKeyedServiceResolver"/> instance.
        /// </param>
        /// <param name="messageBoxService">
        /// The <see cref="IMessageBoxService"/> instance.
        /// </param>
        /// <param name="uploadProfileManager">
        /// The <see cref="IUploadProfileManager"/> instance.
        /// </param>
        public UploadProfilesViewModel(
            IApplicationFolderManager applicationFolderManager,
            IKeyedServiceResolver keyedServiceResolver,
            IMessageBoxService messageBoxService,
            IUploadProfileManager uploadProfileManager)
        {
            if (keyedServiceResolver is null)
            {
                throw new ArgumentNullException(nameof(keyedServiceResolver));
            }

            this.applicationFolderManager = applicationFolderManager;
            this.messageBoxService = messageBoxService;
            this.uploadProfileManager = uploadProfileManager;
            uploadProfileEditorDialogService = keyedServiceResolver.GetRequiredKeyedService<
                IDialogService>(DialogServiceKey.UploadProfileEditor);
            InitializeCommands();
            GetUploadProfileNames();
        }

        /// <summary>
        /// Gets the command to retrieve the upload profile names.
        /// </summary>
        public IRelayCommand GetUploadProfileNamesCommand { get; private set; }

        /// <summary>
        /// Gets the command to add a new upload profile.
        /// </summary>
        public IRelayCommand AddUploadProfileCommand { get; private set; }

        /// <summary>
        /// Gets the command to edit the selected upload profile.
        /// </summary>
        public IRelayCommand EditUploadProfileCommand { get; private set; }

        /// <summary>
        /// Gets the command to delete the selected upload profile.
        /// </summary>
        public IRelayCommand DeleteUploadProfileCommand { get; private set; }

        /// <summary>
        /// Gets the directory path for storing upload profiles.
        /// </summary>
        public string UploadProfilesDirectoryPath => 
            applicationFolderManager.GetOrCreateFolderPath(ApplicationFolder.UploadProfiles);

        /// <summary>
        /// Gets or sets the collection of upload profile names.
        /// </summary>
        public IEnumerable<string> UploadProfileNames
        {
            get => uploadProfileNames;
            set => SetProperty(ref uploadProfileNames, value);
        }

        /// <summary>
        /// Gets or sets the name of the currently selected upload profile.
        /// </summary>
        public string CurrentUploadProfileName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the edit functionality is enabled.
        /// </summary>
        public bool EditEnabled
        {
            get => editEnabled;
            set => SetProperty(ref editEnabled, value);
        }

        /// <summary>
        /// Gets or sets a value indicating whether the delete functionality is enabled.
        /// </summary>
        public bool DeleteEnabled
        {
            get => deleteEnabled;
            set => SetProperty(ref deleteEnabled, value);
        }

        /// <summary>
        /// Initializes the commands for the view model, associating each command with its
        /// corresponding action.
        /// </summary>
        private void InitializeCommands()
        {
            GetUploadProfileNamesCommand = new RelayCommand(GetUploadProfileNames);
            AddUploadProfileCommand = new RelayCommand(AddUploadProfile);
            EditUploadProfileCommand = new RelayCommand(EditUploadProfile);
            DeleteUploadProfileCommand = new RelayCommand(DeleteUploadProfile);
        }

        /// <summary>
        /// Retrieves the upload profile names and updates the corresponding properties.
        /// </summary>
        private void GetUploadProfileNames()
        {
            var items = uploadProfileManager.GetUploadProfileNames().ToList();
            UploadProfileNames = items;
            var hasProfiles = items.Count > 0;
            EditEnabled = hasProfiles;
            DeleteEnabled = hasProfiles;
        }

        /// <summary>
        /// Shows the dialog for adding a new upload profile.
        /// </summary>
        private void AddUploadProfile() => uploadProfileEditorDialogService.ShowDialog();

        /// <summary>
        /// Shows the dialog for editing the currently selected upload profile.
        /// </summary>
        private void EditUploadProfile() => uploadProfileEditorDialogService.ShowDialog(
            CurrentUploadProfileName);

        /// <summary>
        /// Deletes the currently selected upload profile after confirming with the user.
        /// </summary>
        private void DeleteUploadProfile()
        {
            var message = Resources.ResourceManager.GetFormattedString(
                "DeleteToRecycleBin",
                CurrentUploadProfileName);

            if (messageBoxService.ShowQuestion(message) == QuestionResult.Yes)
            {
                uploadProfileManager.DeleteUploadProfile(CurrentUploadProfileName);
            }
        }
    }
}
