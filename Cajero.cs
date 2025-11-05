using System;
using System.Collections.Generic;


namespace CajeroLitePOO
{
    internal class Cajero
    {
        private List<Usuario> usuarios;
        private Usuario usuarioActual;

        public Cajero()
        {
            usuarios = new List<Usuario>
            {
                new Usuario("1001", "1234", "Miguel Angel", 500000m),
                new Usuario("1002", "5678", "Jhony", 1200000m)
            };
        }

        //Inicio de sesión
        public bool IniciarSesion()
        {
            Utilidades.MostrarEncabezado("=== Inicio de Sesión ===");
            Console.Write("Ingrese su ID de usuario: ");
            string id = Console.ReadLine()?.Trim() ?? "";

            Usuario usuario = usuarios.Find(u => u.IdUsuario == id);

            if (usuario == null)
            {
                Utilidades.MostrarMensaje("Usuario no encontrado.", ConsoleColor.Red);
                return false;
            }

            Console.Write("Ingrese su PIN: ");
            string pin = Utilidades.LeerPinOculto();

            if (!usuario.ValidarPin(pin))
            {
                Utilidades.MostrarMensaje("PIN incorrecto.", ConsoleColor.Red);
                return false;
            }

            usuarioActual = usuario;
            Utilidades.MostrarMensaje($"Bienvenido, {usuario.Nombre}", ConsoleColor.Green);
            return true;
        }

        //Menu principal
        public void MostrarMenu()
        {
            bool continuar = true;

            while (continuar)
            {
                Utilidades.MostrarEncabezado($"Usuario: {usuarioActual.Nombre}");
                Console.WriteLine("1. Consultar Saldo");
                Console.WriteLine("2. Depositar Dinero");
                Console.WriteLine("3. Retirar Dinero");
                Console.WriteLine("4. Cambiar PIN");
                Console.WriteLine("5. Cerrar sesión");
                Console.WriteLine("6. Salir del programa");


                Console.Write("Seleccione una opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.WriteLine($"Saldo actual: {usuarioActual.Cuenta.ConsultarSaldo():C}");
                        Utilidades.Pausar();
                        break;

                    case "2":
                        Console.Write("Monto a depositar: ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal montoDep))
                        {
                            try
                            {
                                usuarioActual.Cuenta.Depositar(montoDep);
                                Utilidades.MostrarMensaje($"Depósito exitoso. Su nuevo saldo es: {usuarioActual.Cuenta.Saldo:C}", ConsoleColor.Green);
                            }
                            catch (Exception ex)
                            {
                                Utilidades.MostrarMensaje(ex.Message, ConsoleColor.Yellow);
                            }
                        }
                        else
                        {
                            Utilidades.MostrarMensaje("Monto inválido.", ConsoleColor.Red);
                        }

                        Utilidades.Pausar();
                        break;

                    case "3":
                        Console.WriteLine("Monto a retirar: ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal montoRet))
                        {
                            try
                            {
                                usuarioActual.Cuenta.Retirar(montoRet);
                                Utilidades.MostrarMensaje($"Retiro exitoso. Su nuevo saldo es: {usuarioActual.Cuenta.Saldo:C}", ConsoleColor.Green);
                            }
                            catch (Exception ex)
                            {
                                Utilidades.MostrarMensaje(ex.Message, ConsoleColor.Yellow);
                            }
                        }
                        else
                        {
                            Utilidades.MostrarMensaje("Monto inválido.", ConsoleColor.Red);
                        }
                        Utilidades.Pausar();
                        break;

                    case "4":
                        Console.Write("Ingrese su PIN actual: ");
                        string pinActual = Utilidades.LeerPinOculto();
                        Console.Write("Ingrese su nuevo PIN (4 dígitos): ");
                        string nuevoPin = Utilidades.LeerPinOculto();
                        try
                        {
                            usuarioActual.CambiarPin(pinActual, nuevoPin);
                            Utilidades.MostrarMensaje("PIN cambiado exitosamente.", ConsoleColor.Green);
                        }
                        catch (Exception ex)
                        {
                            Utilidades.MostrarMensaje(ex.Message, ConsoleColor.Yellow);
                        }
                        Utilidades.Pausar();
                        break;

                    case "5":
                        Utilidades.MostrarMensaje("Cerrando sesión...", ConsoleColor.Cyan);
                        usuarioActual = null;
                        continuar = false;
                        Utilidades.Pausar();
                        break;

                    case "6":
                        Utilidades.MostrarMensaje("Saliendo del programa...", ConsoleColor.Cyan);
                        Environment.Exit(0);
                        break;

                    default:
                        Utilidades.MostrarMensaje("Opción inválida. Intente nuevamente.", ConsoleColor.Yellow);
                        Utilidades.Pausar();
                        break;
                }
            }
        }
    }
}
