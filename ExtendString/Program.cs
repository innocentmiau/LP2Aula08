using System;
using System.Collections.Generic;
using System.Linq;

namespace ExtendString
{
    public class Program
    {
        
        private static void Main(string[] args)
        {
            /*
            Console.WriteLine("Write a text: ");
            
            string input = Console.ReadLine();
            for (int i = 0; i < 10; i++)
                Console.WriteLine(input.ToRandomCase());
            */

            Func<int, string, int, string> testFunc = (x, y, z) => (y + (x * z).ToString());
            
            Console.WriteLine(testFunc(arg2: "abc", arg1: 2, arg3: 4));

            int maxCount = 2;
            int count = 0;
            string[] nomes = {"Test", "Tes", "Test2"};
            IEnumerable<string> nomesFiltrados = nomes.Where(n => n.Length > 3 && count++ < maxCount);
            
            foreach (string s in nomesFiltrados)
                Console.WriteLine(s);
            
            IEnumerable<string> nomesFiltrados2 = nomes.Where(2, n => n.Length > 3);
            foreach (string s in nomesFiltrados2)
                Console.WriteLine(s);
            
            IEnumerable<string> nomesFiltrados3 = nomes.Where((n, n2) => n.Length > 3 && n2++ <= maxCount);
            foreach (string s in nomesFiltrados3)
                Console.WriteLine(s);
            
        }
        
    }
}
