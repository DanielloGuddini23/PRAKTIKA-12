using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class ObjectCounter
    {
        public class ObjectCount
        {
            private static int count = 0;
            public ObjectCount()
            {
                count++;
            }
            public static void ShowCount()
            {
                Console.WriteLine($"Количество созданных объектов: {count}");   
            }
        }
    }
}
