using System;
using System.Linq;
using System.Windows.Forms;

namespace CustomControlForWinForms
{
    public class DataGridViewContextMenuManager
    {
        private readonly CustomDataGridView _dataGridView;
        
        public int RightMouseColumnIndex { get; private set; } = -1;
        public int RightMouseRowIndex { get; private set; } = -1;

        public event EventHandler AddRowAbove;
        public event EventHandler AddRowBelow;
        public event EventHandler MoveRowUp;
        public event EventHandler MoveRowDown;
        
        internal event EventHandler<EventArgs> RemoveRowRequested;

        public DataGridViewContextMenuManager(CustomDataGridView dataGridView)
        {
            _dataGridView = dataGridView;
            _dataGridView.MouseClick += OnMouseClick;
        }

        private void OnMouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right)
            {
                return;
            }

            var hitTestInfo = _dataGridView.HitTest(e.X, e.Y);
            RightMouseColumnIndex = hitTestInfo.ColumnIndex;
            RightMouseRowIndex = hitTestInfo.RowIndex;

            SelectRowByRightClick(RightMouseColumnIndex, RightMouseRowIndex);
            ShowRightMouseButtonMenu(e.X, e.Y);
        }

        private void SelectRowByRightClick(int columnIndex, int rowIndex)
        {
            if (_dataGridView.Rows.Count == 0 || rowIndex < 0) return;

            int colIdx = columnIndex < 0 ? GetFirstVisibleColumnIndex() : columnIndex;
            
            if (colIdx < 0) return;

            try
            {
                _dataGridView.CurrentCell = _dataGridView[colIdx, rowIndex];
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Error selecting cell on right-click: {ex.Message}");
            }
        }

        private int GetFirstVisibleColumnIndex()
        {
            return _dataGridView.Columns.Cast<DataGridViewColumn>().FirstOrDefault(c => c.Visible)?.Index ?? -1;
        }

        private void ShowRightMouseButtonMenu(int x, int y)
        {
            if (RightMouseRowIndex < 0 || _dataGridView.Rows[RightMouseRowIndex].IsNewRow)
            {
                 return;
            }

            if (RightMouseColumnIndex != -1) return;

            var menu = new ContextMenuStrip();
            if (AddRowAbove != null)
            {
                menu.Items.Add("上に行を追加", null, AddRowAbove);
            }

            if (AddRowBelow != null)
            {
                menu.Items.Add("下に行を追加", null, AddRowBelow);
            }

            if (MoveRowUp != null)
            {
                menu.Items.Add("上に行を移動", null, MoveRowUp);
            }

            if (MoveRowDown != null)
            {
                menu.Items.Add("下に行を移動", null, MoveRowDown);
            }

            if (_dataGridView.AllowDeleteRow)
            {
                menu.Items.Add("削除", null, OnRemoveRowClicked);
            }

            if (menu.Items.Count > 0)
            {
                menu.Show(_dataGridView, x, y);
            }
        }
        
        private void OnRemoveRowClicked(object sender, EventArgs e)
        {
            RemoveRowRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
