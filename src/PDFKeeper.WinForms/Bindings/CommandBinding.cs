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

using System.Windows.Input;

namespace PDFKeeper.WinForms.Bindings
{
    /// <summary>
    /// Represents a binding between an <see cref="ICommand"/> and its execution parameter.
    /// </summary>
    internal sealed class CommandBinding
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CommandBinding"/> class.
        /// </summary>
        /// <param name="command">
        /// The command to bind.
        /// </param>
        /// <param name="parameter">
        /// The parameter to pass to the command upon execution.
        /// </param>
        internal CommandBinding(ICommand command, object parameter)
        {
            Command = command;
            Parameter = parameter;
        }

        /// <summary>
        /// Gets the command to be executed.
    	/// </summary>
    	internal ICommand Command { get; }

        /// <summary>
        /// Gets the parameter passed to the <see cref="Command"/> when it is executed.
        /// </summary>
        internal object Parameter { get; }
    }
}
