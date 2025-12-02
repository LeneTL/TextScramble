using System.Linq;

namespace TekstTukling
{
    internal class Program
    {

        static void Main()
        {
            Console.WriteLine("Choose one option");
            Console.WriteLine("1. Reverse Text");
            Console.WriteLine("2. Change Text");
            string option = Console.ReadLine();
            OptionCheck(option);
        }

        static void OptionCheck(string option)
        {
            if (option == "1")
            {
                Console.WriteLine("you have chosen ReverseText");
                ReverseText();
            }
            else if (option == "2")
            {
                Console.WriteLine("you have chosen Change word");
                ChangeWord();
            }
            else
            {
                Console.WriteLine("That's not an option, please write 1 or 2");
                Main();
            }
        }


        static void ReverseText()
        {
            string text = WriteWord();
            char[] result;
            result = text.ToCharArray();
            Array.Reverse(result);
            Console.WriteLine(result);
        }

        static void ChangeWord()
        {
            string text = WriteWord();
            string result = text.Replace('e', 'a');
            Console.WriteLine(result);
        }

        static string WriteWord()
        {
            Console.WriteLine("Write in your sentence:");
            string word = Console.ReadLine();
            return word;
        }
    }
}
