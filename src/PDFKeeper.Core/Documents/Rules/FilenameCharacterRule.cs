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
using PDFKeeper.Core.Properties;
using PDFKeeper.Core.Validation.Interfaces;
using PDFKeeper.Core.Validation.Models;
using System;

namespace PDFKeeper.Core.Documents.Rules
{
    /// <summary>
    /// Implements <see cref="IValidationRule{T}"/> that detects if a file contains '%' or '+' in
    /// the filename.
    /// </summary>
    public sealed class FilenameCharacterRule : IValidationRule<string>
    {
        public RuleResult Evaluate(string value)
        {
            if (value is null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            if (value.Contains("%") || value.Contains("+"))
            {
                var message = Resources.ResourceManager.GetFormattedString(
                    "FileNameInvalid",
                    value);
                return new RuleResult(true, message);
            }

            return new RuleResult(false);
        }
    }
}
