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

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace PDFKeeper.WinForms.Components
{
    public partial class SuggestionComboBox : ComboBox
    {
        private List<object> sourceItems;
        private ListBox list;
        private ToolStripDropDown popup;
        private Font boldFont;
        private string currentQuery = string.Empty;
        private bool updating;
        private bool userNavigatedList;
        private readonly int DropdownVerticalPadding = 0; // Adjust for desired line spacing

        public SuggestionComboBox()
        {
            InitializeComponent();
            InitializePopup();
        }

        public SuggestionComboBox(IContainer container)
        {
            container.Add(this);

            InitializeComponent();
            InitializePopup();
        }

        /// <summary>
        /// Initializes the suggestion popup by configuring the auto-complete mode, setting up the
        /// list box click event handler, and adding the list box to the popup's items.
        /// </summary>
        private void InitializePopup()
        {
            AutoCompleteMode = AutoCompleteMode.None;
            sourceItems = new List<object>();

            list = new ListBox
            {
                BorderStyle = BorderStyle.None,
                IntegralHeight = false,
                TabStop = false,
                DrawMode = DrawMode.OwnerDrawFixed
            };

            list.Click += OnListClick;
            list.DrawItem += OnListDrawItem;

            popup = new ToolStripDropDown
            {
                Padding = Padding.Empty,
                AutoClose = false
            };

            popup.Items.Add(new ToolStripControlHost(list)
            {
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                AutoSize = false
            });

            SyncListFont();
        }

        protected override void OnDropDown(EventArgs e)
        {
            HidePopup();
            base.OnDropDown(e);
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);

            if (list != null)
            {
                SyncListFont();
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (popup.Visible)
            {
                if (e.KeyCode == Keys.Down)
                {
                    userNavigatedList = true;
                    list.SelectedIndex = Clamp(list.SelectedIndex + 1, 0, list.Items.Count - 1);
                    e.Handled = true;
                }
                else if (e.KeyCode == Keys.Up)
                {
                    userNavigatedList = true;
                    list.SelectedIndex = Clamp(list.SelectedIndex - 1, 0, list.Items.Count - 1);
                    e.Handled = true;
                }
                else if (e.KeyCode == Keys.Enter)
                {
                    Commit();
                    e.Handled = true;
                }
                else if (e.KeyCode == Keys.Escape)
                {
                    HidePopup();
                    e.Handled = true;
                }
            }

            base.OnKeyDown(e);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);

            if (!popup.Bounds.Contains(Cursor.Position) && !list.Focused)
            {
                HidePopup();
            }
        }

        protected override void OnTextUpdate(EventArgs e)
        {
            base.OnTextUpdate(e);

            if (!updating)
            {
                var query = Text.Trim();
                currentQuery = query;

                if (query.Length == 0)
                {
                    HidePopup();
                }
                else
                {
                    EnsureSourceItems();
                    list.BeginUpdate();
                    list.Items.Clear();
                    list.DisplayMember = DisplayMember;
                    list.ValueMember = ValueMember;

                    foreach (object item in sourceItems)
                    {
                        if (IsLooseMatch(GetItemText(item), query))
                        {
                            list.Items.Add(item);
                        }
                    }

                    list.EndUpdate();

                    if (list.Items.Count == 0)
                    {
                        HidePopup();
                    }
                    else
                    {
                        list.Font = Font;
                        var width = Math.Max(Width, DropDownWidth);
                        var maxVisibleRows = Math.Max(1, 220 / list.ItemHeight);
                        var visibleRows = Math.Min(list.Items.Count, maxVisibleRows);
                        var listHeight = visibleRows * list.ItemHeight;
                        list.Size = new Size(width, listHeight);
                        popup.Items[0].Size = new Size(width, listHeight);
                        popup.Size = popup.GetPreferredSize(Size.Empty);
                        userNavigatedList = false;
                        list.SelectedIndex = 0;
                        popup.Show(PointToScreen(new Point(0, Height)));
                    }
                }
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (popup.Visible && (keyData & Keys.KeyCode) == Keys.Tab)
            {
                if (userNavigatedList)
                {
                    Commit();
                }
                else
                {
                    HidePopup();
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        /// <summary>
        /// Raises the <see cref="SelectionChangeCommitted"/> event when the user clicks on an
        /// item in the suggestion list. This method commits the selected item to the combo box
        /// and hides the suggestion popup.
        /// </summary>
        /// <param name="sender">
        /// The source of the event.
        /// </param>
        /// <param name="e">
        /// The event data.
        /// </param>
        private void OnListClick(object sender, EventArgs e)
        {
            Commit();
        }

        /// <summary>
        /// Raises the <see cref="DrawItem"/> event for each item in the suggestion list. This
        /// method draws the item text with matched characters highlighted in bold font. The
        /// comparison is case-insensitive and uses a loose matching algorithm, where all
        /// characters in the query must appear in the candidate string in the same order, but not
        /// necessarily consecutively.
        /// </summary>
        /// <param name="sender">
        /// The source of the event.
        /// </param>
        /// <param name="e">
        /// The event data.
        /// </param>
        private void OnListDrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index >= 0 && e.Index < list.Items.Count)
            {
                e.DrawBackground();
                var text = GetItemText(list.Items[e.Index]);
                var isMatch = GetLooseMatchMask(text, currentQuery);
                var regularFont = e.Font ?? Font;
                var boldFontInternal = boldFont ?? regularFont;
                Color foreColor = (e.State & DrawItemState.Selected) == DrawItemState.Selected
                    ? SystemColors.HighlightText
                    : list.ForeColor;
                var x = e.Bounds.X + 2;
                var y = e.Bounds.Y + Math.Max(0, (e.Bounds.Height - regularFont.Height) / 2);
                var flags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;

                for (int i = 0; i < text.Length; i++)
                {
                    var ch = text[i].ToString();
                    var segmentFont = isMatch[i] ? boldFontInternal : regularFont;
                    var charSize = TextRenderer.MeasureText(
                        e.Graphics,
                        ch,
                        segmentFont,
                        Size.Empty,
                        flags);
                    TextRenderer.DrawText(
                        e.Graphics,
                        ch,
                        segmentFont,
                        new Point(x, y),
                        foreColor, flags);
                    x += charSize.Width;
                }

                e.DrawFocusRectangle();
            }
        }

        /// <summary>
        /// Commits the currently selected item in the suggestion list to the combo box. If
        /// there is no selected item, this method does nothing. After committing the selection,
        /// the suggestion popup is hidden and the <see cref="SelectionChangeCommitted"/> event is
        /// raised.
        /// </summary>
        private void Commit()
        {
            if (list.SelectedItem != null)
            {
                updating = true;

                try
                {
                    SelectedItem = list.SelectedItem;
                    Text = GetItemText(list.SelectedItem);
                    SelectionStart = Text.Length;
                    HidePopup();
                    OnSelectionChangeCommitted(EventArgs.Empty);
                }
                finally
                {
                    updating = false;
                }
            }
        }

        /// <summary>
        /// Ensures that the source items for the <see cref="SuggestionComboBox"/> are populated.
        /// If the source items are empty and the combo box has items, this method copies the items
        /// from the combo box to the source items list.
        /// </summary>
        private void EnsureSourceItems()
        {
            if (Items.Count == 0)
            {
                sourceItems.Clear();
            }
            else if (sourceItems.Count != Items.Count)
            {
                sourceItems.Clear();
                foreach (object item in Items)
                {
                    sourceItems.Add(item);
                }
            }
        }

        /// <summary>
        /// Hides the suggestion popup if it is currently visible. If the popup is not visible,
        /// this method does nothing.
        /// </summary>
        private void HidePopup()
        {
            if (popup.Visible)
            {
                popup.Close();
            }
        }

        /// <summary>
        /// Sets the source items for the <see cref="SuggestionComboBox"/>. The source items are
        /// used to generate suggestions based on the user's input.
        /// </summary>
        /// <param name="items">
        /// The items to set as the source for suggestions.
        /// </param>
        public void SetSourceItems(IEnumerable<object> items)
        {
            sourceItems.Clear();
            sourceItems.AddRange(items);
            updating = true;
            
            try
            {
                BeginUpdate();
                Items.Clear();
                Items.AddRange(sourceItems.ToArray());
                EndUpdate();
            }
            finally
            {
                updating = false;
            }
        }

        /// <summary>
        /// Synchronizes the font of the suggestion list with the font of the combo box. This
        /// method ensures that the suggestion list uses the same font as the combo box, and it
        /// also creates a bold version of the font for highlighting matched characters in the
        /// suggestions.
        /// </summary>
        private void SyncListFont()
        {
            list.Font = Font;
            var oldBold = boldFont;
            boldFont = new Font(Font, FontStyle.Bold);
            oldBold?.Dispose();
            var textHeight = Math.Max(
                TextRenderer.MeasureText("Ag", Font).Height,
                Math.Max(Font.Height, boldFont.Height));
            list.ItemHeight = textHeight + DropdownVerticalPadding;
        }

        /// <summary>
        /// Returns the specified value clamped to the range defined by the specified minimum and
        /// maximum values.
        /// </summary>
        /// <param name="value">
        /// The value to clamp.
        /// </param>
        /// <param name="min">
        /// The minimum value.
        /// </param>
        /// <param name="max">
        /// The maximum value.
        /// </param>
        /// <returns>
        /// The clamped value.
        /// </returns>
        private static int Clamp(int value, int min, int max)
        {
            if (value < min)
            {
                return min;
            }

            if (value > max)
            {
                return max;
            }

            return value;
        }

        /// <summary>
        /// Gets a boolean mask indicating which characters in the candidate string match the
        /// characters in the query string in a loose match. A loose match means that all
        /// characters in the query appear in the candidate in the same order, but not necessarily
        /// consecutively. The comparison is case-insensitive.
        /// </summary>
        /// <param name="candidate">
        /// The string to search within.
        /// </param>
        /// <param name="query">
        /// The string to search for.
        /// </param>
        /// <returns>
        /// An array of booleans indicating which characters in the candidate string match the
        /// characters in the query string.
        /// </returns>
        private static bool[] GetLooseMatchMask(string candidate, string query)
        {
            var q = 0;
            var mask = new bool[candidate.Length];
            
            for (int i = 0; i < candidate.Length && q < query.Length; i++)
            {
                if (char.ToLowerInvariant(candidate[i]) == char.ToLowerInvariant(query[q]))
                {
                    mask[i] = true;
                    q++;
                }
            }

            return mask;
        }

        /// <summary>
        /// Determines whether the candidate string loosely matches the query string. A loose
        /// match means that all characters in the query appear in the candidate in the same order,
        /// but not necessarily consecutively. The comparison is case-insensitive.
        /// </summary>
        /// <param name="candidate">
        /// The string to search within.
        /// </param>
        /// <param name="query">
        /// The string to search for.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the query is found within the candidate string;
        /// otherwise, <see langword="false"/>.
        /// </returns>
        private static bool IsLooseMatch(string candidate, string query)
        {
            var q = 0;

            for (int i = 0; i < candidate.Length && q < query.Length; i++)
            {
                if (char.ToLowerInvariant(candidate[i]) == char.ToLowerInvariant(query[q]))
                {
                    q++;
                }
            }

            return q == query.Length;
        }
    }
}
