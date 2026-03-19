using System;
using System.Threading;

namespace ConsoleApp1
{
    internal class Program

        {

            static Semaphore semaforo = new Semaphore(1, 1);
            static Mutex mutex = new Mutex();

            static void LavoroSemaphore(object nome)

            {

                // Questo accade prima del blocco

                Console.WriteLine($"{nome} è arrivato in ufficio.");

                semaforo.WaitOne(); // PUNTO DI BLOCCO

                Console.WriteLine($"--- {nome} sta usando la stampante (Semaphore) ---");

                Thread.Sleep(1000); // Simula il tempo di stampa

                Console.WriteLine($"--- {nome} ha liberato la stampante ---");

                semaforo.Release();

            }

            static void Main()

            {

                Thread[] threads = new Thread[4];

                Console.WriteLine("Avvio test con Semaphore...");

                for (int i = 0; i < 4; i++)

                {

                    threads[i] = new Thread(LavoroSemaphore);

                    threads[i].Start($"Persona {i + 1}");

                }

                for (int i = 0; i < 4; i++) threads[i].Join();

                Console.WriteLine("\nTest completato. Premi un tasto per uscire.");

                Console.ReadKey();

            }

    }

}


