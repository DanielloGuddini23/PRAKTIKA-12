using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Settings
    {
        public static class Nastroiki
        {
            private static readonly string configPath;
            static Nastroiki()
            {
                configPath = "C:\\Users\\Pro2\\source\\repos\\ConsoleApp4\\ConsoleApp4\\Settings.cs";
            }

            public static void DisplayInfo()
            {
                Console.WriteLine($"Путь к файлу конфигурации: {configPath}");
            }

        }
    }
}
