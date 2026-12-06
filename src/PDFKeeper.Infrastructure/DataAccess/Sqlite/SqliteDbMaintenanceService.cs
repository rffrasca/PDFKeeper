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

using PDFKeeper.Core.DataAccess.Exceptions;
using PDFKeeper.Core.DataAccess.Interfaces;
using System.Data.SQLite;
using System.IO;

namespace PDFKeeper.Infrastructure.DataAccess.Sqlite
{
    /// <summary>
    /// Implements <see cref="ILocalDbMaintenanceService"/> for SQLite.
    /// </summary>
    public sealed class SqliteDbMaintenanceService : ILocalDbMaintenanceService
    {
        private readonly ILocalDbPathManager localDbPathManager;
        private readonly SqliteDbConnectionFactory dbConnectionFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="SqliteDbMaintenanceService"/> class.
        /// </summary>
        /// <param name="localDbPathManager">
        /// The <see cref="ILocalDbPathManager"/> instance.
        /// </param>
        public SqliteDbMaintenanceService(ILocalDbPathManager localDbPathManager)
        {            
            this.localDbPathManager = localDbPathManager;
            dbConnectionFactory = new SqliteDbConnectionFactory(localDbPathManager);
        }

        public void CompactDatabase()
        {
            try
            {
                using (var connection = CreateConnection())
                {
                    using (var command = new SQLiteCommand(connection))
                    {
                        command.CommandText = "vacuum";
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (SQLiteException ex)
            {
                throw new DatabaseException(ex.Message);
            }
        }

        public void CreateDatabase()
        {
            if (!File.Exists(localDbPathManager.GetLocalDbPath()))
            {
                SQLiteConnection.CreateFile(localDbPathManager.GetLocalDbPath());

                try
                {
                    using (var connection = CreateConnection())
                    {
                        using (var command = new SQLiteCommand(connection))
                        {
                            command.CommandText =
                                "create table docs(" +
                                "doc_id integer primary key not null," +
                                "doc_title text not null," +
                                "doc_author text not null," +
                                "doc_subject text not null," +
                                "doc_keywords text," +
                                "doc_added text not null," +
                                "doc_notes text," +
                                "doc_pdf blob not null," +
                                "doc_category text," +
                                "doc_flag integer default 0 check(doc_flag = 0 or doc_flag = 1)," +
                                "doc_tax_year text," +
                                "doc_text_annotations text," +
                                "doc_text text);";
                            command.ExecuteNonQuery();
                            command.CommandText =
                                "create virtual table docs_index using fts5(" +
                                "doc_title," +
                                "doc_author," +
                                "doc_subject," +
                                "doc_keywords," +
                                "doc_added," +
                                "doc_notes," +
                                "doc_category," +
                                "doc_tax_year," +
                                "doc_text_annotations," +
                                "doc_text," +
                                "content='docs'," +
                                "content_rowid='doc_id'," +
                                "tokenize=porter);";
                            command.ExecuteNonQuery();
                            command.CommandText =
                                "create trigger docs_after_insert after insert on docs " +
                                "begin " +
                                "insert into docs_index(" +
                                "rowid," +
                                "doc_title," +
                                "doc_author," +
                                "doc_subject," +
                                "doc_keywords," +
                                "doc_added," +
                                "doc_notes," +
                                "doc_category," +
                                "doc_tax_year," +
                                "doc_text_annotations," +
                                "doc_text) " +
                                "values(" +
                                "new.doc_id," +
                                "new.doc_title," +
                                "new.doc_author," +
                                "new.doc_subject," +
                                "new.doc_keywords," +
                                "new.doc_added," +
                                "new.doc_notes," +
                                "new.doc_category," +
                                "new.doc_tax_year," +
                                "new.doc_text_annotations," +
                                "new.doc_text);" +
                                "end;";
                            command.ExecuteNonQuery();
                            command.CommandText =
                                "create trigger docs_before_update before update on docs " +
                                "begin " +
                                "delete from docs_index where rowid = old.doc_id;" +
                                "end;";
                            command.ExecuteNonQuery();
                            command.CommandText =
                                "create trigger docs_after_update after update on docs " +
                                "begin " +
                                "insert into docs_index(" +
                                "rowid," +
                                "doc_title," +
                                "doc_author," +
                                "doc_subject," +
                                "doc_keywords," +
                                "doc_added," +
                                "doc_notes," +
                                "doc_category," +
                                "doc_tax_year," +
                                "doc_text_annotations," +
                                "doc_text) " +
                                "values(" +
                                "new.doc_id," +
                                "new.doc_title," +
                                "new.doc_author," +
                                "new.doc_subject," +
                                "new.doc_keywords," +
                                "new.doc_added," +
                                "new.doc_notes," +
                                "new.doc_category," +
                                "new.doc_tax_year," +
                                "new.doc_text_annotations," +
                                "new.doc_text);" +
                                "end;";
                            command.ExecuteNonQuery();
                            command.CommandText =
                                "create trigger docs_before_delete before delete on docs " +
                                "begin " +
                                "delete from docs_index where rowid = old.doc_id;" +
                                "end;";
                            command.ExecuteNonQuery();
                        }
                    }
                }
                catch (SQLiteException ex)
                {
                    throw new DatabaseException(ex.Message);
                }
            }
        }

        public void UpgradeDatabase()
        {
            try
            {
                string sql;
                string result = null;
                sql = "select sql from sqlite_master where name = 'docs' " +
                    "and sql like '%autoincrement%'";

                using (var connection = CreateConnection())
                {
                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                result = reader.GetString(0);
                            }
                        }
                    }
                }

                if (result != null)
                {
                    result = null;
                    sql = "select name from sqlite_master where name = 'docs_after_delete'";                    

                    using (var connection = CreateConnection())
                    {
                        using (var command = new SQLiteCommand(sql, connection))
                        {
                            using (var reader = command.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    result = reader.GetString(0);
                                }
                            }
                        }
                    }

                    if (result is null)
                    {
                        using (var connection = CreateConnection())
                        {
                            using (var command = new SQLiteCommand(connection))
                            {
                                command.CommandText =
                                    "create trigger docs_after_delete after delete on docs " +
                                    "begin " +
                                    "update sqlite_sequence " +
                                    "set seq = (select max(doc_id) from docs) " +
                                    "where name = 'docs';" +
                                    "end;";
                                command.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
            catch (SQLiteException ex)
            {
                throw new DatabaseException(ex.Message);
            }
        }

        /// <summary>
        /// Creates a new <see cref="SQLiteConnection"/> instance.
        /// </summary>
        /// <returns>
        /// A new <see cref="SQLiteConnection"/> instance that is already opened.
        /// </returns>
        private SQLiteConnection CreateConnection()
        {
            return (SQLiteConnection)dbConnectionFactory.Create();
        }
    }
}
