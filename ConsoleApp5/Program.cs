//using func1;

namespace ConsoleApp5
{  
    internal class Program
    {
        
        static void Main(string[] args)
        {

            double x = 1; //= Convert.ToDouble(Console.ReadLine());

            if (x <= 0)
            {

                Console.WriteLine($"Результат: {Func1.F1(x)}");
            }
            else
            {
                Console.WriteLine($"Результат: {Func2.F2(x)}");


            }

           
        }

        
    }
}
