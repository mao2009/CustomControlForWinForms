using System;
using System.Windows.Forms;

namespace CustomControlForWinForms
{

    public class DataGridViewNumericAndAlphabetTextBoxColumn : DataGridViewColumn
    {
        public char[] DefultAllowedChars { get; set; }
        public string[] Suggest { get; set; } = null;

        public DataGridViewNumericAndAlphabetTextBoxColumn() : base(new DataGridViewNumericAndAlphabetTextBoxCell())
        {
        }

        public override object Clone()
        {
            var column = (DataGridViewNumericAndAlphabetTextBoxColumn)base.Clone();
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
                if (!(value is DataGridViewNumericAndAlphabetTextBoxCell))
                {
                    throw new InvalidCastException();
                }
                base.CellTemplate = value;
            }
        }
    }
    public class DataGridViewNumericAndAlphabetTextBoxCell : DataGridViewTextBoxCell
    {
        public override void InitializeEditingControl(int rowIndex, object initialFormattedValue, DataGridViewCellStyle dataGridViewCellStyle)
        {
            base.InitializeEditingControl(rowIndex, initialFormattedValue, dataGridViewCellStyle);

            var textBox = this.DataGridView.EditingControl as DataGridViewNumericAndAlphabetTextBoxEditingControl;
            if (textBox != null)
            {
                var text = initialFormattedValue as string;
                textBox.Text = text ?? "";
                var column = this.OwningColumn as DataGridViewNumericAndAlphabetTextBoxColumn;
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
                return typeof(DataGridViewNumericAndAlphabetTextBoxEditingControl);
            }
        }
    }

    public class DataGridViewNumericAndAlphabetTextBoxEditingControl : NumericAndAlphabetTextBox, IDataGridViewEditingControl
    {
        DataGridView dataGridView;
        int rowIndex;
        bool valueChanged;

        //コンストラクタ
        public DataGridViewNumericAndAlphabetTextBoxEditingControl()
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