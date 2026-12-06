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

using PDFKeeper.Core.Pdf.Interfaces.Caching;
using System;
using System.Linq;

namespace PDFKeeper.Infrastructure.DataAccess
{
    /// <summary>
    /// Provides a base class for document repository implementations that manage PDF documents
    /// and related data.
    /// </summary>
    public abstract class DocumentRepositoryBase
    {
        protected readonly IPdfMemoryCache pdfMemoryCache;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentRepositoryBase"/> class.
        /// </summary>
        /// <param name="pdfMemoryCache">
        /// The <see cref="IPdfMemoryCache"/> instance.
        /// </param>
        protected DocumentRepositoryBase(IPdfMemoryCache pdfMemoryCache)
        {
            this.pdfMemoryCache = pdfMemoryCache;
        }

        /// <summary>
        /// Calculates the hash value of the specified PDF document.
        /// </summary>
        /// <param name="id">
        /// The unique identifier of the PDF document.
        /// </param>
        /// <returns>
        /// A byte array containing the hash of the PDF document.</returns>
        protected abstract byte[] GetPdfHash(int id);

        /// <summary>
        /// Retrieves the PDF bytes of the specified document.
        /// </summary>
        /// <param name="id">
        /// The unique identifier of the PDF document.
        /// </param>
        /// <returns>
        /// A byte array containing the PDF bytes of the document.
        /// </returns>
        protected abstract byte[] GetPdfBytes(int id);

        /// <summary>
        /// Retrieves a PDF document with caching. It first retrieves the hash of the document from
        /// the database and compares it with the cached hash. If they match, it returns the cached
        /// PDF. If not, it retrieves the PDF from the database, updates the cache, and returns the
        /// new PDF.
        /// </summary>
        /// <param name="id">
        /// The ID of the document to retrieve.
        /// </param>
        /// <param name="getHashFromDb">
        /// A function to retrieve the hash of the document from the database.
        /// </param>
        /// <param name="getPdfFromDb">
        /// A function to retrieve the PDF from the database.
        /// </param>
        /// <returns>
        /// The PDF document as a byte array.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when either <paramref name="getHashFromDb"/> or <paramref name="getPdfFromDb"/>
        /// is <see langword="null"/>.
        /// </exception>
        protected byte[] GetPdfWithCache(
            int id,
            Func<int, byte[]> getHashFromDb,
            Func<int, byte[]> getPdfFromDb)
        {
            if (getHashFromDb is null)
            {
                throw new ArgumentNullException(nameof(getHashFromDb));
            }

            if (getPdfFromDb is null)
            {
                throw new ArgumentNullException(nameof(getPdfFromDb));
            }

            var dbHash = getHashFromDb(id);

            if (pdfMemoryCache.TryGetPdf(id, out var entry))
            {
                if (!entry.Hash.IsEmpty &&
                    !entry.Pdf.IsEmpty &&
                    entry.Hash.Span.SequenceEqual(dbHash))
                {
                    return entry.Pdf.ToArray();
                }
            }

            var pdf = getPdfFromDb(id);
            pdfMemoryCache.StorePdf(id, dbHash, pdf);
            return pdf;
        }
    }
}
