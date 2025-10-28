using System;
using System.Collections;
using System.Collections.Generic;

namespace CollectionSamples
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region List Example
            var friends = new List<string> { "Abbas", "Mehdi", "Seymur" };

            friends.Add("Cosqun");    
            friends.Remove("Mehdi");   

            Console.WriteLine("Dost siyahisi:");
            foreach (var name in friends)
                Console.WriteLine($"- {name}");

            Console.WriteLine($"Umumi dost sayi: {friends.Count}\n");
            #endregion

            #region Dictionary Example
            var students = new Dictionary<int, string>
            {
                { 1, "Abbas" },
                { 2, "Cosqun" },
                { 3, "Seymur" }
            };

            Console.WriteLine($"1 nomreli telebe: {students[1]}");
            Console.WriteLine("Butun telebeler:");
            foreach (var s in students)
                Console.WriteLine($"{s.Key}, {s.Value}");
            Console.WriteLine();
            #endregion

            #region Queue Example
            var tasks = new Queue<string>();
            tasks.Enqueue("Kod yaz");
            tasks.Enqueue("Kodu test et");
            tasks.Enqueue("GitHub-a push et");

            Console.WriteLine($"Ilk tapsiriq tamamlandi: {tasks.Dequeue()}");

            Console.WriteLine("Qalan tapsiriqlar:");
            foreach (var t in tasks)
                Console.WriteLine($"- {t}");
            Console.WriteLine();
            #endregion

            #region Stack Example
            var pages = new Stack<string>();
            pages.Push("Ana sehife");
            pages.Push("Meqale");
            pages.Push("Temas bolmesi");

            Console.WriteLine($"Geri qayitdi: {pages.Pop()}");

            Console.WriteLine("Hazirda aciq sehifeler:");
            foreach (var p in pages)
                Console.WriteLine($"- {p}");
            Console.WriteLine();
            #endregion

            #region HashSet Example
            var uniqueNumbers = new HashSet<int> { 5, 10, 15 };
            uniqueNumbers.Add(10);

            Console.WriteLine("Unikal reqemler:");
            foreach (var n in uniqueNumbers)
                Console.WriteLine(n);

            Console.WriteLine($"10 reqemi var? {uniqueNumbers.Contains(10)}\n");
            #endregion

            #region ArrayList Example
            var mix = new ArrayList();
            mix.Add(42);
            mix.Add("Salam");
            mix.Add(3.14);

            Console.WriteLine("Mufetlif tiplərdə elementler:");
            foreach (var item in mix)
                Console.WriteLine(item);

            Console.WriteLine($"Element sayi: {mix.Count}\n");
            #endregion
        }
    }
}
