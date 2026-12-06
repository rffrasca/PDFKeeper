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
using PDFKeeper.Core.AppSystem.Interfaces;
using PDFKeeper.Core.DataAccess.Enums;
using PDFKeeper.Core.DataAccess.Interfaces;
using PDFKeeper.Core.SystemServices.Exceptions;
using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Security;

namespace PDFKeeper.Infrastructure.DataAccess
{
    /// <summary>
    /// Implements <see cref="IDbSessionManager"/>.
    /// </summary>
    [CLSCompliant(false)]
    public sealed class DbSessionManager : IDbSessionManager
    {
        private readonly IApplicationRegistryProvider applicationRegistryProvider;
        private DbProviderType dbProvider;
        private string userName;
        private SecureString password;
        private string dataSource;
        private string schemaName;
        private bool oracleOdpNetHandlerEnabled;

        /// <summary>
        /// Initializes a new instance of the <see cref="DbSessionManager"/> class.
        /// </summary>
        /// <param name="applicationRegistryProvider">
        /// The <see cref="IApplicationRegistryProvider"/> instance.
        /// </param>
        public DbSessionManager(IApplicationRegistryProvider applicationRegistryProvider)
        {
            this.applicationRegistryProvider = applicationRegistryProvider;
        }
                
        public DbProviderType DbProvider
        {
            get => dbProvider;
            set
            {
                dbProvider = value;
                OnDbProviderChanged();
            }
        }
        
        public string UserName
        {
            get
            {
                if (DbProvider.Equals(DbProviderType.Sqlite))
                {
                    return Environment.UserName;
                }
                else
                {
                    return userName;
                }
            }
            set => userName = value;
        }

        public SecureString Password
        {
            get
            {
                if (DbProvider.Equals(DbProviderType.Sqlite))
                {
                    return null;
                }
                else
                {
                    return password;
                }
            }
            set
            {
                if (value != null)
                {
                    password = new SecureString();
                    password = value;
                    password.MakeReadOnly();
                }
            }
        }

        public string DataSource
        {
            get
            {
                if (DbProvider.Equals(DbProviderType.Sqlite))
                {
                    return null;
                }
                else
                {
                    return dataSource;
                }
            }
            set => dataSource = value;
        }
        
        public string SchemaName
        {
            get
            {
                if (DbProvider.Equals(DbProviderType.Sqlite))
                {
                    return null;
                }
                else
                {
                    return schemaName;
                }
            }
            set => schemaName = value;
        }

        public bool SelectGranted { get; set; } = true;
        
        public bool InsertGranted { get; set; } = true;

        public bool UpdateGranted { get; set; } = true;

        public bool DeleteGranted { get; set; } = true;

        public string OracleWalletPath
        {
            get
            {
                return (string)Registry.GetValue(
                    applicationRegistryProvider.UserKeyPath,
                    "OracleWalletPath",
                    null);
            }
        }

        public uint MySqlPort
        {
            get
            {
                return Convert.ToUInt32(
                    Registry.GetValue(applicationRegistryProvider.UserKeyPath, "MySqlPort", 3306));
            }
        }

        public void SetDbProvider(string dbManagementSystem)
        {
            IList list = Enum.GetValues(typeof(DbProviderType));

            for (int i = 0, loopTo = list.Count - 1; i <= loopTo; i++)
            {
                var platform = list[i];

                if (platform.ToString().Equals(dbManagementSystem, StringComparison.Ordinal))
                {
                    DbProvider = (DbProviderType)platform;
                }
            }
        }

        /// <summary>
        /// Checks if the database provider is <see cref="DbProviderType.Oracle"/>, sets up
        /// the assembly resolve event to load the Oracle ODP.NET assembly.
        /// </summary>
        private void OnDbProviderChanged()
        {
            if (DbProvider.Equals(DbProviderType.Oracle) && !oracleOdpNetHandlerEnabled)
            {
                AppDomain.CurrentDomain.AssemblyResolve += LoadOracleOdpNet;
                oracleOdpNetHandlerEnabled = true;
            }
        }

        /// <summary>
        /// Loads the Oracle ODP.NET assembly from the path specified in the registry.
        /// </summary>
        /// <param name="sender">
        /// The sender of the event.
        /// </param>
        /// <param name="args">
        /// The arguments for the event.
        /// </param>
        /// <returns>
        /// The loaded Oracle ODP.NET assembly.
        /// </returns>
        /// <exception cref="FileSystemException">
        /// Thrown when the Oracle ODP.NET assembly cannot be found at the specified path.
        /// </exception>
        private Assembly LoadOracleOdpNet(object sender, ResolveEventArgs args)
        {
            try
            {
                var assemblyPath = Path.Combine(
                    (string)Registry.GetValue(
                        applicationRegistryProvider.UserKeyPath,
                        "OracleOdpNetPath",
                        string.Empty),
                    "Oracle.ManagedDataAccess.dll");
                return Assembly.LoadFile(assemblyPath);
            }
            catch (FileNotFoundException ex)
            {
                throw new FileSystemException(ex.Message, ex);
            }
        }
    }
}
