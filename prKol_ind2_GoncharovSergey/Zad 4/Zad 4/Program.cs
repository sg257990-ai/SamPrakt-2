using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
namespace Zad_4
{
    class Program
    {
        static void Main(string[] args)
        {
            string filePath = "text.txt";
            string s1 = "";
            string s2 = "";

            try
            {
                using (StreamReader reader = new StreamReader(filePath))
                {
                    s1 = reader.ReadLine();
                    s2 = reader.ReadLine();
                }

                if (s1 == null || s2 == null)
                {
                    Console.WriteLine("В файле недостаточно строк!");
                    Console.ReadKey();
                    return;
                }

                Stack<char> stack = new Stack<char>();

                foreach (char c in s1)
                    stack.Push(c);
                bool result = true;
                foreach (char c in s2)
                {
                    if (stack.Count == 0 || c != stack.Pop())
                    {
                        result = false;
                        break;
                    }
                }

                if (stack.Count != 0) { result = false; }
                Console.WriteLine(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
            Console.ReadKey();
        }
    }
}
