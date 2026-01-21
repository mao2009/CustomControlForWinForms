using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace CustomControlForWinForms
{
    public static class StringExtensions
    {
        public static bool IsNumeric(this string self)
        {
            return Decimal.TryParse(self, out _);
        }
    }

    public class NumberTextBox : CustomTextBox
    {
        public bool AllowNegative { get; set; } = false;

        public bool IsDecimal { get; set; } = false;

        public NumberTextBox()
        {
            base.ImeMode = ImeMode.Disable;
        }

        protected override void WndProc(ref Message msg)
        {
            if (msg.Msg != WM_PASTE)
            {
                base.WndProc(ref msg);
                return;
            }

            var dataObjet = Clipboard.GetDataObject();
            if (dataObjet == null || !dataObjet.GetDataPresent(DataFormats.Text))
            {
                base.WndProc(ref msg);
                return;
            }

            var data = (string)dataObjet.GetData(DataFormats.Text);

            if (data.IsNumeric())
            {
                base.WndProc(ref msg);
            }
            else
            {
                return;
            }
        }

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            base.OnKeyPress(e);


            // 制御文字は入力可
            if (char.IsControl(e.KeyChar))
            {
                e.Handled = false;
                return;
            }

            // 数字(0-9)は入力可
            if (char.IsDigit(e.KeyChar))
            {
                // キャレットがマイナスより前の場合は入力不可
                if (this.SelectionStart <= this.Text.IndexOf('-')
                    && this.SelectedText.IndexOf('-') < 0)
                {
                    e.Handled = true;
                    return;
                }

                e.Handled = false;
                return;
            }

            // 小数点は１つだけ入力可
            if (e.KeyChar == '.' && IsDecimal)
            {
                // キャレットがマイナスより前の場合は入力不可
                if (this.SelectionStart <= this.Text.IndexOf('-')
                    && this.SelectedText.IndexOf('-') < 0)
                {
                    e.Handled = true;
                    return;
                }

                if (this.Text.IndexOf('.') < 0)
                {
                    // 複数のピリオド入力はNG
                    e.Handled = false;
                    return;
                }
            }

            // マイナスが先頭場合のみ入力可
            if (e.KeyChar == '-' && AllowNegative)
            {
                if ((this.Text.IndexOf('-') < 0 && this.SelectionStart == 0)
                    || this.SelectedText.IndexOf('-') >= 0)
                {
                    e.Handled = false;
                    return;
                }
            }

            e.Handled = true;
        }
    }
}
