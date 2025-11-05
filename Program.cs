using System;

namespace CajeroLitePOO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "CajeroLitePOO - Simulador de Cajero Automatico";
            Cajero cajero = new Cajero();

            while(true)
            {
                if (cajero.IniciarSesion())
                {
                    cajero.MostrarMenu();
                }
                else
                {
                    Utilidades.MostrarMensaje("Acceso denegado. Intente nuevamente", ConsoleColor.Red);
                    Utilidades.Pausar();
                }
            }
        }
    }
}