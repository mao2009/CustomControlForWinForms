using System.Drawing;
using System.Windows.Forms;

namespace CustomControlForWinForms
{
    public class BorderedComboBox : ComboBox
    {
        private const int WM_PAINT = 0x000F;

        public BorderedComboBox()
        {
            this.FlatStyle = FlatStyle.Flat;
            this.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        protected override void WndProc(ref Message m)
        {
            switch (m.Msg)
            {
                case WM_PAINT:
                    base.WndProc(ref m);
                    DrawRectangle();
                    break;

                default:
                    base.WndProc(ref m);
                    break;
            }
        }

        protected void DrawRectangle()
        {
            Graphics g = this.CreateGraphics();
            Rectangle rect = this.ClientRectangle;
            var framePen = new Pen(this.BorderColor);
            try
            {
                g.DrawRectangle(framePen, rect.X, rect.Y, rect.Width - 1, rect.Height - 1);
            }
            finally
            {
                framePen.Dispose();
            }
        }

        private Color borderColor = System.Drawing.SystemColors.ControlText;


        public Color BorderColor
        {
            get { return borderColor; }
            set { this.borderColor = value; }
        }

        public bool EnableEnterAsTab { get; set; } = true;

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
