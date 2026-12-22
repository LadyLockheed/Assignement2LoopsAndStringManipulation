using Helpers;
using System.ComponentModel.DataAnnotations;
using System.Drawing;

namespace Assignement2LoopsAndStringManipulation

{
    internal class Program
    {
        static void Main(string[] args)
        {
            //TODO
            //flytta alla console.writeline till nån metod nånstans
            Console.WriteLine("Choose well");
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
                        age = InputUtils.AskForUint("Enter your age: ");
                        AgeCategory ageCategory = TicketCalculator.GetAgeCategory(age);
                        int price = TicketCalculator.GetTicketPrice(ageCategory);

                        Console.WriteLine($"{ageCategory} price: {price}");
                   
                        break;
                    case "2":
                        groupSize = InputUtils.AskForUint("Enter number of visitors: ");
                        groupPrice= TicketCalculator.CalculateGroupPrice(groupSize);
                        Console.WriteLine($"Number of visitors: {groupSize}");
                        Console.WriteLine($"Total price: {groupPrice}");
                        break;
                    default:
                        Console.WriteLine("Invalid entry");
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
            $"3.Repeat 10 times{Environment.NewLine}";

            Console.WriteLine(menu);
        }

       
    }
}
