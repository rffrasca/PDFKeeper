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

using PDFKeeper.Core.AppSystem.Enums;
using PDFKeeper.Core.AppSystem.Interfaces.ApplicationFolders;
using PDFKeeper.Core.AppSystem.Interfaces;
using PDFKeeper.Infrastructure.Serialization;
using System;
using System.Collections.Generic;
using System.IO;
using PDFKeeper.Infrastructure.Properties;

namespace PDFKeeper.Infrastructure.AppSystem
{
    /// <summary>
    /// Implements <see cref="IAliasService"/>.
    /// </summary>
    public sealed class AliasService : IAliasService
    {
        private readonly string aliasesJsonFilePath;
        private readonly Dictionary<string, string> aliases;

        /// <summary>
        /// Initializes a new instance of the <see cref="AliasService"/> class.
        /// </summary>
        /// <param name="applicationFolderManager">
        /// The <see cref="IApplicationFolderManager"/> instance.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="applicationFolderManager"/> is <see langword="null"/>.
        /// </exception>
        public AliasService(IApplicationFolderManager applicationFolderManager)
        {
            if (applicationFolderManager is null)
            {
                throw new ArgumentNullException(nameof(applicationFolderManager));
            }

            var defaultAliases = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "Author", Resources.Author },
                { "Subject", Resources.Subject },
                { "Category", Resources.Category },
                { "Tax Year", Resources.TaxYear }
            };

            aliasesJsonFilePath = Path.Combine(
                applicationFolderManager.GetOrCreateFolderPath(ApplicationFolder.ApplicationData),
                "aliases.json");

            if (!File.Exists(aliasesJsonFilePath))
            {
                JsonSerializer.SerializeToFile(defaultAliases, aliasesJsonFilePath);
                aliases = new Dictionary<string, string>(defaultAliases);
            }
            else
            {
                var loadedAliases = JsonSerializer.DeserializeFromFile<Dictionary<string, string>>(
                    aliasesJsonFilePath);
                aliases = new Dictionary<string, string>(defaultAliases);

                if (loadedAliases != null)
                {
                    foreach (var kvp in loadedAliases)
                    {
                        aliases[kvp.Key] = kvp.Value;
                    }
                }
            }
        }

        public string GetAlias(string key) =>
            aliases.TryGetValue(key, out var alias) ? alias : key;

        public void SetAlias(string key, string alias)
        {
            aliases[key] = alias;
            JsonSerializer.SerializeToFile(aliases, aliasesJsonFilePath);
        }
    }
}
