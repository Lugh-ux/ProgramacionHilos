using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Eje5
{
    internal class Program
    {
        static List<int> numeros = new List<int>();
        static readonly object l = new object();
        static int cont = 0;
        static bool runningC = true;
        static bool runningP = true;

        static void Main(string[] args)
        {
            Thread threadC = new Thread(productor);
            Thread threadP = new Thread(consumidor);
            threadC.Priority = ThreadPriority.AboveNormal;
            threadP.Priority = ThreadPriority.BelowNormal;

            threadP.Start();
            threadC.Start();

            threadP.Join();
            threadC.Join();

            if (cont == 5)
            {
                runningP = false;
            }

        }

        static public void productor()
        {
            Thread.Sleep(1);
            Random ran = new Random();
            while (runningP)
            {
                int random = ran.Next(1000, 10000);
                lock (l)
                {
                    if (runningP)
                    {
                        Console.BackgroundColor = ConsoleColor.Blue;
                        numeros.Add(random);
                        Console.Write($"P:{random},");
                    }

                }

                //                Thread.Sleep(100);
            }

        }

        static public void consumidor()
        {
            int num = 0;
            while (runningC)
            {
                lock (l)
                {
                    if (numeros.Count > 0)
                    {
                        num = numeros[0];
                        numeros.RemoveAt(0);
                    }
                    if (num != 0)
                    {
                        if (runningC)
                        {

                            if (esPrimo(num))
                            {
                                cont++;
                                Console.BackgroundColor = ConsoleColor.Green;
                                Console.Write($"C:PRIMO:{num},");
                                
                            }
                            else
                            {
                                Console.BackgroundColor = ConsoleColor.Red;
                                Console.Write($"C:NO_PRIMO:{num},");

                            }
                            if (cont == 5)
                            {
                                runningP = false;
                                Console.BackgroundColor = ConsoleColor.Yellow;
                                Console.WriteLine("Productor ha finalizado");
                                Console.BackgroundColor = ConsoleColor.Red;

                            }

                            if (!runningP && numeros.Count == 0)
                            {
                                runningC = false;
                            }
                        }

                    }
                }
                //  Thread.Sleep(100);
            }

        }

        static public bool esPrimo(int num)
        {
            if (num < 2)
            {
                return false;
            }

            for (int i = 2; i <= Math.Sqrt(num); i++)
            {
                if (num % i == 0)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
