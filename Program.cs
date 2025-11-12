using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
namespace LeshukovDenis_PR31_zd_1
{
    class Program
    {
        static void Main(string[] args)
        {
            string fileName = "file.txt";
            int k, n;
            string file = File.ReadAllText(fileName);
            string[] str = file.Split(' ');

            k = int.Parse(str[0]);
            n = int.Parse(str[1]);
            if(k < 1 || k >100)
            {
                Console.WriteLine("Не правильные данные");
            }
            else
            {
                if(n < 0 || n > 100000)
                {
                    Console.WriteLine("Не правильные данные");
                }
                else
                {
                    int fishes = n / k;
                    Console.WriteLine(fishes);
                }
            }
            
            Console.ReadKey();
        }
    }
}
