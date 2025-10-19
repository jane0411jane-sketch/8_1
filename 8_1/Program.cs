using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Web;

namespace _8_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = @"C:\Users\fedotova_ev\Desktop\c";
            printFile(path);
            Console.ReadKey();
        }
        static void printFile(string path)
        {
            string[] files = Directory.GetFiles(path);
            foreach (string file in files)
            {
                Console.WriteLine(file);
            }
            string[] dir = Directory.GetDirectories(path);
            foreach (string d in dir)
            {
                printFile(d);
            }
        }
        
    }
    
}
