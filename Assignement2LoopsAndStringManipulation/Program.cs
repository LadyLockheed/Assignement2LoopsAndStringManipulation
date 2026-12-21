namespace Assignement2LoopsAndStringManipulation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome. Choose well");

    



            do
            {

                Console.WriteLine($"0{Environment.NewLine}");

                string input = Console.ReadLine();

                switch (input)
                {
                    case "0":
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Invalid entry");
                        break;
                }

            } while (true);



      


        }
    }
}
