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

using PDFKeeper.Core.Presentation.Enums;
using System;
using System.IO;
using PDFKeeper.Core.AppSystem.Enums;
using PDFKeeper.Core.Presentation.Interfaces;
using PDFKeeper.Core.Presentation.Interfaces.Dialogs;
using PDFKeeper.Core.AppSystem.Interfaces.ApplicationFolders;
using PDFKeeper.Core.Common.Extensions;
using PDFKeeper.Infrastructure.Properties;

namespace PDFKeeper.Infrastructure.Presentation
{
    /// <summary>
    /// Implements <see cref="IExceptionHandler"/>.
    /// </summary>
    public sealed class ExceptionHandler : IExceptionHandler
    {
        private readonly IApplicationFolderManager applicationFolderManager;
        private readonly IMessageBoxService messageBoxService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExceptionHandler"/> class.
        /// </summary>
        /// <param name="applicationFolderManager">
        /// The <see cref="IApplicationFolderManager"/> instance.
        /// </param>
        /// <param name="messageBoxService">
        /// The <see cref="IMessageBoxService"/> instance.
        /// </param>
        public ExceptionHandler(
            IApplicationFolderManager applicationFolderManager,
            IMessageBoxService messageBoxService)
        {
            this.applicationFolderManager = applicationFolderManager;
            this.messageBoxService = messageBoxService;
        }

        public void HandleException(Exception exception, ExceptionType exceptionType)
        {
            if (exception is null)
            {
                throw new ArgumentNullException(nameof(exception));
            }

            var headerText = exceptionType == ExceptionType.UnhandledException
                ? Resources.UnhandledException
                : Resources.ThreadException;
            var logPath = Path.Combine(
                applicationFolderManager.GetOrCreateFolderPath(ApplicationFolder.Log),
                "PDFKeeper.log");
            LogException(exception, headerText, logPath);
            ShowException(exception, headerText, logPath);
        }

        /// <summary>
        /// Logs the exception to the PDFKeeper.log file.
        /// </summary>
        /// <param name="exception">
        /// The <see cref="Exception"/> to log.
        /// </param>
        /// <param name="headerText">
        /// The header text indicating the type of exception.
        /// </param>
        /// <param name="logPath">
        /// The full path to the log file.
        /// </param>
        private static void LogException(Exception exception, string headerText, string logPath)
        {
            var message = string.Concat(
                "================================================================================",
                Environment.NewLine,
                DateTime.Now,
                ": ",
                headerText,
                Environment.NewLine,
                exception.ToString(),
                Environment.NewLine);

            File.AppendAllText(logPath, message);
        }

        /// <summary>
        /// Displays the formatted exception message to the user.
        /// </summary>
        /// <param name="exception">
        /// The <see cref="Exception"/> to display.
        /// </param>
        /// <param name="headerText">
        /// The header text indicating the type of exception.
        /// </param>
        /// <param name="logPath">
        /// The full path to the log file where the exception was logged.
        /// </param>
        private void ShowException(Exception exception, string headerText, string logPath)
        {
            var message = string.Concat(
                headerText,
                Environment.NewLine,
                Environment.NewLine,
                exception.GetType().FullName,
                ":",
                Environment.NewLine,
                exception.Message,
                Environment.NewLine,
                Environment.NewLine,
                Resources.ResourceManager.GetFormattedString("StackTraceLogged", logPath));
            messageBoxService.ShowMessage(message, true);
        }
    }
}
