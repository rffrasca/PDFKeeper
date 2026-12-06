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

using PDFKeeper.Core.SystemServices.Interfaces;
using System;
using System.Runtime.InteropServices;
using System.Text;

namespace PDFKeeper.Infrastructure.SystemServices
{
    /// <summary>
    /// Implements <see cref="IPinnedBytes"/>.
    /// </summary>
    public sealed class PinnedBytes : IPinnedBytes
    {
        private readonly byte[] bytes;
        private readonly GCHandle handle;
        private bool disposed;

        /// <summary>
        /// Initializes a new instance of the <see cref="PinnedBytes"/> class.
        /// </summary>
        /// <param name="bytes">
        /// The <see cref="byte"/> array to be pinned.
        /// </param>
        /// <param name="handle">
        /// The <see cref="GCHandle"/> associated with the pinned <see cref="byte"/> array.
        /// </param>
        public PinnedBytes(byte[] bytes, GCHandle handle)
        {
            this.bytes = bytes;
            this.handle = handle;
        }

        public byte[] GetBytes()
        {
            return bytes;
        }

        public string GetString()
        {
            return Encoding.UTF8.GetString(bytes);
        }

        public void Clear()
        {
            if (!disposed)
            {
                if (bytes != null)
                {
                    Array.Clear(bytes, 0, bytes.Length);
                }

                if (handle.IsAllocated)
                {
                    handle.Free();
                }

                disposed = true;
            }
        }

        public void Dispose()
        {
            Clear();
        }
    }
}
