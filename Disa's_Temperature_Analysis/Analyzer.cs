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
            

        


        public void DisplayList()
        {

            for (int i = 0; i < fullmonthTemperatures.Count && i < fullmonthWeekdays.Count; i++)
            {

                Console.WriteLine($"Temperature: {fullmonthTemperatures[i]} [{fullmonthWeekdays[i]}] [{i + 1}/05-2026]");
            }
        }




        public override string ToString()
        {

            return ($"{fullmonthTemperatures}");
        }





        




    }
}
