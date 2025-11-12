using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeshukovDenis_PR31_zd_2
{
    class Program
    {
        static void Main(string[] args)
        {
           
            int n = Convert.ToInt32(Console.ReadLine());
            string[] words = new string[n];
            if (n < 1 || n > 20)
            {
                Console.WriteLine("Не верные данные");
            }
            else
            {
                for(int i = 0; i < words.Length;i++)
                {
                    words[i] = Console.ReadLine();

                }

                for(int i = 0; i<words.Length;i++)
                {
                    
                    string word = "";
                    string reversed = "";

                    char[] word_ch = words[i].ToCharArray();
                    char[] word_ch_r = words[i].ToCharArray();

                    Array.Reverse(word_ch_r);

                    foreach (var c in word_ch)
                    {
                        word += c;
                    }
                    foreach (var c in word_ch_r)
                    {
                        reversed += c;
                    }

                    if (word.ToLower() == reversed.ToLower())
                    {
                        Console.WriteLine("Yes");
                    }
                    else
                    {
                        Console.WriteLine("no");
                    }

                }
            }
            Console.ReadKey();
        }
    }
}
