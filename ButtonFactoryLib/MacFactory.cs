namespace ButtonFactoryLib
{
    public class MacButton : Button
    {
        public override string Draw()
        {
            return "[Mac] кнопка: " + text;
        }
    }

    public class MacCheckBox : CheckBox
    {
        public override string Draw()
        {
            return "[Mac] прапорець: " + text;
        }
    }

    public class MacRadioButton : RadioButton
    {
        public override string Draw()
        {
            return "[Mac] перемикач: " + text;
        }
    }

    public class MacFactory : ButtonFactory
    {
        public override Button CreateButton()
        {
            return new MacButton();
        }

        public override CheckBox CreateCheckBox()
        {
            return new MacCheckBox();
        }

        public override RadioButton CreateRadioButton()
        {
            return new MacRadioButton();
        }
    }
}
