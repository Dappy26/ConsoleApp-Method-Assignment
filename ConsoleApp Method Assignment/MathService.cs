using System;

namespace MethodAssignment
{
    /// <summary>
    /// A class containing mathematical operations that utilize optional parameters.
    /// </summary>
    public class MathService
    {
        // 1. Create a method that takes two integers as parameters. 
        // By setting 'secondNumber = 0', it becomes an OPTIONAL parameter.
        // The method does an addition operation and returns the integer result.
        public int PerformAddition(int firstNumber, int secondNumber = 0)
        {
            // Perform the math operation and return the integer result
            return firstNumber + secondNumber;
        }
    }
}

