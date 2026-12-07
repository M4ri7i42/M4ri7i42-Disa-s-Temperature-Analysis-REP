using System;
using System.Collections.Generic;
using System.Text;

namespace Disa_s_Temperature_Analysis
{
    internal class Analyzer
    {

        public List<int> fullmonthTemperatures { get; private set; } 
        = [31, 30, 29, 28, 27, 26, 25, 24, 23, 22, 21, 20, 19, 18, 17, 16, 15, 14, 13, 12, 11, 10, 9, 8, 7, 6, 5, 4, 3, 2, 1];
            
            //List<int> fullmonthTemperatures = new List<int> { 31, 30, 29, 28, 27, 26, 25, 24, 23, 22, 21, 20, 19, 18, 17, 16, 15, 14, 13, 12, 11, 10, 9, 8, 7, 6, 5, 4, 3, 2, 1 }; // 30 or 31 days?


        public int Day { get; private set; }
        public int Celcius { get; private set; }



        public Analyzer (int day, int celcius)
        {
            Day = day;
            Celcius = celcius;
        }




    }
}
