using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eje6
{
    internal class Program
    {
        static int cont;
        static readonly object l = new object();
        static bool running = true;
        static async Task Main(string[] args)
        {
            Random ran = new Random();
            int[,] arrays = new int[10, 10000000];

            for (int i = 0; i < arrays.GetLength(0); i++)
            {
                for (int j = 0; j < arrays.GetLength(1); j++)
                {
                    arrays[i, j] = ran.Next(1, arrays.Length / 2);
                }
            }

            List<Task> tareas = new List<Task>();

            for (int i = 0; i < arrays.GetLength(0); i++)
            {
                int indice = i;
                tareas.Add(Task.Run(() => busqueda(arrays, indice)));
            }

            await Task.WhenAll(tareas);

        }

        static public void busqueda(int[,] array, int x)
        {
            for (int j = 0; j < array.GetLength(1); j++)
            {

                lock (l)
                {
                    cont++;
                    if (array[x, j] == 42)
                    {
                        Console.WriteLine($"Se encontro el 42 en la posicion {cont} (Linea {x}, índice {j})");
                    }
                }
            }

        }
    }
}
