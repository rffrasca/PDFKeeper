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
using Microsoft.Win32;
using PDFKeeper.Core.AppSystem.Enums;
using PDFKeeper.Core.AppSystem.Interfaces;
using PDFKeeper.Core.AppSystem.Interfaces.ApplicationFolders;
using PDFKeeper.Core.Common.Extensions;
using PDFKeeper.Core.DataAccess.Exceptions;
using PDFKeeper.Core.DataAccess.Interfaces;
using PDFKeeper.Core.Documents.Interfaces;
using PDFKeeper.Core.SystemServices.Exceptions;
using PDFKeeper.Core.SystemServices.Interfaces;
using PDFKeeper.Infrastructure.Properties;
using System;
using System.IO;

namespace PDFKeeper.Infrastructure.DataAccess.Sqlite
{
    /// <summary>
    /// Implements <see cref="ILocalDbPathManager"/> for SQLite.
    /// </summary>
    public sealed class SqliteDbPathManager : ILocalDbPathManager
    {
        private readonly IApplicationFolderManager applicationFolderManager;
        private readonly IApplicationInfoService applicationInfoService;
        private readonly IApplicationRegistryProvider applicationRegistryProvider;
        private readonly IDocumentListStateTracker documentListStateTracker;
        private readonly IOneDriveService oneDriveService;
        private readonly IServiceProvider serviceProvider;
        
        /// <summary>
        /// Initializes a new instance of the <see cref="SqliteDbPathManager"/> class.
        /// </summary>
        /// <param name="applicationFolderManager">
        /// The <see cref="IApplicationFolderManager"/> instance.
        /// </param>
        /// <param name="applicationInfoService">
        /// The <see cref="IApplicationInfoService"/> instance.
        /// </param>
        /// <param name="applicationRegistryProvider">
        /// The <see cref="IApplicationRegistryProvider"/> instance.
        /// </param>
        /// <param name="documentListStateTracker">
        /// The <see cref="IDocumentListStateTracker"/> instance.
        /// </param>
        /// <param name="oneDriveService">
        /// The <see cref="IOneDriveService"/> instance.
        /// </param>
        /// <param name="serviceProvider">
        /// The <see cref="IServiceProvider"/> instance.
        /// </param>
        public SqliteDbPathManager(
            IApplicationFolderManager applicationFolderManager,
            IApplicationInfoService applicationInfoService,
            IApplicationRegistryProvider applicationRegistryProvider,
            IDocumentListStateTracker documentListStateTracker,
            IOneDriveService oneDriveService,
            IServiceProvider serviceProvider)
        {
            this.applicationFolderManager = applicationFolderManager;
            this.applicationInfoService = applicationInfoService;
            this.applicationRegistryProvider = applicationRegistryProvider;
            this.documentListStateTracker = documentListStateTracker;
            this.oneDriveService = oneDriveService;
            this.serviceProvider = serviceProvider;
        }

        public Action OnLocalDbPathChanged { get; set; }

        public string GetLocalDbPath()
        {
            var localDbPath = (string)Registry.GetValue(
                applicationRegistryProvider.UserKeyPath,
                "LocalDatabasePath",
                applicationFolderManager.GetOrCreateFolderPath(ApplicationFolder.ApplicationData));
            var localDatabaseFileName = (string)Registry.GetValue(
                applicationRegistryProvider.UserKeyPath,
                "LocalDatabaseFileName",
                $"{applicationInfoService.GetApplicationInfo().ProductName}.sqlite");
            return Path.Combine(localDbPath, localDatabaseFileName);
        }

        public void SetLocalDbPath(string path, bool moveExistingDb = false)
        {
            if (File.Exists(path))
            {
                var dbBytes = File.ReadAllBytes(path);

                if (!dbBytes.ContainsUtf8String("CREATE TABLE docs"))
                {
                    throw new DatabaseException(Resources.InvalidDatabaseFile);
                }
            }
            else
            {
                if (moveExistingDb)
                {
                    try
                    {
                        File.Move(GetLocalDbPath(), path);
                    }
                    catch (IOException ex)
                    {
                        throw new FileSystemException(ex.Message, ex);
                    }
                }
            }

            Registry.SetValue(
                applicationRegistryProvider.UserKeyPath,
                "LocalDatabasePath",
                Path.GetDirectoryName(path));
            Registry.SetValue(
                applicationRegistryProvider.UserKeyPath,
                "LocalDatabaseFileName",
                Path.GetFileName(path));
            serviceProvider.GetRequiredService<ILocalDbMaintenanceService>().CreateDatabase();
            documentListStateTracker.HasChanges = true;
            OnLocalDbPathChanged?.Invoke();
            oneDriveService.WriteLocalDbPathIfApplicable(path);
        }
    }
}
