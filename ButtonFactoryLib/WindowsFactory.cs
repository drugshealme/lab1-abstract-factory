namespace ButtonFactoryLib
{
    public class WindowsButton : Button
    {
        public override string Draw()
        {
            return "[Windows] кнопка: " + text;
        }
    }

    public class WindowsCheckBox : CheckBox
    {
        public override string Draw()
        {
            return "[Windows] прапорець: " + text;
        }
    }

    public class WindowsRadioButton : RadioButton
    {
        public override string Draw()
        {
            return "[Windows] перемикач: " + text;
        }
    }

    public class WindowsFactory : ButtonFactory
    {
        public override Button CreateButton()
        {
            return new WindowsButton();
        }

        public override CheckBox CreateCheckBox()
        {
            return new WindowsCheckBox();
        }

        public override RadioButton CreateRadioButton()
        {
            return new WindowsRadioButton();
        }
    }
}
