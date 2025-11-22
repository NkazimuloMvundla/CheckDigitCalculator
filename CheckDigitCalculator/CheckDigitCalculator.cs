using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CheckDigitCalculator
{
    /// <summary>
    /// Contains the business logic for calculating the custom serial number check digit.
    /// This class is integrated into the Windows Forms application's code-behind.
    /// </summary>
    public static class CheckDigitCalculator
    {
        /// <summary>
        /// Calculates the single check digit from an 8-digit serial number string
        /// using the iterative summation and concatenation rule.
        /// </summary>
        /// <param name="serialNumber">The 8-digit serial number string (e.g., "73564513").</param>
        /// <param name="traceSteps">OUT: A list of strings showing the intermediate calculation steps.</param>
        /// <returns>The calculated single check digit (as an integer).</returns>
        /// <exception cref="ArgumentException">Thrown if the input is not a valid 8-digit numeric string.</exception>
        public static int CalculateCheckDigit(string serialNumber, out List<string> traceSteps)
        {
            // 1. Validation and Preparation
            if (string.IsNullOrWhiteSpace(serialNumber) || serialNumber.Length != 8 || !serialNumber.All(char.IsDigit))
            {
                // Initialize trace even on error so the out parameter is not null
                traceSteps = new List<string>();
                throw new ArgumentException("Input must be an exactly 8-digit numeric serial number.");
            }

            string currentNumberString = serialNumber;
            traceSteps = new List<string>();


            while (currentNumberString.Length > 1)
            {
                traceSteps.Add(currentNumberString);
                
            
                int[] digits = currentNumberString.Select(c => int.Parse(c.ToString())).ToArray();

                StringBuilder nextNumberBuilder = new StringBuilder();

                for (int i = 0; i < digits.Length - 1; i++)
                {
                    int sum = digits[i] + digits[i + 1];

                    // Rule: If the sum is >= 10, take only the least significant digit (sum % 10).
                    int resultDigit = sum % 10;

               
                    nextNumberBuilder.Append(resultDigit);
                }

                // Update the current number string for the next iteration.
                currentNumberString = nextNumberBuilder.ToString();
            }


            traceSteps.Add(currentNumberString);

            return int.Parse(currentNumberString);
        }
    }
}