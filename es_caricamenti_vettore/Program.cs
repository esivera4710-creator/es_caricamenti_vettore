using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace es_caricamenti_vettore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int size = 0;
            do
            {
                Console.WriteLine("inserisci la dimensione del vettore tra 2 e 10");
                size = Convert.ToInt32(Console.ReadLine());
            } while (size < 2 || size > 10);

            char scelta;
            scelta = inputScelta();

            switch (scelta)
            {
                case 'a':
                    arrayRandom(size);
                    break;
                case 'b':
                    arrayRandomIncrising(size);  
                    break;
                case 'c':
                    break;
                case 'd':
                    break;
                case 'e':
                    break;
                case 'f':
                    break;
                default:
                    Console.WriteLine("scelta non gestita ");
                    break;

            }

        }

        private static void arrayRandomIncrising(int size)
        {
            int[] array_casuale_incrising = new int[size];
            Random rnd = new Random();
            int x = 1, i = 0;
            for (i = 0; i < size; i++)
            {
                array_casuale_incrising[i] = rnd.Next(x+1, x * 2);
                x = array_casuale_incrising[i];
            }
        }
        private static void arrayRandom(int size)
        {
            int[] array_casuale = new int[size];
            Random rnd = new Random();
            for(int i = 0; i < size; i++)
            {
                array_casuale[i] = rnd.Next(0, 101);
            }
        }


        private static char inputScelta()
        {
            char i;
            Console.WriteLine
            (
                "a.Caricare il vettore in modo casuale qualsiasi\n" +
                "b.Caricare il vettore in modo casuale crescente\n" +
                "c.Caricare il vettore in modo casuale con numeri dispari\n" +
                "d.Caricare il vettore in modo casuale senza ripetizione\n" +
                "e.Caricare il vettore da tastiera\n" +
                "f.fine\n"
            );
            i = Convert.ToChar(Console.ReadLine());
            return i; 
        }
    }
}
