using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace CustomControlForWinForms
{
    public abstract class ValidationTextBox : CustomTextBox
    {
        private readonly List<char> _allowedChars = new List<char>();

        public char[] DefaultAllowedChars { get; set; }

        protected ValidationTextBox()
        {
            base.ImeMode = ImeMode.Disable;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public new ImeMode ImeMode
        {
            get { return base.ImeMode; }
            set { base.ImeMode = value; }
        }

        public void AddAllowedChars(List<char> chars)
        {
            this._allowedChars.AddRange(chars);
        }

        protected override void OnCreateControl()
        {
            base.OnCreateControl();
            if (DefaultAllowedChars != null)
            {
                _allowedChars.AddRange(DefaultAllowedChars);
            }
        }

        protected override void WndProc(ref Message msg)
        {
            if (msg.Msg != WM_PASTE)
            {
                base.WndProc(ref msg);
                return;
            }

            var dataObject = Clipboard.GetDataObject();
            if (dataObject == null || !dataObject.GetDataPresent(DataFormats.Text))
            {
                base.WndProc(ref msg);
                return;
            }

            var pastedText = (string)dataObject.GetData(DataFormats.Text);

            foreach (var c in pastedText)
            {
                if (!IsValidCharacter(c))
                {
                    return; 
                }
            }

            base.WndProc(ref msg);
        }

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            base.OnKeyPress(e);

            var keyCode = (int)e.KeyChar;

            if (keyCode == CTRL_C || keyCode == CTRL_V || keyCode == CTRL_X)
            {
                e.Handled = false;
                return;
            }

            if (!IsValidCharacter(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        protected virtual bool IsValidCharacter(char c)
        {
            if (char.IsControl(c))
            {
                return true;
            }

            if (_allowedChars.Contains(c))
            {
                return true;
            }
            return false;
        }
    }
}
