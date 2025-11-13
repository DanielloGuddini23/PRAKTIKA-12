using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ProgramConfig.ProgramCfg.DisplayInfo();

            
            ObjectCounter obj1 = new ObjectCounter();
            ObjectCounter obj2 = new ObjectCounter();
            ObjectCounter.ObjectCount.ShowCount();

           
            Book.Kniga book = new Book.Kniga("978-3-16-148410-0", "Война и Мир", "Лев Толстой");
            book.DisplayInfo();

            
            Settings.Nastroiki.DisplayInfo();

            
            Console.WriteLine($"Сложение: 5 + 3 = {Calculator.Calculate.Plus(5, 3)}");
            Console.WriteLine($"Вычитание: 10 - 4 = {Calculator.Calculate.Subtract(10, 4)}");
            Console.WriteLine($"Умножение: 6 * 7 = {Calculator.Calculate.Multiply(6, 7)}");
            Console.WriteLine($"Деление: 20 / 4 = {Calculator.Calculate.Divide(20, 4)}");
            Console.WriteLine($"Деление на ноль: 10 / 0 = {Calculator.Calculate.Divide(10, 0)}");

            Console.ReadLine();
        }
    }
}
    

