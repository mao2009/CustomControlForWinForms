using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace CustomControlForWinForms
{
    public class CustomDataGridView : DataGridView
    {
        public bool AllowDeleteRow { get; set; }

        private bool _allowSort = false;

        [Browsable(true)]
        public new bool AutoGenerateColumns { get => base.AutoGenerateColumns; set => base.AutoGenerateColumns = value; }
        public bool AllowSort
        {
            get { return _allowSort; }
            set
            {
                _allowSort = value;
                foreach (DataGridViewColumn column in this.Columns)
                {
                    column.SortMode = _allowSort
                        ? DataGridViewColumnSortMode.Automatic
                        : DataGridViewColumnSortMode.NotSortable;
                }
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DataGridViewContextMenuManager ContextMenuManager { get; private set; }

        public CustomDataGridView()
        {
            ContextMenuManager = new DataGridViewContextMenuManager(this);
            ContextMenuManager.RemoveRowRequested += ContextMenuManager_RemoveRowRequested;
        }

        private void ContextMenuManager_RemoveRowRequested(object sender, EventArgs e)
        {
            if (ContextMenuManager.RightMouseRowIndex < 0 || ContextMenuManager.RightMouseRowIndex >= this.Rows.Count)
            {
                return;
            }

            var rowIndex = ContextMenuManager.RightMouseRowIndex;
            if (MessageBox.Show($"{rowIndex + 1}行目を削除しますか?", "確認", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                this.EndEdit();
                if (!this.Rows[rowIndex].IsNewRow)
                {
                    this.Rows.RemoveAt(rowIndex);
                }
            }
        }

        [System.Security.Permissions.UIPermission(
        System.Security.Permissions.SecurityAction.Demand,
        Window = System.Security.Permissions.UIPermissionWindow.AllWindows)]
        protected override bool ProcessDialogKey(Keys keyData)
        {
            if ((keyData & Keys.KeyCode) == Keys.Enter)
            {
                return this.ProcessTabKey(keyData);
            }
            return base.ProcessDialogKey(keyData);
        }

        [System.Security.Permissions.SecurityPermission(
            System.Security.Permissions.SecurityAction.Demand,
            Flags = System.Security.Permissions.SecurityPermissionFlag.UnmanagedCode)]
        protected override bool ProcessDataGridViewKey(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                return this.ProcessTabKey(e.KeyCode);
            }
            return base.ProcessDataGridViewKey(e);
        }

        protected override void OnCellEnter(DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            this.ClearSelection();
            var column = this.Columns[e.ColumnIndex];

            if (column.ReadOnly && column.Visible)
            {
                return;
            }

            this.BeginEdit(false);
            base.OnCellEnter(e);
        }

        protected override void OnUserDeletingRow(DataGridViewRowCancelEventArgs e)
        {
            base.OnUserDeletingRow(e);

            if (MessageBox.Show($"{e.Row.Index + 1}行目を削除しますか?", "確認", MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                e.Cancel = true;
            }
        }
        protected override void OnCellFormatting(DataGridViewCellFormattingEventArgs e)
        {
            base.OnCellFormatting(e);

            if ((e.RowIndex < 0) || (e.ColumnIndex < 0)) return;

            var column = this.Columns[e.ColumnIndex];
            if (column == null) return;

            var bindTree = column.DataPropertyName.Split('.');

            try
            {
                var bindRow = this.Rows[e.RowIndex].DataBoundItem;

                if (bindTree.Length <= 1 || bindRow == null) return;

                object newBind = bindRow;

                foreach (var item in bindTree)
                {
                    var property = newBind.GetType().GetProperty(item);
                    if (property == null) return;
                    newBind = property.GetValue(newBind);
                    if (newBind == null) return;
                }

                if (newBind == null) return;
                e.Value = newBind;
            }
            catch (IndexOutOfRangeException)
            {
                // 削除時に発生するエラーを無視
                return;
            }
        }

        public void RemoveCurrentRow()
        {
            if (this.CurrentRow == null || this.CurrentRow.IsNewRow) return;
            
            var rowIndex = this.CurrentRow.Index;
            if (MessageBox.Show($"{rowIndex + 1}行目を削除しますか?", "確認", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                this.Rows.RemoveAt(rowIndex);
            }
        }

        public void ClearRows()
        {
            this.EndEdit();
            this.Rows.Clear();
        }

        public DataGridViewRow NewRow()
        {
            var row = new DataGridViewRow();
            row.CreateCells(this);
            return row;
        }

        public void AddNewRow(Action<DataGridViewRow> action)
        {
            var row = this.NewRow();
            action(row);
            this.Rows.Add(row);

            var e = new DataGridViewRowsAddedEventArgs(row.Index, this.RowCount);
            this.OnRowsAdded(e);
        }

        public object CurrentRowValue(int columnIndex)
        {
            return this.CurrentRow.Cells[columnIndex].Value;
        }

        public T CurrentRowValue<T>(int columnIndex)
        {
            var t = typeof(T);
            var value = this.CurrentRow?.Cells[columnIndex]?.Value?.ToString();

            if (value == null) return default(T);

            if (t == typeof(int))
            {
                int.TryParse(value, out int result);
                return (T)(object)result;
            }
            else if (t == typeof(decimal))
            {
                decimal.TryParse(value, out decimal result);
                return (T)(object)result;
            }
            else if (t == typeof(string))
            {
                return (T)(object)value;
            }

            return (T)this.CurrentRow.Cells[columnIndex].Value;
        }

        private bool _autoRowHeightWithHeader = false;

        [Browsable(true)]
        public bool AutoRowHeightWithHeader
        {
            get
            {
                foreach (DataGridViewRow row in this.Rows)
                {
                    row.Height = this.ColumnHeadersHeight;
                }
                return _autoRowHeightWithHeader;
            }
            set { _autoRowHeightWithHeader = value; }
        }

        private void ChangeRowHeithWithHeader(int rowIndex)
        {
            if (AutoRowHeightWithHeader)
            {
                this.Rows[rowIndex].Height = this.ColumnHeadersHeight;
            }
        }

        protected override void OnRowsAdded(DataGridViewRowsAddedEventArgs e)
        {
            base.OnRowsAdded(e);
            ChangeRowHeithWithHeader(e.RowIndex);
        }

        private void InitializeComponent()
        {
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // CustomDataGridView
            // 
            this.RowTemplate.Height = 21;
            this.ColumnAdded += new System.Windows.Forms.DataGridViewColumnEventHandler(this.CustomDataGridView_ColumnAdded);
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);
        }

        private void CustomDataGridView_ColumnAdded(object sender, DataGridViewColumnEventArgs e)
        {
            var column = (DataGridViewColumn)sender;
            if (!AllowSort)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        protected override void OnDataError(bool displayErrorDialogIfNoHandler, DataGridViewDataErrorEventArgs e)
        {
            if (e.Exception is FormatException)
            {
                var defaultValue = this.Columns[e.ColumnIndex].DefaultCellStyle.DataSourceNullValue;
                this[e.ColumnIndex, e.RowIndex].Value = defaultValue;
                base.OnDataError(false, e);
                e.Cancel = false;
                return;
            }
            base.OnDataError(displayErrorDialogIfNoHandler, e);
        }
    }
}