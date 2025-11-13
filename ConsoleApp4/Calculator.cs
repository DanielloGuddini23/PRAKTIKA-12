using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Calculator
    {
        public static class Calculate
        {
            public static double Plus(double a, double b)
            {
                return a + b;
            }
            public static double Subtract(double a, double b)
            {
                return a - b;
            }
            public static double Multiply(double a, double b)
            {
                return a * b;
            }
            public static string Divide(double a, double b)
            {
                if (b == 0)
                    return "Ошибка: деление на ноль";
                return (a / b).ToString();
            }
        }
    }
}
