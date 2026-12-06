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

namespace PDFKeeper.Core.Pdf.Interfaces.TextExtraction
{
    /// <summary>
    /// Provides an abstraction for extracting text from PDF files using a strategy.
    /// </summary>
    public interface IPdfTextExtractionStrategy
    {
        /// <summary>
        /// Extracts text from the specified PDF file using the strategy's algorithm.
        /// </summary>
        /// <param name="pdfPath">
        /// The full path of the PDF file to extract text from.
        /// </param>
        /// <returns>
        /// The extracted text.
        /// </returns>
        string ExtractText(string pdfPath);
    }
}
