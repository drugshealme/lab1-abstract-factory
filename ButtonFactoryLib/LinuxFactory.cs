namespace ButtonFactoryLib
{
    public class LinuxButton : Button
    {
        public override string Draw()
        {
            return "[Linux] кнопка: " + text;
        }
    }

    public class LinuxCheckBox : CheckBox
    {
        public override string Draw()
        {
            return "[Linux] прапорець: " + text;
        }
    }

    public class LinuxRadioButton : RadioButton
    {
        public override string Draw()
        {
            return "[Linux] перемикач: " + text;
        }
    }

    public class LinuxFactory : ButtonFactory
    {
        public override Button CreateButton()
        {
            return new LinuxButton();
        }

        public override CheckBox CreateCheckBox()
        {
            return new LinuxCheckBox();
        }

        public override RadioButton CreateRadioButton()
        {
            return new LinuxRadioButton();
        }
    }
}
