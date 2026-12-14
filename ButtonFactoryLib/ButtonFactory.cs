namespace ButtonFactoryLib
{
    public abstract class Button
    {
        public string text = "OK";
        public abstract string Draw();
    }

    public abstract class CheckBox
    {
        public string text = "Запам'ятати мене";
        public abstract string Draw();
    }

    public abstract class RadioButton
    {
        public string text = "Варіант 1";
        public abstract string Draw();
    }

    public abstract class ButtonFactory
    {
        public abstract Button CreateButton();
        public abstract CheckBox CreateCheckBox();
        public abstract RadioButton CreateRadioButton();
    }
}
