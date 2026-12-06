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

using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using PDFKeeper.Infrastructure.Common.Extensions;
using PDFKeeper.Core.Presentation.Interfaces;

namespace PDFKeeper.Infrastructure.Presentation
{
    /// <summary>
    /// Implements <see cref="ITextPrintingService"/>.
    /// </summary>
    public sealed class TextPrintingService : ITextPrintingService
    {
        public bool PrintText(string text)
        {
            using (var printDocument = CreatePrintDocument(text))
            {
                using (var printDialog = new PrintDialog())
                {
                    printDialog.Document = printDocument;
                    printDialog.UseEXDialog = true;
                    var activeForm = Form.ActiveForm;
                    var result = activeForm != null
                        ? printDialog.ShowDialog(activeForm)
                        : printDialog.ShowDialog();

                    if (result == DialogResult.OK)
                    {
                        printDocument.Print();
                        return true;
                    }
                }
            }

            return false;
        }

        public void ShowPrintPreview(string text)
        {
            using (var printDocument = CreatePrintDocument(text))
            {
                using (var printPreviewDialog = new PrintPreviewDialog())
                {
                    printPreviewDialog.Document = printDocument;
                    printPreviewDialog.ShowIcon = false;
                    printPreviewDialog.UseAntiAlias = true;
                    var activeForm = Form.ActiveForm;

                    if (activeForm != null)
                    {
                        DialogCenteringHook.InstallHook(activeForm.Handle);
                        printPreviewDialog.ClientSize = 
                            activeForm.ClientSize.ReduceByPercentage(10);
                        printPreviewDialog.ShowDialog(activeForm);
                    }
                    else
                    {
                        printPreviewDialog.ShowDialog();
                    }
                }
            }
        }

        /// <summary>
        /// Creates and configures a <see cref="PrintDocument"/> with page pagination and
        /// text measurement logic.
        /// </summary>
        /// <param name="text">
        /// The string content to be formatted and printed.
        /// </param>
        /// <returns>
        /// An initialized <see cref="PrintDocument"/> instance.
        /// </returns>
        private static PrintDocument CreatePrintDocument(string text)
        {
            var printDocument = new PrintDocument();
            var remainingText = text ?? string.Empty;

            printDocument.PrintPage += (sender, e) =>
            {
                using (var font = new Font("Lucida Console", 10))
                {
                    e.Graphics.MeasureString(
                        remainingText,
                        font,
                        e.MarginBounds.Size,
                        StringFormat.GenericTypographic,
                        out int charactersOnPage,
                        out _);
                    e.Graphics.DrawString(
                        remainingText,
                        font,
                        Brushes.Black,
                        e.MarginBounds,
                        StringFormat.GenericTypographic);
                    remainingText = remainingText.Substring(charactersOnPage);
                }

                e.HasMorePages = remainingText.Length > 0;
            };

            return printDocument;
        }
    }
}
