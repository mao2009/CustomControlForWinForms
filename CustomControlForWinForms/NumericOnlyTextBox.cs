using System.Collections.Generic;
using System.Windows.Forms;

namespace CustomControlForWinForms
{

    public class NumericOnlyTextBox : ValidationTextBox
    {
        public NumericOnlyTextBox()
        {
        }

        public NumericOnlyTextBox(List<char> allowChars)
        {
            AddAllowedChars(allowChars);
        }

        protected override bool IsValidCharacter(char c)
        {
            if (char.IsDigit(c))
            {
                return true;
            }
            
            return base.IsValidCharacter(c);
        }
    }
}