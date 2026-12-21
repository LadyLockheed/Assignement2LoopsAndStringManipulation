namespace Assignement2LoopsAndStringManipulation
{
    internal class Program
    {
        static void Main(string[] args)
        {
           

            do
            {
                Console.WriteLine("Choose well");

                Console.WriteLine($"0.Exit{Environment.NewLine}1.Add visitor{Environment.NewLine}");
                string input = Console.ReadLine();
                uint age;
                

                switch (input)
                {
                    case "0":
                        Environment.Exit(0);
                        break;
                    case "1":
                        age =CollectAge();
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
                    
                    default:
                        Console.WriteLine("Invalid entry");
                        break;
                }

            } while (true);




        }

        private static uint CollectAge()
        {

            do
            {
                Console.WriteLine("Ange din ålder:");
                string age = Console.ReadLine();

                if(uint.TryParse(age, out uint result))
                {
                    return result;
                }
                else
                {
                    Console.WriteLine("Not a valid input");
                }

            } while (true);

         



        }
    }
}
