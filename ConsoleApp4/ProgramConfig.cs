using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class ProgramConfig
    {
        public static class ProgramCfg
        {
            public const string Version = "1.0.0";
            public const string Developer = "Admin";

            public static void DisplayInfo()
            {
                Console.WriteLine($"Версия программы: {Version}");
                Console.WriteLine($"Разработчик: {Developer}");
            }
        }
    }
}
