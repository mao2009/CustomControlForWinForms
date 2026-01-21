using System;
using System.Windows.Forms;

namespace CustomControlForWinForms
{

    public class DataGridViewCustomTextBoxColumn : DataGridViewColumn
    {
        public string[] Suggest { get; set; } = null;

        public bool Multiline
        {
            get
            {
                return this.DefaultCellStyle.WrapMode == DataGridViewTriState.True;
            }
            set
            {
                if (value)
                {
                    this.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                }
                else
                {
                    this.DefaultCellStyle.WrapMode = DataGridViewTriState.False;

                }
            }
        }


        public DataGridViewCustomTextBoxColumn() : base(new DataGridViewCustomTextBoxCell())
        {
        }

        public DataGridViewCustomTextBoxColumn(DataGridViewCell cellTemplate) : base(cellTemplate)
        {
        }

        public override object Clone()
        {
            var column = (DataGridViewCustomTextBoxColumn)base.Clone();
            column.Suggest = this.Suggest;
            column.Multiline = this.Multiline;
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
                if (!(value is DataGridViewCustomTextBoxCell))
                {
                    throw new InvalidCastException();
                }
                base.CellTemplate = value;
            }
        }
    }
    public class DataGridViewCustomTextBoxCell : DataGridViewTextBoxCell
    {

        public override void InitializeEditingControl(int rowIndex, object initialFormattedValue, DataGridViewCellStyle dataGridViewCellStyle)
        {
            base.InitializeEditingControl(rowIndex,
                initialFormattedValue, dataGridViewCellStyle);

            var textBox = this.DataGridView.EditingControl as DataGridViewCustomTextBoxEditingControl;
            if (textBox != null)
            {
                var text = initialFormattedValue as string;
                textBox.Text = text ?? "";
                var column = this.OwningColumn as DataGridViewCustomTextBoxColumn;
                if (column != null)
                {
                    textBox.Suggest = column.Suggest;
                }
            }
        }

        public override Type EditType
        {
            get
            {
                return typeof(DataGridViewCustomTextBoxEditingControl);
            }
        }
    }

    public class DataGridViewCustomTextBoxEditingControl : CustomTextBox, IDataGridViewEditingControl
    {
        DataGridView dataGridView;
        int rowIndex;
        bool valueChanged;

        //コンストラクタ
        public DataGridViewCustomTextBoxEditingControl()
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