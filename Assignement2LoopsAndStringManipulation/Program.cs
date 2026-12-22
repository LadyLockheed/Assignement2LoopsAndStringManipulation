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

                string selectedMenuOption = InputUtils.AskForString("Choose well:");

                switch (selectedMenuOption)
                {
                    case "0":
                        Environment.Exit(0);
                        break;
                    case "1":
                        ShowTicketPrice();
                        break;
                    case "2":
                        ShowGroupPrice();
                        break;
                    case "3":
                        //TODO
                        //Worst name ever, change.
                        RepeatPrintInput();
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

        //Print price based on age input
        private static void ShowTicketPrice()
        {
            uint age = InputUtils.AskForUint("Enter your age: ");
            AgeCategory ageCategory = TicketCalculator.GetAgeCategory(age);
            int price = TicketCalculator.GetTicketPrice(ageCategory);
            Print($"{ageCategory} price: {price}");
        }

       //Print groupprice based on groupsize and age of group memmberd
        private static void ShowGroupPrice()
        {
            uint groupSize = InputUtils.AskForUint("Enter number of visitors: ");
            int groupPrice = TicketCalculator.CalculateGroupPrice(groupSize);
            Print($"Number of visitors: {groupSize}");
            Print($"Total price: {groupPrice}");
        }

       //Prints input 10 times
        private static void RepeatPrintInput()
        {
            string something = InputUtils.AskForString("Write something and press enter when done to se it repeated 10 times: ");

            for (int i = 0; i < 10; i++)
            {
                Console.Write($"{i + 1}.{something} ");

            }
            Console.WriteLine();
        }

        //Prints third word of input sentence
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


        //TODO
        //Add children below 5 years and senior above 100 years = tickets are free
        //Handle multiple spaces in RepeatPrintInput, btw, worst name, need to change it

    }
}
