using Helpers;
using System.ComponentModel.DataAnnotations;
using System.Drawing;

namespace Assignement2LoopsAndStringManipulation

{
    internal class Program
    {
        static void Main(string[] args)
        {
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
                        age = InputUtils.AskForUint("Ange din ålder: ");
                        string ageCategory = GetAgeCategory(age);
                        int price = GetTicketPrice(ageCategory);

                        Console.WriteLine($"Din kostnad är :{price}");
                   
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

        private static string GetAgeCategory(uint age)
        {
            //todo 
            //Bryt ut strängarna till const i en annan fil istället
            if (age < 20)
            {
                return "Youth";
            }
            else
            {
                if (age > 64)
                {
                    return "Senior";
                }
                else
                {
                    return "Standard";
                }
            }
        }

        private static int GetTicketPrice(string ageCategory)
        {
            //todo
            //bryt ut priserna till enums istället
            switch (ageCategory)
            {

                case "Youth":
                   return 80;
                  
                case "Senior":
                   return  90;
                
                default:
                   return  120;
                   
            }

        }

        private static int CalculateGroupPrice(uint size)
        {
            int groupPrice = 0;
            uint age;
            string ageCategory;
            Console.WriteLine("Add age for everyone in order: ");
            for (var i = 0; i < size; i++)
            {
                Console.WriteLine($"Person{i+1}");
                age = InputUtils.AskForUint("Ange din ålder: ");
                ageCategory = GetAgeCategory(age);
                groupPrice += GetTicketPrice(ageCategory);
  
            }

            return groupPrice;

             
        }
    }
}
