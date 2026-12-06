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
using PDFKeeper.Core.AppSystem.Enums;
using PDFKeeper.Core.AppSystem.Interfaces;
using PDFKeeper.Core.AppSystem.Interfaces.ApplicationFolders;
using PDFKeeper.Core.Common.Extensions;
using PDFKeeper.Core.DataAccess.Enums;
using PDFKeeper.Core.DataAccess.Exceptions;
using PDFKeeper.Core.DataAccess.Interfaces;
using PDFKeeper.Core.Presentation.Enums;
using PDFKeeper.Core.Presentation.Interfaces;
using PDFKeeper.Core.Presentation.Interfaces.Dialogs;
using PDFKeeper.Core.Presentation.Interfaces.Help;
using PDFKeeper.Core.SystemServices.Interfaces;
using PDFKeeper.Core.Upload.Interfaces;
using PDFKeeper.WinForms.Composition;
using PDFKeeper.WinForms.Properties;
using PDFKeeper.WinForms.Views;
using System;
using System.Configuration;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace PDFKeeper.WinForms
{
    static class Program
    {
        private static IExceptionHandler exceptionHandler;

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(
                HandleUnhandledException);
            Application.ThreadException += new ThreadExceptionEventHandler(HandleThreadException);

            using (var mutex = new Mutex(true, Application.ProductName))
            {
                if (mutex.WaitOne(TimeSpan.Zero, true))
                {
                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);

                    var serviceProvider = CompositionRoot.BuildServiceProvider();
                    exceptionHandler = serviceProvider.GetRequiredService<IExceptionHandler>();

                    if (!Startup(serviceProvider))
                    {
                        var uploadFolderShortcutService = serviceProvider.GetRequiredService<
                            IUploadFolderShortcutService>();
                        uploadFolderShortcutService.CreateShortcuts();

                        using (var form = serviceProvider.GetRequiredService<MainForm>())
                        {
                            Application.Run(form);
                        }
                    }

                    Shutdown(serviceProvider);
                }
            }
        }
        
        /// <summary>
        /// Performs application startup actions.
        /// </summary>
        /// <param name="serviceProvider">
        /// The <see cref="IServiceProvider"/> containing services required by the application.
        /// /param>
        /// <returns>
        /// <c>true</c> or <c>false</c> if user cancelled or startup encountered an exception.
        /// </returns>
        static bool Startup(IServiceProvider serviceProvider)
        {
            var applicationRegistryProvider = serviceProvider.GetRequiredService<
                IApplicationRegistryProvider>();
            var dbSessionManager = serviceProvider.GetRequiredService<IDbSessionManager>();
            var helpViewer = serviceProvider.GetRequiredService<IHelpViewer>();
            var localDbPathManager = serviceProvider.GetRequiredService<ILocalDbPathManager>();
            var messageBoxService = serviceProvider.GetRequiredService<IMessageBoxService>();
            var oneDriveService = serviceProvider.GetRequiredService<IOneDriveService>();
            UpgradeUserSettings();

            if (Settings.Default.DbManagementSystem.Length.Equals(0))
            {
                var localDbPath = oneDriveService.ReadLocalDbPathIfApplicable();

                if (!string.IsNullOrEmpty(localDbPath))
                {
                    localDbPathManager.SetLocalDbPath(localDbPath);
                }

                if (File.Exists(localDbPathManager.GetLocalDbPath()))
                {
                    Settings.Default.DbManagementSystem = DbProviderType.Sqlite.ToString();
                }
                else
                {
                    applicationRegistryProvider.DeleteLocalDatabaseKeys();
                    var choice = messageBoxService.ShowQuestion(Resources.DatabaseSetup, true);

                    switch (choice)
                    {
                        case QuestionResult.Yes:
                            dbSessionManager.DbProvider = DbProviderType.Sqlite;
                            
                            try
                            {
                                localDbPathManager.SetLocalDbPath(
                                    localDbPathManager.GetLocalDbPath());
                            }
                            catch (DatabaseException ex)
                            {
                                messageBoxService.ShowMessage(ex.Message, true);
                                return true;
                            }
                            
                            Settings.Default.DbManagementSystem =
                                DbProviderType.Sqlite.ToString();
                            var message = Resources.ResourceManager.GetFormattedString(
                                "DatabaseCreated",
                                localDbPathManager.GetLocalDbPath());
                            messageBoxService.ShowMessage(message);
                            helpViewer.ShowHelp(HelpTopic.SetupSingleUserDatabase);
                            break;
                        case QuestionResult.No:
                            messageBoxService.ShowMessage(Resources.MultiUserDatabaseSetup);
                            helpViewer.ShowHelp(HelpTopic.SetupMultiUserDatabase);
                            var choice2 = messageBoxService.ShowQuestion(
                                Resources.ConnectingToOracle);
                            
                            if (choice2 == QuestionResult.Yes)
                            {
                                Settings.Default.DbManagementSystem =
                                    DbProviderType.Oracle.ToString();
                            }
                            else
                            {
                                var choice3 = messageBoxService.ShowQuestion(
                                    Resources.ConnectingToSqlServer);
                            
                                if (choice3 == QuestionResult.Yes)
                                {
                                    Settings.Default.DbManagementSystem =
                                        DbProviderType.SqlServer.ToString();
                                }
                                else
                                {
                                    var choice4 = messageBoxService.ShowQuestion(
                                        Resources.ConnectingToMySql);
                                
                                    if (choice4 == QuestionResult.Yes)
                                    {
                                        Settings.Default.DbManagementSystem = 
                                            DbProviderType.MySql.ToString();
                                    }
                                    else
                                    {
                                        return true;
                                    }
                                }
                            }

                            break;
                        case QuestionResult.Cancel:
                            return true;
                    }
                }
            }

            if (!Settings.Default.DbManagementSystem.Equals(
                DbProviderType.Sqlite.ToString(),
                StringComparison.Ordinal))
            {
                using (var form = serviceProvider.GetRequiredService<LoginForm>())
                {
                    if (form.ShowDialog().Equals(DialogResult.Cancel))
                    {
                        return true;
                    }
                }
            }
            else
            {
                dbSessionManager.DbProvider = DbProviderType.Sqlite;
                
                try
                {
                    var localDbMaintenanceService = serviceProvider.GetRequiredService<
                        ILocalDbMaintenanceService>();
                    localDbMaintenanceService.UpgradeDatabase();
                }
                catch (DatabaseException ex)
                {
                    messageBoxService.ShowMessage(ex.Message, true);
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Upgrades user settings.
        /// </summary>
        static void UpgradeUserSettings()
        {
            var configuration = ConfigurationManager.OpenExeConfiguration(
                ConfigurationUserLevel.PerUserRoamingAndLocal);

            if (!configuration.HasFile)
            {
                if (Settings.Default.UpgradeSettings)
                {
                    Settings.Default.Upgrade();
                    Settings.Default.UpgradeSettings = false;
                    Settings.Default.Save();
                }
            }
        }

        /// <summary>
        /// Performs application shutdown actions.
        /// </summary>
        /// <param name="serviceProvider">
        /// The <see cref="IServiceProvider"/> containing services required by the application.
        /// </param>
        static void Shutdown(IServiceProvider serviceProvider)
        {
            var applicationFolderCleaner = serviceProvider.GetRequiredService<
                IApplicationFolderCleaner>();
            var uploadFolderShortcutService = serviceProvider.GetRequiredService<
                IUploadFolderShortcutService>();
            uploadFolderShortcutService.DeleteShortcuts();
            applicationFolderCleaner.CleanFolder(ApplicationFolder.Cache);
            applicationFolderCleaner.CleanFolder(ApplicationFolder.Temp);
            Settings.Default.Save();
        }

        /// <summary>
        /// Handles unhandled exceptions raised commonly on non-UI threads.
        /// </summary>
        /// <param name="sender">
        /// The source of the unhandled exception event.
        /// </param>
        /// <param name="e">
        /// The <see cref="UnhandledExceptionEventArgs"/> containing the exception object.
        /// </param>
        static void HandleUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            exceptionHandler.HandleException(
                (Exception)e.ExceptionObject,
                ExceptionType.UnhandledException);
            Application.Exit();
        }

        /// <summary>
        /// Handles exceptions raised on the UI thread.
        /// </summary>
        /// <param name="sender">
        /// The source of the thread exception event.
        /// </param>
        /// <param name="e">
        /// The <see cref="ThreadExceptionEventArgs"/> containing the exception.
        /// </param>
        static void HandleThreadException(object sender, ThreadExceptionEventArgs e)
        {
            exceptionHandler.HandleException(e.Exception, ExceptionType.ThreadException);
            Application.Exit();
        }
    }
}
