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

using System.Windows.Forms;
using System.Windows.Input;

namespace PDFKeeper.WinForms.Bindings
{
    /// <summary>
    /// Provides utility methods for executing commands stored in the <see cref="Control.Tag"/>
    /// property of various UI elements.
    /// </summary>
    internal static class TagCommand
    {
        /// <summary>
        /// Extracts a command or <see cref="CommandBinding"/> from the specified sender's
        /// <see cref="Control.Tag"/> property and executes it.
        /// </summary>
        /// <param name="sender">
        /// The source object triggering the command, typically a <see cref="Control"/>,
        /// <see cref="ToolStripMenuItem"/>, <see cref="ToolStripButton"/>, or <see cref="Timer"/>.
        /// </param>
        internal static void Invoke(object sender)
        {
            object tag;
            
            switch (sender)
            {
                case Timer timer:
                    tag = timer.Tag;
                    break;
                case ToolStripMenuItem toolStripMenuItem:
                    tag = toolStripMenuItem.Tag;
                    break;
                case ToolStripButton toolStripButton:
                    tag = toolStripButton.Tag;
                    break;
                case Control control:
                    tag = control.Tag;
                    break;
                default:
                    tag = null;
                    break;
            }

            if (tag is CommandBinding commandBinding)
            {
                commandBinding.Command.Execute(commandBinding.Parameter);
            }
            else if (tag is ICommand command)
            {
                command.Execute(null);
            }
        }
    }
}
