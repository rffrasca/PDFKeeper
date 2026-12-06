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

namespace PDFKeeper.Core.Serialization.Interfaces
{
    /// <summary>
    /// Provides an abstraction that creates deep clones of objects.
    /// </summary>
    public interface IObjectCloner
    {
        /// <summary>
        /// Creates a deep clone of the specified object. The returned instance contains a full
        /// copy of all serializable data and does not share references with the original object.
        /// </summary>
        /// <typeparam name="T">
        /// The type of object being cloned.
        /// </typeparam>
        /// <param name="obj">
        /// The object to clone. This value may be <see langword="null"/>, in which case the method
        /// returns <see langword="null"/>.
        /// </param>
        /// <returns>
        /// A new instance of <typeparamref name="T"/> containing a deep copy of the
        /// original object's data, or <see langword="null"/> if <paramref name="obj"/>
        /// is <see langword="null"/>.
        /// </returns>
        T Clone<T>(T obj);
    }
}
