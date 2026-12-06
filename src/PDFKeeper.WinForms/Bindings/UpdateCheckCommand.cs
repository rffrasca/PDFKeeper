// *****************************************************************************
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
// *****************************************************************************

using AutoUpdaterDotNET;
using System;
using System.Windows.Input;

namespace PDFKeeper.WinForms.Bindings
{
    /// <summary>
    /// Implements <see cref="ICommand"/> to create a command that checks for application updates
    /// and initiates the auto-updater process.
    /// </summary>
    internal sealed class UpdateCheckCommand : ICommand
    {
        public event EventHandler CanExecuteChanged { add { } remove { } }
        
        public bool CanExecute(object parameter) => true;

        public void Execute(object parameter)
        {
            var configPath =
                $"https://raw.githubusercontent.com/rffrasca/PDFKeeper/master/config" +
                $"/PDFKeeper.AutoUpdater.config.xml";
            AutoUpdater.RunUpdateAsAdmin = false;
            AutoUpdater.Start(configPath);
        }
    }
}
