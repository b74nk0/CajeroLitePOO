using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CajeroLitePOO
{
    internal class Utilidades
    {
        public static void MostrarEncabezado(string titulo)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("===================================");
            Console.WriteLine($"      {titulo}      ");
            Console.WriteLine("===================================");
            Console.ResetColor();
        }

        public static void MostrarMensaje(string mensaje, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(mensaje);
            Console.ResetColor();
        }

        public static void Pausar()
        {
            Console.WriteLine("\nPresione una tecla para continuar...");
            Console.ReadKey(true);
        }

        public static string LeerPinOculto()
        {
            StringBuilder pin = new StringBuilder();
            ConsoleKeyInfo tecla;

            while (true)
            {
                tecla = Console.ReadKey(intercept: true);
                if (tecla.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    break;
                }
                else if (tecla.Key == ConsoleKey.Backspace)
                {
                    if (pin.Length > 0)
                    {
                        pin.Length--;
                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(tecla.KeyChar))
                {
                    pin.Append(tecla.KeyChar);
                    Console.Write("*");
                }
            }
            return pin.ToString();
        }
    }
}
