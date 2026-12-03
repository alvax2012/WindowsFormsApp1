using System;
using System.Collections.Generic;
using System.Text;
//using System.Mat;

namespace ConsoleApp5
{
    internal class Func1
    {
        //public static double f1 = 0;

        public static double F1(double x)
        {
            return Math.Pow(Math.Pow(Math.Tan(x) * (Math.Cos(x) - (Fcsc.Csc(x))), 2) / Math.Cos(x), 2);
        }

        

    }
}
