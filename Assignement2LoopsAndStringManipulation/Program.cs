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
               

                string input = InputUtils.AskForString($"0.Exit{Environment.NewLine}1.Add visitor{Environment.NewLine}2.Group price{Environment.NewLine}");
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
                        AgeCategory ageCategory = GetAgeCategory(age);
                        int price = GetTicketPrice(ageCategory);

                        Console.WriteLine($"{ageCategory} price: {price}");
                   
                        break;
                    case "2":
                        groupSize = InputUtils.AskForUint("Enter number of visitors: ");
                        groupPrice= CalculateGroupPrice(groupSize);
                        Console.WriteLine($"Number of visitors: {groupSize}");
                        Console.WriteLine($"Total price: {groupPrice}");
                        break;
                    default:
                        Console.WriteLine("Invalid entry");
                        break;
                }

            } while (true);


        }

        private static AgeCategory GetAgeCategory(uint age)
        {
          
            if (age < 20)
            {
                return AgeCategory.Youth;
            }
            else
            {
                if (age > 64)
                {
                    return AgeCategory.Senior;
                }
                else
                {
                    return AgeCategory.Standard;
                }
            }
        }

        private static int GetTicketPrice(AgeCategory ageCategory)
        {
            //todo
            //bryt ut priserna till enums istället
            switch (ageCategory)
            {

                case AgeCategory.Youth:
                   return TicketPrice.YouthPrice;
                  
                case AgeCategory.Senior:
                   return  TicketPrice.SeniorPrice;
                
                default:
                   return  TicketPrice.StandardPrice;
                   
            }

        }

        private static int CalculateGroupPrice(uint size)
        {
            int price;
            int groupPrice = 0;
            uint age;
            AgeCategory ageCategory;
            Console.WriteLine("Add age for everyone in order: ");
            for (var i = 0; i < size; i++)
            {
                Console.WriteLine($"Person{i+1}");
                age = InputUtils.AskForUint("Ange din ålder: ");
                ageCategory = GetAgeCategory(age);
                price = GetTicketPrice(ageCategory);
                groupPrice += price;
                Console.WriteLine($"You added a {ageCategory} for the price of {price}");
  
            }

            return groupPrice;

             
        }
    }
}
