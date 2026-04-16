using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.IO;

namespace Filecalc
{
    internal class FileIO
    {
        public static void Writetofile(string filename, string text)
        {
            StreamWriter streamwriter = new StreamWriter(filename, true);
            streamwriter.WriteLine(text);
            streamwriter.Close();
        }
        public static string Readfromfile(string filename)
        {
            string result = string.Empty;
            if (File.Exists(filename))
            {
                StreamReader streamreader = new StreamReader(filename);
                result = streamreader.ReadToEnd();
                streamreader.Close();
            }
            return result;
        }
    }
}