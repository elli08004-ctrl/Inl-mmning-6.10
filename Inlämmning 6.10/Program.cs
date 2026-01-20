using System;
namespace upg6._10
{
    class Program
    {
        static int Talitext(string text)
        {
            string[] lista = text.Split(' ');
            int antal = 0;

            for (int i = 0; i < lista.Length; i++)
            {
                double tal;
                if (double.TryParse(lista[i], out tal))
                {
                    antal++;
                }
            }

            return antal;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Skriv in en mening med olika tal:");
            string text1 = Console.ReadLine();

            Console.WriteLine($"Antalet tal i meningen är {Talitext(text1)}");
        }
    }
}