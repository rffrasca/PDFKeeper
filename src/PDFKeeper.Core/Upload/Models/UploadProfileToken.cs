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

using PDFKeeper.Core.Properties;

namespace PDFKeeper.Core.Upload.Models
{
    /// <summary>
    /// Provides access to various upload profile token resource strings.
    /// </summary>
    public static class UploadProfileToken
    {
        /// <summary>
        /// Returns the date token resource string.
        /// </summary>
        public static string DateToken => Resources.DateToken;

        /// <summary>
        /// Returns the date and time token resource string.
        /// </summary>
        public static string DateTimeToken => Resources.DateTimeToken;

        /// <summary>
        /// Returns the file name token resource string.
        /// </summary>
        public static string FileNameToken => Resources.FileNameToken;

        /// <summary>
        /// Returns the title token resource string.
        /// </summary>
        public static string TitleToken => Resources.TitleToken;

        /// <summary>
        /// Returns the author token resource string.
        /// </summary>
        public static string AuthorToken => Resources.AuthorToken;

        /// <summary>
        /// Returns the subject token resource string.
        /// </summary>
        public static string SubjectToken => Resources.SubjectToken;

        /// <summary>
        /// Returns the keywords token resource string.
        /// </summary>
        public static string KeywordsToken => Resources.KeywordsToken;

        /// <summary>
        /// Returns an array of all title related token resource strings.
        /// </summary>
        /// <returns>
        /// An array of title related token resouce strings.
        /// </returns>
        public static string[] GetTitleRelatedTokens()
        {
            return new[]
            {
                string.Empty,
                DateToken,
                DateTimeToken,
                FileNameToken,
                TitleToken
            };
        }
    }
}
