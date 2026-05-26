using System;

namespace MethodAssignment
{
    /// <summary>
    /// Define a class to hold our math operations.
    /// </summary>
    public class MathServices
    {
        // 1. Create a void method that takes two integers as parameters. 
        // It does a math operation on the first, and displays the second to the screen.
        public void PerformOperation(int firstNumber, int secondNumber = 0)
        {
            // Perform the math operation on the first integer (e.g., multiply it by 8).
            // Note: We do not need to return or print the result, just perform the action.
            int result = firstNumber * 8;
            
            // Display the second number to the screen
            Console.WriteLine($"Second number is: {secondNumber}");
        }
    }
}

