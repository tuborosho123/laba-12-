using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba_12
{
    internal class Program
    {

        static void Main(string[] args)
        {
            string s1 = "Делай сегодня то, что другие не хотят — завтра будешь жить так, как другие не могут";

            string s2 = "Сила не в том, чтобы никогда не падать, а в том, чтобы каждый раз подниматься";

            Console.WriteLine(s1 + "\nГде хотите удалитть текст (Введенное число это с какой позиции вы хотите удалить текст и до конца, первый символ = 0 индексу)");

            int n1 = int.Parse(Console.ReadLine());

            Console.WriteLine(s2 + "\nЗдесь уже удаляются символы в начале, просто впишите сколько букв и пробелов с конца вы хотите оставить");

            int n2 = int.Parse(Console.ReadLine());

            string removed = s1.Substring(0, n1); // где ноль это от куда начнется строка, n1 где закончится 

            Console.WriteLine(removed);

            string removed2 = s2.Substring(s2.Length - n2); // начинаем с индекс s2.Length - n2 = index

            Console.WriteLine(removed2);

            string End = removed + removed2;

            Console.WriteLine("Конкатенация строк");

            Console.WriteLine(End);
        }
    }
}
