using Assignement2LoopsAndStringManipulation.Cinema;
using Helpers;
using static Helpers.ConsoleUI;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;
using System.Drawing;
using System.Runtime.ExceptionServices;

namespace Assignement2LoopsAndStringManipulation

{
    internal class Program
    {
        static void Main(string[] args)
        {
 
            do
            {
                Menu();

                string input = InputUtils.AskForString("Choose well:");

                uint age;
                uint groupSize;
                int groupPrice;
                

                switch (input)
                {
                    case "0":
                        Environment.Exit(0);
                        break;
                    case "1":
                        //Todo extrahera allt detta till en separat metod
                        age = InputUtils.AskForUint("Enter your age: ");
                        AgeCategory ageCategory = TicketCalculator.GetAgeCategory(age);
                        int price = TicketCalculator.GetTicketPrice(ageCategory);
                        Print($"{ageCategory} price: {price}");
                        break;
                    case "2":
                    //Todo, extrahera allt detta till en separat metod
                        groupSize = InputUtils.AskForUint("Enter number of visitors: ");
                        groupPrice= TicketCalculator.CalculateGroupPrice(groupSize);
                        Print($"Number of visitors: {groupSize}");
                        Print($"Total price: {groupPrice}");
                        break;
                    case "3":
                        RepeatPrintInput(input);
                        break;
                    case "4":
                        FindThirdWord();
                        break;
                    default:
                        Print("Invalid entry");
                        break;
                }

            } while (true);

        }

        private static void FindThirdWord()
        {
            bool success = false;
            do
            {
                string sentence = InputUtils.AskForString("Write a sentence with a least 3 words, press enter: ");
                string[] split = sentence.Split(' ');

                if(split.Length < 3)
                {
                    Print("Invalid, sentence must contain at least 3 words");
                }
                else
                {
                    Print($"The third word is:{split[2]}");
                    success = true;
                }

            } while (!success);
        }

        private static void Menu()
        {
            string menu =
            $"0.Exit{Environment.NewLine}" +
            $"1.Add visitor{Environment.NewLine}" +
            $"2.Group price{Environment.NewLine}" +
            $"3.Repeat 10 times{Environment.NewLine}" +
            $"4.Print the third word{Environment.NewLine}";

            Print(menu);
        }


        private static void RepeatPrintInput(string input)
        {
           string something = InputUtils.AskForString("Write something and press enter when done to se it repeated 10 times: ");

            for (int i = 0; i < 10; i++)
            {
                Console.Write($"{i + 1}.{something} ");
                
            }
            Console.WriteLine();
           
        }


    }
}
