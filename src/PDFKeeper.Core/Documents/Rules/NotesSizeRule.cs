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

using PDFKeeper.Core.Common.Extensions;
using PDFKeeper.Core.DataAccess.Enums;
using PDFKeeper.Core.DataAccess.Interfaces;
using PDFKeeper.Core.Properties;
using PDFKeeper.Core.Validation.Interfaces;
using PDFKeeper.Core.Validation.Models;
using System;
using System.Text;

namespace PDFKeeper.Core.Documents.Rules
{
    /// <summary>
    /// Implements <see cref="IValidationRule{T}"/> that verifies the size of the specified notes
    /// <see cref="string"/> does not exceed the data length of the <c>DOC_NOTES</c> column in the
    /// database when the <see cref="IDbSessionManager.DbProvider"/> is
    /// <see cref="DbProviderType.Oracle"/>.
    /// </summary>
    public sealed class NotesSizeRule : IValidationRule<string>
    {
        private readonly IDbSessionManager dbSessionManager;
        private readonly IDocumentRepositoryFactory documentRepositoryFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="NotesSizeRule"/> class.
        /// </summary>
        /// <param name="dbSessionManager">
        /// The <see cref="IDbSessionManager"/> instance.
        /// </param>
        /// <param name="documentRepositoryFactory">
        /// The <see cref="IDocumentRepositoryFactory"/> instance.
        /// </param>
        [CLSCompliant(false)]
        public NotesSizeRule(
            IDbSessionManager dbSessionManager,
            IDocumentRepositoryFactory documentRepositoryFactory)
        {
            this.dbSessionManager = dbSessionManager;
            this.documentRepositoryFactory = documentRepositoryFactory;
        }

        public RuleResult Evaluate(string value)
        {
            if (value is null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            if (dbSessionManager.DbProvider.Equals(DbProviderType.Oracle))
            {
                int columnLength;
                var documentRepository = documentRepositoryFactory.Create();
                columnLength = documentRepository.GetNotesColumnLength();
                var size = Encoding.UTF8.GetByteCount(value);

                if (size > columnLength)
                {
                    var message = Resources.ResourceManager.GetFormattedString(
                        "NotesSizeTooLarge",
                        size.ToString(),
                        columnLength.ToString());
                    return new RuleResult(true, message);
                }
            }

            return new RuleResult(false);
        }
    }
}
