using Microsoft.VisualBasic;
using System;
using System.Net.NetworkInformation;

namespace cToF
{
    internal class Program
    {

        /// <summary>
        /// F = (c * 9 / 5) + 32
        /// c = (F - 32) * (5 / 9)
        /// </summary>
        /// <param name="c"></param>
        /// <returns></returns>
        public static double cToF(int c)
        {
            //Input: c = 0
            //Output: 32
            //Explanation: Using the conversion formula F = (c * 9 / 5) + 32,
            //we get(0 * 9 / 5) +32 = 32.

            //Input: c = -40
            //Output: -40
            //Explanation: Using the conversion formula F = (-40 * 9 / 5) + 32 = -72 + 32 = -40.
            // Celsius to Fahrenheit conversion formula

            double f = ((c * 9.0) / 5.0) + 32;
            return f;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            int c = 32;

            // Print result formatted to 2 decimal places
            Console.WriteLine($"{cToF(c):F2}");
        }
    }
}
