using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace CustomControlForWinForms
{

    public class CustomTextBox : TextBox
    {
        protected const int WM_PASTE = 0x302;
        protected const int CTRL_C = 3;
        protected const int CTRL_V = 22;
        protected const int CTRL_X = 24;

        protected string prevValue = "";

        public string _actualValue = string.Empty;

        [Bindable(true)]
        public string ActualValue { get; set; }

        public bool ChangedValue { get { return prevValue != this.Text; } }
        protected override void WndProc(ref Message m)
        {
            const int WM_PAINT = 0x000F;
            base.WndProc(ref m);
            if (m.Msg == WM_PAINT && string.IsNullOrEmpty(this.Text) && string.IsNullOrEmpty(PlaceholderText) == false)
            {
                using (Graphics g = Graphics.FromHwnd(this.Handle))
                {   //テキストボックス内の適切な座標に描画
                    Rectangle rect = this.ClientRectangle;
                    rect.Offset(1, 1);
                    TextRenderer.DrawText(g, PlaceholderText, this.Font,
                        rect, SystemColors.ControlDark, TextFormatFlags.Top | TextFormatFlags.Left);
                }
            }
        }

        [Category("表示")]
        [DefaultValue("")]
        [Description("テキストが空の場合に表示する文字列です。")]
        [RefreshProperties(RefreshProperties.Repaint)]
        public string PlaceholderText { get; set; }

        private bool autoSize = true;
        [Browsable(true)]
        public new bool AutoSize
        {
            get { return autoSize; }
            set
            {
                autoSize = value;
                base.AutoSize = value;
            }
        }

        private string[] suggest = null;

        public string[] Suggest
        {
            get
            {
                return suggest;
            }
            set
            {
                if (value == null)
                {
                    this.AutoCompleteMode = AutoCompleteMode.None;
                }
                else
                {
                    this.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    this.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    var autoCompleteSource = new AutoCompleteStringCollection();

                    foreach (var str in value)
                    {
                        autoCompleteSource.Add(str);
                    }

                    this.AutoCompleteCustomSource = autoCompleteSource;
                }
            }
        }

        public bool EnableEnterAsTab { get; set; } = true;

        public string PrevValue { get { return prevValue; } }

        protected override void OnEnter(EventArgs e)
        {
            base.OnEnter(e);
            this.SetPrevValue();
        }

        public void LoadPrevValue()
        {
            this.Text = this.prevValue;
        }

        public void SetPrevValue()
        {
            this.prevValue = this.Text;
        }

        public void SetPrevValue(string value)
        {
            this.prevValue = value;
        }

        public void SetPrevValueThenSetValue(string value)
        {
            this.prevValue = this.Text;
            this.Text = value;
        }

        public void ClearPrevValueThenSetValue(string value)
        {
            this.prevValue = "";
            this.Text = value;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (EnableEnterAsTab && e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                this.FindForm().SelectNextControl(this, true, true, true, true);
            }
            else
            {
                base.OnKeyDown(e);
            }
        }

    }
}