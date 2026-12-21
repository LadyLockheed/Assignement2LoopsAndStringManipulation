using Helpers;

namespace Assignement2LoopsAndStringManipulation

{
    internal class Program
    {
        static void Main(string[] args)
        {
          
            do
            {
                Console.WriteLine("Choose well");

               
                string input = InputUtils.AskForString($"0.Exit{Environment.NewLine}1.Add visitor{Environment.NewLine}2.Group price{Environment.NewLine}");
                uint age;
                

                switch (input)
                {
                    case "0":
                        Environment.Exit(0);
                        break;
                    case "1":
                        age = InputUtils.AskForUint("Ange din ålder: ");
                        Console.WriteLine(age);
                        if(age < 20)
                        {
                             Console.WriteLine("Ungdomspris: 80kr");
                        }
                        else 
                        {
                            if (age > 64)
                            {
                                Console.WriteLine("Pensionärspris: 90kr");
                            }
                            else
                            {
                                Console.WriteLine("Standardpris: 120kr");
                            }
                        }

                        break;
                    case "2":
                        Console.WriteLine("Här räknar vi ut priset");
                        break;

                    default:
                        Console.WriteLine("Invalid entry");
                        break;
                }

            } while (true);




        }

        
    }
}
