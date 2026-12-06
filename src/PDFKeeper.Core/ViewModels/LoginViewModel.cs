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
using PDFKeeper.Core.DataAccess.Interfaces;
using PDFKeeper.Core.Presentation.Interfaces.Dialogs;
using PDFKeeper.Core.Properties;
using PDFKeeper.Core.SystemServices.Exceptions;
using PDFKeeper.Core.ViewModels.Base;
using System;
using System.Security;

namespace PDFKeeper.Core.ViewModels
{
    /// <summary>
    /// Represents the view model for managing the login process.
    /// </summary>
    [CLSCompliant(false)]
    public sealed class LoginViewModel : ViewModelBase
    {
        private readonly IDbSessionManager dbSessionManager;
        private readonly IMessageBoxService messageBoxService;
        private readonly IServerDbAvailabilityServiceFactory serverDbAvailabilityServiceFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="LoginViewModel"/> class.
        /// </summary>
        /// <param name="dbSessionManager">
        /// The <see cref="IDbSessionManager"/> instance.
        /// </param>
        /// <param name="messageBoxService">
        /// The <see cref="IMessageBoxService"/> instance.
        /// </param>
        /// <param name="serverDbAvailabilityServiceFactory">
        /// The <see cref="IServerDbAvailabilityServiceFactory"/> instance.
        /// </param>
        public LoginViewModel(
            IDbSessionManager dbSessionManager,
            IMessageBoxService messageBoxService,
            IServerDbAvailabilityServiceFactory serverDbAvailabilityServiceFactory)
        {
            this.dbSessionManager = dbSessionManager;
            this.messageBoxService = messageBoxService;
            this.serverDbAvailabilityServiceFactory = serverDbAvailabilityServiceFactory;
            LoginCommand = new RelayCommand(Login);
        }
        
        /// <summary>
        /// Gets the command to initiate the login process.
        /// </summary>
        public IRelayCommand LoginCommand { get; }

        /// <summary>
        /// Gets or sets the username for the login process.
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the password for the login process as a secure string.
        /// </summary>
        
        public SecureString Password { get; set; }
        /// <summary>
        /// Gets or sets the data source for the login process.
        /// </summary>
        
        public string DataSource { get; set; }

        /// <summary>
        /// Gets or sets the schema name for the login process.
        /// </summary>
        public string SchemaName { get; set; }

        /// <summary>
        /// Gets or sets the database management system for the login process.
        /// </summary>
        public string DbManagementSystem { get; set; }

        /// <summary>
        /// Initiates the login process.
        /// </summary>
        private void Login()
        {
            OnApplyPendingChanges?.Invoke();
            OnLongOperationStarted?.Invoke();
            dbSessionManager.SetDbProvider(DbManagementSystem);
            dbSessionManager.UserName = UserName;
            dbSessionManager.Password = Password;
            dbSessionManager.DataSource = DataSource;
            dbSessionManager.SchemaName = SchemaName;

            try
            {
                serverDbAvailabilityServiceFactory.Create().VerifyConnection();
                OnCloseView?.Invoke();
            }
            catch (ArgumentException ex)
            {
                messageBoxService.ShowMessage(ex.Message, true);
                OnResetView?.Invoke();
            }
            catch (DatabaseException ex)
            {
                messageBoxService.ShowMessage(ex.Message, true);
                OnResetView?.Invoke();
            }
            catch (FileSystemException)
            {
                messageBoxService.ShowMessage(Resources.OracleOdpNetMissing, true);
                OnResetView?.Invoke();
            }
            finally
            {
                OnLongOperationFinished?.Invoke();
            }
        }
    }
}
