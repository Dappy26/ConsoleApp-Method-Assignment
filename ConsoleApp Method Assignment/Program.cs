using System;

namespace MethodAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // 2. In the Main() method of the console app, instantiate the class.
            MathService mathServiceObj = new MathService();

            // 3. Ask the user to input two numbers, one at a time.
            Console.Write("Enter the first whole number (Required): ");
            int num1 = Convert.ToInt32(Console.ReadLine());

            // Let them know they need not enter anything for the second number.
            Console.Write("Enter the second whole number (Optional - Press Enter to skip): ");
            string rawSecondInput = Console.ReadLine();

            Console.WriteLine("\n--- Calculating Results ---");

            // 4. Call the method in the class, passing in the one or two numbers entered.
            // Check if the user entered anything or left it blank (pressed Enter)
            if (string.IsNullOrWhiteSpace(rawSecondInput))
            {
                // If they skipped it, call the method passing ONLY the first required parameter.
                // The optional parameter defaults to 0 behind the scenes.
                int result = mathServiceObj.PerformAddition(num1);
                Console.WriteLine($"Result using only the first number ({num1} + default 0): {result}");
            }
            else
            {
                // If they typed a number, convert it and pass BOTH numbers to the method.
                int num2 = Convert.ToInt32(rawSecondInput);
                int result = mathServiceObj.PerformAddition(num1, num2);
                Console.WriteLine($"Result using both numbers ({num1} + {num2}): {result}");
            }

            // Keep the console open until the user presses enter.
            Console.ReadLine();
        }
    }
}

