using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var a = Console.ReadLine();
            var b = a.Split(' ');
            var c = b.Select(int.Parse);

            var maxgroup = c.GroupBy(n => (n / 10) * (n % 10))
                            .OrderByDescending(g => g.Count())
                            .First();

            Console.WriteLine($"{maxgroup.Count()} {string.Join(" ", maxgroup)}");
        }
    }
}
