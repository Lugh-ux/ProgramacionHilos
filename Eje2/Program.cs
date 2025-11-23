using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Eje2
{
    internal class Program//Solucionar race condition. El main espera. vSequir patron del 1
    {
        static readonly object l = new object();
        
        static int ganador;
        static bool corriendo;
        

        static void Main(string[] args)
        {
            do
            {
                Console.Clear();

                Console.WriteLine("Bienvenido a la carrera de caballos: ");
                Console.WriteLine("Elige tu caballo: (0-4) ");

                ganador = -1;
                int apuesta;

                if (!int.TryParse(Console.ReadLine(), out apuesta) || apuesta < 0 || apuesta > 4)
                {
                    Console.WriteLine("Caballo introducido no valido");
                    continue;
                }

                Console.Clear();
                corriendo = true;

                int caballo = 0;
                Thread[] hilos = new Thread[5];
                for (int i = 0; i < hilos.Length; i++)
                {
                    caballo = i;
                    hilos[i] = new Thread(carrera);
                    
                }

                for (int i = 0; i < hilos.Length; i++)
                {
                    hilos[i].Start(caballo);
                    
                }

                foreach (var hilo in hilos)
                    hilo.Join();

                
                Console.SetCursorPosition(0, 7);
                Console.WriteLine($"El caballo ganador ha sido el {ganador}");

                if (apuesta == ganador)
                {
                    Console.WriteLine("Enhorabuena has ganado");
                }
                else
                {
                    Console.WriteLine("Has perdido vuelve a intentarlo");
                }

                Console.WriteLine("Quieres jugar otra vez ? (s/n)");
            }
            while (Console.ReadLine().ToLower() == "s");
        }

        static public void carrera(object caballo)
        {
            int idCaballo = ((int)caballo);
            
            Random ran = new Random(Guid.NewGuid().GetHashCode());

            int cont = 0;
            while (corriendo)
            {
                int pasos = ran.Next(1, 3);
                    
                lock (l)
                {
                    if (corriendo)
                    {
                        cont += pasos;
                        Console.SetCursorPosition(cont, idCaballo + 1);
                        Console.Write("*");

                        if (cont >= 100 && corriendo)
                        {
                            ganador = idCaballo;
                            corriendo = false;
                        }
                    }
                    
                }

                Thread.Sleep(ran.Next(50, 100));
            }
        }
    }
}
