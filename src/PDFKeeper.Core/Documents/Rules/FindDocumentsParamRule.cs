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

using PDFKeeper.Core.DataAccess.Enums;
using PDFKeeper.Core.DataAccess.Interfaces;
using PDFKeeper.Core.Documents.Models;
using PDFKeeper.Core.Properties;
using PDFKeeper.Core.Validation.Interfaces;
using PDFKeeper.Core.Validation.Models;
using System;
using System.Collections.Generic;

namespace PDFKeeper.Core.Documents.Rules
{
    /// <summary>
    /// Implements <see cref="IValidationRule{T}"/> that evaluates a
    /// <see cref="FindDocumentsParam"/> instance.
    /// </summary>
    [CLSCompliant(false)]
    public sealed class FindDocumentsParamRule : IValidationRule<FindDocumentsParam>
    {
        private readonly IDbSessionManager dbSessionManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="FindDocumentsParamRule"/> class.
        /// </summary>
        /// <param name="dbSessionManager">
        /// The <see cref="IDbSessionManager"/> instance.
        /// </param>
        public FindDocumentsParamRule(IDbSessionManager dbSessionManager)
        {
            this.dbSessionManager = dbSessionManager;
        }

        public RuleResult Evaluate(FindDocumentsParam value)
        {
            if (value is null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            if (value.FindBySearchTermChecked.Equals(false) &&
                value.FindBySelectionsChecked.Equals(false) &&
                value.FindByDateAddedChecked.Equals(false) &&
                value.FindFlaggedDocumentsChecked.Equals(false) &&
                value.AllDocumentsChecked.Equals(false))
            {
                return new RuleResult(true, Resources.OneFindFunctionMustBeTrue);
            }
            else if (value.FindBySearchTermChecked && string.IsNullOrEmpty(value.SearchTerm))
            {
                return new RuleResult(true, Resources.SearchTermCannotBeBlank);
            }
            else if (value.FindBySearchTermChecked &&
                IsSearchTermSyntaxCorrect(value.SearchTerm).Equals(false))
            {
                return new RuleResult(true, Resources.SearchTermSyntaxIncorrect);
            }
            else if (value.FindBySelectionsChecked &&
                string.IsNullOrEmpty(value.Author) &&
                string.IsNullOrEmpty(value.Subject) &&
                string.IsNullOrEmpty(value.Category) &&
                string.IsNullOrEmpty(value.TaxYear))
            {
                return new RuleResult(true, Resources.CommonFieldsCannotAllBeBlank);
            }
            else if (value.FindByDateAddedChecked && string.IsNullOrEmpty(value.DateAdded))
            {
                return new RuleResult(true, Resources.DateAddedCannotBeBlank);
            }

            return new RuleResult(false);
        }

        /// <summary>
        /// Evaluates the syntax of the search term based on the database platform
        /// currently in use.
        /// </summary>
        /// <param name="searchTerm">
        /// The search term to evaluate.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the syntax is correct; otherwise, <see langword="false"/>.
        /// </returns>
        private bool IsSearchTermSyntaxCorrect(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
            {
                return false;
            }

            switch (dbSessionManager.DbProvider)
            {
                case DbProviderType.Oracle:
                    return IsSearchTermSyntaxCorrectForOracle(searchTerm);
                case DbProviderType.Sqlite:
                    return IsSearchTermSyntaxCorrectForSqlite(searchTerm);
                case DbProviderType.SqlServer:
                    return IsSearchTermSyntaxCorrectForSqlServer(searchTerm);
                case DbProviderType.MySql:
                    return IsSearchTermSyntaxCorrectForMySql(searchTerm);
            }

            return false;
        }

        /// <summary>
        /// Evaluates the syntax of the search term for the Oracle database platform.
        /// </summary>
        /// <param name="searchTerm">
        /// The search term to evaluate.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the syntax is correct; otherwise, <see langword="false"/>.
        /// </returns>
        private static bool IsSearchTermSyntaxCorrectForOracle(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
            {
                return false;
            }

            var disallowedExactTerms = new HashSet<string>(StringComparer.Ordinal)
            {
                "MINUS", "NEAR", "NOT", "AND", "EQUIV",
                "WITHIN", "OR", "ACCUM", "FUZZY", "ABOUT",
                "?", "$"
            };

            var disallowedPrefixes = new HashSet<string>(StringComparer.Ordinal)
            {
                "MINUS ", "NEAR ", "NOT ", "AND ", "EQUIV ",
                "WITHIN ", "OR ", "ACCUM ", "FUZZY ", "ABOUT ",
                "*"
            };

            var disallowedLeadingChars = new HashSet<char>
            {
                '=', ';', '>', '-', '~', '&', '|', ',', '!', '{', '('
            };

            if (disallowedExactTerms.Contains(
                searchTerm) || disallowedLeadingChars.Contains(searchTerm[0]))
            {
                return false;
            }

            foreach (var prefix in disallowedPrefixes)
            {
                if (searchTerm.StartsWith(prefix, StringComparison.CurrentCulture))
                {
                    return false;
                }
            }

            return searchTerm.IndexOf("{}", StringComparison.Ordinal) == -1
                && searchTerm.IndexOf("()", StringComparison.Ordinal) == -1;
        }

        /// <summary>
        /// Evaluates the syntax of the search term for the SQLite database platform.
        /// </summary>
        /// <param name="searchTerm">
        /// The search term to evaluate.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the syntax is correct; otherwise, <see langword="false"/>.
        /// </returns>
        private static bool IsSearchTermSyntaxCorrectForSqlite(string searchTerm)
        {
            var result = searchTerm.Contains("&")
                || searchTerm.Contains("!")
                || searchTerm.Contains("?")
                || searchTerm.Contains("/")
                || searchTerm.Contains("\"")
                || searchTerm.Contains(",")
                || searchTerm.StartsWith("*", StringComparison.CurrentCulture);
            return !result;
        }

        /// <summary>
        /// Evaluates the syntax of the search term for the SQL Server database platform.
        /// </summary>
        /// <param name="searchTerm">
        /// The search term to evaluate.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the syntax is correct; otherwise, <see langword="false"/>.
        /// </returns>
        private static bool IsSearchTermSyntaxCorrectForSqlServer(string searchTerm)
        {
            var result = searchTerm.Equals("%", StringComparison.Ordinal)
                || searchTerm.Equals("?", StringComparison.Ordinal)
                || searchTerm.StartsWith("not", StringComparison.CurrentCultureIgnoreCase);
            return !result;
        }

        /// <summary>
        /// Evaluates the syntax of the search term for the MySQL database platform.
        /// </summary>
        /// <param name="searchTerm">
        /// The search term to evaluate.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the syntax is correct; otherwise, <see langword="false"/>.
        /// </returns>
        private static bool IsSearchTermSyntaxCorrectForMySql(string searchTerm)
        {
            var result = searchTerm.Contains("%") || searchTerm.Contains("?");
            return !result;
        }
    }
}
