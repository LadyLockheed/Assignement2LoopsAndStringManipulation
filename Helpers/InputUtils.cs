namespace Helpers
{
    public class InputUtils
    {
        public static string AskForString(string prompt)
        {
            string answer;
            bool success = false;
            do
            {
                Console.Write($"{prompt} ");
       
                answer = Console.ReadLine()!;
         
                //Validering
                if (string.IsNullOrWhiteSpace(answer))
                {
                    Console.WriteLine($"You must enter a valid {prompt}");
                }
                else
                {
                    success = true;
                }
            }
            while (!success);

            return answer;
        }

        public static uint AskForUint(string prompt)
        {
            do
            {
         
                string input = AskForString(prompt);

               
                if (uint.TryParse(input, out uint result))
                {
                    return result;
                }
                else
                {
                    Console.WriteLine($"Not a valid {prompt}");
                }
            }
            while (true);
        }


    }
}
