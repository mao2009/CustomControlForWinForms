using System;
using System.Windows.Forms;

namespace CustomControlForWinForms
{

    public class DataGridViewNumericOnlyTextBoxColumn : DataGridViewColumn
    {
        public char[] DefultAllowedChars { get; set; }

        public string[] Suggest { get; set; } = null;

        public DataGridViewNumericOnlyTextBoxColumn() : base(new DataGridViewNumericOnlyTextBoxCell())
        {
        }

        public override object Clone()
        {
            var column = (DataGridViewNumericOnlyTextBoxColumn)base.Clone();
            column.DefultAllowedChars = this.DefultAllowedChars;
            column.Suggest = this.Suggest;
            return column;
        }

        public override DataGridViewCell CellTemplate
        {
            get
            {
                return base.CellTemplate;
            }
            set
            {
                if (!(value is DataGridViewNumericOnlyTextBoxCell))
                {
                    throw new InvalidCastException();
                }
                base.CellTemplate = value;
            }
        }
    }
    public class DataGridViewNumericOnlyTextBoxCell : DataGridViewTextBoxCell
    {
        public override void InitializeEditingControl(int rowIndex, object initialFormattedValue, DataGridViewCellStyle dataGridViewCellStyle)
        {
            base.InitializeEditingControl(rowIndex, initialFormattedValue, dataGridViewCellStyle);

            var textBox = this.DataGridView.EditingControl as DataGridViewNumericOnlyTextBoxEditingControl;
            if (textBox != null)
            {
                var text = initialFormattedValue as string;
                textBox.Text = text ?? "";
                var column = this.OwningColumn as DataGridViewNumericOnlyTextBoxColumn;
                if (column != null)
                {
                    textBox.DefultAllowedChars = column.DefultAllowedChars;
                    textBox.Suggest = column.Suggest;
                }
            }
        }

        public override Type EditType
        {
            get
            {
                return typeof(DataGridViewNumericOnlyTextBoxEditingControl);
            }
        }
    }

    public class DataGridViewNumericOnlyTextBoxEditingControl : NumericOnlyTextBox, IDataGridViewEditingControl
    {
        DataGridView dataGridView;
        int rowIndex;
        bool valueChanged;

        //コンストラクタ
        public DataGridViewNumericOnlyTextBoxEditingControl()
        {
            this.TabStop = false;
        }

        public object GetEditingControlFormattedValue(
            DataGridViewDataErrorContexts context)
        {
            return this.Text;
        }

        public object EditingControlFormattedValue
        {
            get
            {
                return this.GetEditingControlFormattedValue(DataGridViewDataErrorContexts.Formatting);
            }
            set
            {
                this.Text = (string)value;
            }
        }

        public void ApplyCellStyleToEditingControl(DataGridViewCellStyle dataGridViewCellStyle)
        {
            this.Font = dataGridViewCellStyle.Font;
            this.ForeColor = dataGridViewCellStyle.ForeColor;
            this.BackColor = dataGridViewCellStyle.BackColor;
            switch (dataGridViewCellStyle.Alignment)
            {
                case DataGridViewContentAlignment.BottomCenter:
                case DataGridViewContentAlignment.MiddleCenter:
                case DataGridViewContentAlignment.TopCenter:
                    this.TextAlign = HorizontalAlignment.Center;
                    break;
                case DataGridViewContentAlignment.BottomRight:
                case DataGridViewContentAlignment.MiddleRight:
                case DataGridViewContentAlignment.TopRight:
                    this.TextAlign = HorizontalAlignment.Right;
                    break;
                default:
                    this.TextAlign = HorizontalAlignment.Left;
                    break;
            }
        }

        public DataGridView EditingControlDataGridView
        {
            get
            {
                return this.dataGridView;
            }
            set
            {
                this.dataGridView = value;
            }
        }

        public int EditingControlRowIndex
        {
            get
            {
                return this.rowIndex;
            }
            set
            {
                this.rowIndex = value;
            }
        }

        public bool EditingControlValueChanged
        {
            get
            {
                return this.valueChanged;
            }
            set
            {
                this.valueChanged = value;
            }
        }

        public bool EditingControlWantsInputKey(Keys keyData, bool dataGridViewWantsInputKey)
        {
            switch (keyData & Keys.KeyCode)
            {
                case Keys.Right:
                case Keys.End:
                case Keys.Left:
                case Keys.Home:
                    return true;
                default:
                    return !dataGridViewWantsInputKey;
            }
        }

        public Cursor EditingPanelCursor
        {
            get
            {
                return base.Cursor;
            }
        }

        public void PrepareEditingControlForEdit(bool selectAll)
        {
            if (selectAll)
            {
                this.SelectAll();
            }
            else
            {
                this.SelectionStart = this.TextLength;
            }
        }

        public bool RepositionEditingControlOnValueChange
        {
            get
            {
                return false;
            }
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);

            this.valueChanged = true;
            this.dataGridView.NotifyCurrentCellDirty(true);
        }
    }
}