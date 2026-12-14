using ButtonFactoryLib;

namespace ButtonFactoryApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Виберіть ОС: 1 - Windows, 2 - Mac, 3 - Linux");
            string choice = Console.ReadLine();

            ButtonFactory factory;
            if (choice == "1")
                factory = new WindowsFactory();
            else if (choice == "2")
                factory = new MacFactory();
            else
                factory = new LinuxFactory();

            Button b = factory.CreateButton();
            CheckBox c = factory.CreateCheckBox();
            RadioButton r = factory.CreateRadioButton();

            Console.WriteLine(b.Draw());
            Console.WriteLine(c.Draw());
            Console.WriteLine(r.Draw());
            Console.ReadKey();
        }
    }
}
