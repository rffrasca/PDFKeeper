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

using Microsoft.Win32;
using PDFKeeper.Core.AppSystem.Enums;
using PDFKeeper.Core.AppSystem.Interfaces;
using PDFKeeper.Core.DataAccess.Enums;
using PDFKeeper.Core.DataAccess.Interfaces;
using System;

namespace PDFKeeper.Infrastructure.AppSystem
{
    /// <summary>
    /// Implements <see cref="IApplicationPolicyService"/>.
    /// </summary>
    [CLSCompliant(false)]
    public sealed class ApplicationPolicyService : IApplicationPolicyService
    {
        private readonly IApplicationRegistryProvider applicationRegistryProvider;
        private readonly IDbSessionManager dbSessionManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationPolicyService"/> class.
        /// </summary>
        /// <param name="applicationRegistryProvider">
        /// The <see cref="IApplicationRegistryProvider"/> instance.
        /// </param>
        /// <param name="dbSessionManager">
        /// The <see cref="IDbSessionManager"/> instance.
        /// </param>
        public ApplicationPolicyService(
            IApplicationRegistryProvider applicationRegistryProvider,
            IDbSessionManager dbSessionManager)
        {
            this.applicationRegistryProvider = applicationRegistryProvider;
            this.dbSessionManager = dbSessionManager;
        }

        public bool GetPolicyValue(ApplicationPolicy applicationPolicy)
        {
            if (dbSessionManager.DbProvider != DbProviderType.Sqlite)
            {
                if (Convert.ToBoolean(
                    Registry.GetValue(
                        applicationRegistryProvider.PoliciesKeyPath,
                        applicationPolicy.ToString(),
                        0)
                is 1))
                {
                    return true;
                }

                //
                // Legacy fallback
                //

                var legacyKey = GetLegacyKeyName(applicationPolicy);

                if (Convert.ToBoolean(
                    Registry.GetValue(applicationRegistryProvider.PoliciesKeyPath, legacyKey, 0)
                    is 1))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Maps the current policy name to its legacy registry key name.
        /// </summary>
        /// <param name="applicationPolicy">
        /// The application policy.
        /// </param>
        /// <returns>
        /// The legacy registry key name.
        /// </returns>
        private static string GetLegacyKeyName(ApplicationPolicy applicationPolicy)
        {
            switch (applicationPolicy)
            {
                case ApplicationPolicy.DisableAllDocumentsListing:
                    return "HideAllDocuments";
                case ApplicationPolicy.BlockUIDuringUpload:
                    return "BlockingUpload";
                default:
                    return applicationPolicy.ToString();
            }
        }
    }
}
