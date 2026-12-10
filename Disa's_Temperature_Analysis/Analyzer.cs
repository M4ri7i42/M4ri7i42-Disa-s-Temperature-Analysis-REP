using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Disa_s_Temperature_Analysis
{
    internal class Analyzer
    {

        public List<string> fullmonthWeekdays { get; private set; }
        = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday",       "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday",              "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday",              "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday",   "Monday", "Tuesday", "Wednesday"   ]; // 31 weekdays for the temperature in fullmonthTemperatures

        public List<int> fullmonthTemperatures { get; private set; } 
        = [31, 30, 29, 28, 27, 26, 25, 24, 23, 22, 21, 20, 19, 18, 17, 16, 15, 14, 13, 12, 11, 10, 9, 8, 7, 6, 5, 4, 3, 2, 1];
            

        


        public void DisplayList() // Method for displaying the temperature along with weekday and date 
        {

            for (int i = 0; i < fullmonthTemperatures.Count && i < fullmonthWeekdays.Count; i++)
            {

                Console.WriteLine($"Temperature: {fullmonthTemperatures[i]} [{fullmonthWeekdays[i]}] [{i + 1}/05-2026]");
            }
        }

        public void ReverseDisplayList() // Displays list but in reverse
        {
            for (int i = fullmonthTemperatures.Count - 1; i >= 0; i--)
            {

                Console.WriteLine($"Temperature: {fullmonthTemperatures[i]} [{fullmonthWeekdays[i]}] [{i + 1}/05-2026]");
            }
        }

        public void MiddleTemperature()
        {
            int allTemperaturescombined = 0; // Starting value for the values of all temperatures combined. (Starts at 0)
            int divisionOfallNumbers = fullmonthTemperatures.Count; // Keeps track of how many items are in the list (Right now 31) --> Will be used for calculating the middle value further down below
            int result = 0; // The variable where we will store the final value after the calculation of middle value

            

            for (int i = 0; i < fullmonthTemperatures.Count; i++) // For every value in list labeled fullmonthTemperatures....
            {
                Console.WriteLine($"Combine: {allTemperaturescombined}"); // Print out its current value (starts at 0)
                
                Console.WriteLine($"Combine + new value = {allTemperaturescombined} + {fullmonthTemperatures[i]}"); // Show its current value and what it's gonna be added with next (Next value from the list)
                
                allTemperaturescombined += fullmonthTemperatures[i]; // Adding the new value onto the variable
                
                Console.WriteLine($"Combine = {allTemperaturescombined}"); // Printing out the new value
            }

            result = (allTemperaturescombined / (divisionOfallNumbers)); // When all values in the list have been added, divide them by the number of items that was in that list. (Right now, 31)
            Console.WriteLine($"Middle Temperature: {result}"); // Printing out the middle temperature

        }

        public void WarmestDay()
        {
            Console.WriteLine($"The warmest day is {fullmonthWeekdays[0]} and the temperature is {fullmonthTemperatures[0]}");
        }

        public void ColdestestDay()
        {
            Console.WriteLine($"The coldest day is {fullmonthWeekdays[30]} and the temperature is {fullmonthTemperatures[30]}");
        }

        public override string ToString()
        {

            return ($"{fullmonthTemperatures}");
        }





        




    }
}
