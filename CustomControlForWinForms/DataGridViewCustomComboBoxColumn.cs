using System;
using System.Windows.Forms;

namespace CustomControlForWinForms
{

    public class DataGridViewCustomComboBoxColumn : DataGridViewComboBoxColumn
    {
        public DataGridViewCustomComboBoxColumn()
        {
        }

        public DataGridViewCustomComboBoxColumn(DataGridViewCell cellTemplate)
        {
        }

        public override object Clone()
        {
            var column = (DataGridViewCustomComboBoxColumn)base.Clone();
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
                if (!(value is DataGridViewCustomComboBoxCell))
                {
                    throw new InvalidCastException();
                }
                base.CellTemplate = value;
            }
        }
    }
    public class DataGridViewCustomComboBoxCell : DataGridViewComboBoxCell
    {
        public int SelectedIndex
        {
            get
            {
                using (var comboBox = this.DataGridView.EditingControl as DataGridViewCustomComboBoxEditingControl)
                {
                    if (comboBox == null)
                    {
                        return -1;

                    }
                    else
                    {
                        return comboBox.SelectedIndex;
                    }
                }
            }
            set
            {
                using (var comboBox = this.DataGridView.EditingControl as DataGridViewCustomComboBoxEditingControl)
                {
                    if (comboBox != null)
                    {
                        comboBox.SelectedIndex = value;
                    }
                }
            }
        }

        public object SelectedValue
        {
            get
            {
                using (var comboBox = this.DataGridView.EditingControl as DataGridViewCustomComboBoxEditingControl)
                {
                    if (comboBox == null)
                    {
                        return null;

                    }
                    else
                    {
                        return comboBox.SelectedValue;
                    }
                }
            }
            set
            {
                using (var comboBox = this.DataGridView.EditingControl as DataGridViewCustomComboBoxEditingControl)
                {
                    if (comboBox != null)
                    {
                        comboBox.SelectedValue = value;
                    }
                }
            }
        }

        public override void InitializeEditingControl(int rowIndex, object initialFormattedValue, DataGridViewCellStyle dataGridViewCellStyle)
        {
            base.InitializeEditingControl(rowIndex,
                initialFormattedValue, dataGridViewCellStyle);

            var comboBox = this.DataGridView.EditingControl as DataGridViewCustomComboBoxEditingControl;
            if (comboBox != null)
            {
                var text = initialFormattedValue as string;
                comboBox.Text = text ?? "";

                var column = this.OwningColumn as DataGridViewCustomComboBoxColumn;
                if (column != null)
                {
                    this.SelectedIndex = comboBox.SelectedIndex;
                }
            }
        }

        public override Type EditType
        {
            get
            {
                return typeof(DataGridViewCustomComboBoxEditingControl);
            }
        }
    }

    public class DataGridViewCustomComboBoxEditingControl : BorderedComboBox, IDataGridViewEditingControl
    {
        DataGridView dataGridView;
        int rowIndex;
        bool valueChanged;

        //コンストラクタ
        public DataGridViewCustomComboBoxEditingControl()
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
                    //this.TextAlign = HorizontalAlignment.Center;
                    break;
                case DataGridViewContentAlignment.BottomRight:
                case DataGridViewContentAlignment.MiddleRight:
                case DataGridViewContentAlignment.TopRight:
                    //this.TextAlign = HorizontalAlignment.Right;
                    break;
                default:
                    //this.TextAlign = HorizontalAlignment.Left;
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
           
        }

        public bool RepositionEditingControlOnValueChange
        {
            get
            {
                return false;
            }
        }
    }
}