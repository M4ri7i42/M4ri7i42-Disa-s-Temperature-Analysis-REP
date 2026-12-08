using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Disa_s_Temperature_Analysis
{
    internal class Analyzer
    {
        


        public List<int> fullmonthTemperatures { get; private set; } 
        = [31, 30, 29, 28, 27, 26, 25, 24, 23, 22, 21, 20, 19, 18, 17, 16, 15, 14, 13, 12, 11, 10, 9, 8, 7, 6, 5, 4, 3, 2, 1];
            

        //public int Day { get; private set; }
        //public int Celcius { get; private set; }


        public string DisplayList()
        {
            foreach (int temperature in fullmonthTemperatures)
            {
                Console.WriteLine();
            }





            return "Martin was here....";
        }




        public override string ToString()
        {

            return ($"{fullmonthTemperatures}");
        }





        //public Analyzer (int day, int celcius)
        //{
        //    Day = day;
        //    Celcius = celcius;
        //}




    }
}
