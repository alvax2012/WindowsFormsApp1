using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp5
{
    internal class Func2
    {
        public static double F2(double x)
        {
            double x1 = (((Math.Log(3, x) + Math.Log(3, x)) / Math.Log(5, Math.Pow(x, 3))) + Math.Log(10, x)) + Math.Log(10, x);
            return  x1 / (Math.Log(5, x) - Math.Log(5, x));
        }
    }
}
