using System;
using System.Windows.Forms;

namespace CustomControlForWinForms
{

    public class DataGridViewNumberTextBoxColumn : DataGridViewColumn
    {
        public bool IsDecimal { get; set; } = false;
        public bool AllowNegative { get; set; } = false;

        public string[] Suggest { get; set; } = null;


        public DataGridViewNumberTextBoxColumn() : base(new DataGridViewNumberTextBoxCell())
        {
        }

        public override object Clone()
        {
            var column = (DataGridViewNumberTextBoxColumn)base.Clone();
            column.IsDecimal = this.IsDecimal;
            column.AllowNegative = this.AllowNegative;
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
                if (!(value is DataGridViewNumberTextBoxCell))
                {
                    throw new InvalidCastException();
                }
                base.CellTemplate = value;
            }
        }
    }
    public class DataGridViewNumberTextBoxCell : DataGridViewTextBoxCell
    {
        public override void InitializeEditingControl(int rowIndex, object initialFormattedValue, DataGridViewCellStyle dataGridViewCellStyle)
        {
            base.InitializeEditingControl(rowIndex,
                initialFormattedValue, dataGridViewCellStyle);

            var textBox = this.DataGridView.EditingControl as DataGridViewNumberTextBoxEditingControl;
            if (textBox != null)
            {
                var text = initialFormattedValue as string;
                textBox.Text = text ?? "";
                var column = this.OwningColumn as DataGridViewNumberTextBoxColumn;
                if (column != null)
                {
                    textBox.Suggest = column.Suggest;
                    textBox.IsDecimal = column.IsDecimal;
                    textBox.AllowNegative = column.AllowNegative;
                }
            }
        }

        public override Type EditType
        {
            get
            {
                return typeof(DataGridViewNumberTextBoxEditingControl);
            }
        }
    }

    public class DataGridViewNumberTextBoxEditingControl : NumberTextBox, IDataGridViewEditingControl
    {
        DataGridView dataGridView;
        int rowIndex;
        bool valueChanged;

        //コンストラクタ
        public DataGridViewNumberTextBoxEditingControl()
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