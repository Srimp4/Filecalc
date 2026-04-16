using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Filecalc
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = "a.txt";
            string output = "b.txt";
            Console.WriteLine(DateTime.Now);
            foreach (string arg in args)
            {
                FileIO.Writetofile(output, arg);
            }
            Console.WriteLine("reading a.txt: ");
            FileIO.Readfromfile("a.txt");
            string text = string.Empty;
            Console.WriteLine("writing to b.txt: ");
            FileIO.Writetofile("b.txt", DateTime.Now.ToString(text));
            Console.WriteLine(FileIO.Readfromfile("b.txt"));
        }
    }

}


