using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program_to_caluclate_sum_of_diagonal_elements
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Declare and initialize a 3x3 matrix
            int[,] a = {
            { 1, 2, 3 },
            { 4, 5, 6 },
            { 7, 8, 9 }
        };

            // Variable to store sum of diagonal elements
            int sum = 0;

            // Loop through rows
            for (int i = 0; i < 3; i++)
            {
                // Condition for diagonal element (row index == column index)
                sum = sum + a[i, i];
            }

            // Display the sum of diagonal elements
            Console.WriteLine("Sum of diagonal elements = " + sum);

            // Pause the console
            Console.ReadLine();
        }
    }
}
