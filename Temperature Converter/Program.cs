using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Temperature_Converter
{
    internal class Program
    {
        static void Main(string[] args)
        {
             float[] celsius = new float[5];

            for(int i = 0; i < 5; i++)
            {
                Console.Write($"Enter temperature # {i + 1} in Celsius: ");
                celsius[i] = float.Parse(Console.ReadLine());
            }

            foreach (float temp in celsius)
            {
                float fahrenheit = (temp * 9 / 5) + 32;

                if (fahrenheit < 15)
                {
                    Console.WriteLine($"{temp} Celsius is {fahrenheit} Fahrenheit - Cold");
                }
                else if (fahrenheit > 15 && fahrenheit <= 30)
                {
                    Console.WriteLine($"{temp} Celsius is {fahrenheit} Fahrenheit - Warm");
                }
                else
                {
                    Console.WriteLine($"{temp} Celsius is {fahrenheit} Fahrenheit - Hot");
                }
            }
           
        }
    }
}
