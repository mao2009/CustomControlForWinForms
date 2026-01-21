using System.Collections.Generic;
using System.Windows.Forms;

namespace CustomControlForWinForms
{
    public class NumericAndAlphabetTextBox : ValidationTextBox
    {
        public NumericAndAlphabetTextBox()
        {
        }

        public NumericAndAlphabetTextBox(List<char> allowChars)
        {
            AddAllowedChars(allowChars);
        }

        protected override bool IsValidCharacter(char c)
        {
            if (char.IsLetterOrDigit(c))
            {
                return true;
            }

            return base.IsValidCharacter(c);
        }
    }
}