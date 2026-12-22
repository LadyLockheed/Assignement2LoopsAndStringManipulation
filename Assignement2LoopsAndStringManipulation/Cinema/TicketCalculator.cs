using Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignement2LoopsAndStringManipulation.Cinema
{
    public class TicketCalculator
    {

        public static AgeCategory GetAgeCategory(uint age)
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

        public static int GetTicketPrice(AgeCategory ageCategory)
        {
       
            switch (ageCategory)
            {

                case AgeCategory.Youth:
                    return TicketPrice.YouthPrice;

                case AgeCategory.Senior:
                    return TicketPrice.SeniorPrice;

                default:
                    return TicketPrice.StandardPrice;

            }

        }

        public static int CalculateGroupPrice(uint size)
        {
            int price;
            int groupPrice = 0;
            uint age;
            AgeCategory ageCategory;
            Console.WriteLine("Add age for everyone in order: ");
            for (var i = 0; i < size; i++)
            {
                age = InputUtils.AskForUint($"Submit your age for person {i+1}: ");
                ageCategory = GetAgeCategory(age);
                price = GetTicketPrice(ageCategory);
                groupPrice += price;
                Console.WriteLine($"You added a {ageCategory} for the price of {price}");

            }

            return groupPrice;

        }
    }
}
