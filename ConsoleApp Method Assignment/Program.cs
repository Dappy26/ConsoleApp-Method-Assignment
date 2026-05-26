using System;

namespace MethodAssignment
{
    class Program
    {
        static void Main(string[] join)
        {
            // 2. In the Main() method of the console app, instantiate the class.
            MathServices mathService = new MathServices();

            // 3. Call the method in the class, passing in two numbers normally.
            Console.WriteLine("Calling the method normally:");
            mathService.PerformOperation(15, 25);

            Console.WriteLine(); // Just adding a blank line for clean formatting

            // 4. Call the method in the class, specifying the parameters by name.
            Console.WriteLine("Calling the method specifying parameters by name:");
            mathService.PerformOperation(firstNumber: 10, secondNumber: 20);

            // Keeps the console window open until a key is pressed
            Console.ReadLine();
        }
    }
}


