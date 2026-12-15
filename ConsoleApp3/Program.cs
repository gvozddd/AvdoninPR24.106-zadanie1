using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var s = Console.ReadLine();
            var l = Console.ReadLine();

            if (s.Length != l.Length)
            {
                Console.WriteLine("NO");
                return;
            }

            var sortedS = string.Concat(s.OrderBy(c => c));
            var sortedL = string.Concat(l.OrderBy(c => c));

            if (sortedS == sortedL)
                Console.WriteLine("YES");
            else
                Console.WriteLine("NO");
        }
    }
}
       
    

