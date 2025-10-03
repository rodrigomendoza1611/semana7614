using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;

namespace semana7614
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random XD = new Random();
            int aleatorio=XD.Next(1,10);
            int numeroadivinado;
            do
            {
                Console.WriteLine("INGRESE EL N°");
                numeroadivinado = int.Parse(Console.ReadLine());
                if (numeroadivinado == aleatorio)
                {
                    for (int i = 0; i < 6; i++)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.BackgroundColor = ConsoleColor.Blue;
                        Console.Beep(1000, 500);
                        Console.WriteLine("adivinaste!");
                        Console.ResetColor();
                        Thread.Sleep(1000);
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.BackgroundColor = ConsoleColor.Blue;
                        Console.Beep(1000, 500);
                        Console.WriteLine("adivinaste!");
                        Console.ResetColor();
                        Thread.Sleep(1000);
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.BackgroundColor = ConsoleColor.Blue;
                        Console.Beep(1000, 500);
                        Console.WriteLine("adivinaste!");
                        Console.ResetColor();
                        Thread.Sleep(1000);
                        Console.Clear();
                    }

                }
                else
                {
                    if (aleatorio < numeroadivinado)
                    {
                        Console.WriteLine("el aleatorio es menor");
                    }
                    else
                    {
                        Console.WriteLine("el aleatorio es mayor");
                    }
                }

            }   
            while (numeroadivinado != aleatorio) ;
        }

    } 
}
