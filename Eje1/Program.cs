using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Eje1
{
    internal class Program
    {
        static bool running = true;
        static readonly object l = new object();
        static int cont = 0;
        static void Main(string[] args)
        {
            Thread threadA = new Thread(() =>
            {
                while (running)
                {
                    lock (l)
                    {
                        if (running)
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            cont++;
                            Console.WriteLine($"{cont}");

                            if (cont > 500)
                            {
                                running = false;
                                
                            }
                        }
                    }
                }
            }) ;
            Thread threadB = new Thread(() =>
            {
                while (running)
                {
                    lock (l)
                    {
                        if (running)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            cont--;
                            Console.WriteLine($"{cont}");
                            if (cont < -500)
                            {
                                running = false;
                                
                            }
                        }
                    }
                }
            });

            threadA.Start();
            threadB.Start();

            threadA.Join();
            threadB.Join();

            if (cont >= 500)
            {
                Console.WriteLine("!! El hilo positivo gana !!");
            }
            if (cont <= -500)
            {
                Console.WriteLine("!! El hilo negativo !!");
            }
            
                
            
        }
    }
}
