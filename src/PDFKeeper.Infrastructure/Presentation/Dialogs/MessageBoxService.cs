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
using PDFKeeper.Core.Presentation.Interfaces.Dialogs;
using System.Globalization;
using System.Windows.Forms;

namespace PDFKeeper.Infrastructure.Presentation.Dialogs
{
    /// <summary>
    /// Implements <see cref="IMessageBoxService"/>.
    /// </summary>
    public sealed class MessageBoxService : IMessageBoxService
    {
        private readonly MessageBoxOptions messageBoxOptions;
        private MessageBoxButtons messageBoxButtons;
        private MessageBoxIcon messageBoxIcon;

        /// <summary>
        /// Initializes a new instance of the <see cref="MessageBoxService"/> class.
        /// </summary>
        public MessageBoxService()
        {
            if (CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft)
            {
                messageBoxOptions = MessageBoxOptions.RtlReading;
            }
            else
            {
                messageBoxOptions = 0;
            }
        }

        public void ShowMessage(string message, bool isError = false)
        {
            messageBoxIcon = isError ? MessageBoxIcon.Error : MessageBoxIcon.Information;
            var activeForm = Form.ActiveForm;            

            if (activeForm != null)
            {
                DialogCenteringHook.InstallHook(activeForm.Handle);
                MessageBox.Show(
                    NativeWindow.FromHandle(activeForm.Handle),
                    message,
                    Application.ProductName,
                    MessageBoxButtons.OK,
                    messageBoxIcon,
                    MessageBoxDefaultButton.Button1,
                    messageBoxOptions);
            }
            else
            {
                MessageBox.Show(
                    message,
                    Application.ProductName,
                    MessageBoxButtons.OK,
                    messageBoxIcon,
                    MessageBoxDefaultButton.Button1,
                    messageBoxOptions);
            }
        }

        public QuestionResult ShowQuestion(string message, bool showCancel = false)
        {
            messageBoxButtons = showCancel
                ? MessageBoxButtons.YesNoCancel
                : MessageBoxButtons.YesNo;
            var activeForm = Form.ActiveForm;

            if (activeForm != null)
            {
                DialogCenteringHook.InstallHook(activeForm.Handle);
                return (QuestionResult)MessageBox.Show(
                    NativeWindow.FromHandle(activeForm.Handle),
                    message,
                    Application.ProductName,
                    messageBoxButtons,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button1,
                    messageBoxOptions);
            }
            else
            {
                return (QuestionResult)MessageBox.Show(
                    message,
                    Application.ProductName,
                    messageBoxButtons,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button1,
                    messageBoxOptions);
            }
        }
    }
}
