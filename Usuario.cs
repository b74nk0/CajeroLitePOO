using System;


namespace CajeroLitePOO
{
    internal class Usuario
    {

        public string IdUsuario { get; private set; }
        public string Pin { get; private set; }
        public string Nombre { get; private set; }

        public Cuenta Cuenta { get; private set; }

        public Usuario(string id, string pin, string nombre, decimal saldoInicial)
        {
            IdUsuario = id;
            Pin = pin;
            Nombre = nombre;
            Cuenta = new Cuenta(saldoInicial);
        }

        public bool ValidarPin(string pinIngresado)
        {
            return Pin == pinIngresado;
        }

        public void CambiarPin( string pinActual, string nuevoPin)
        {
            if(Pin == pinActual && nuevoPin.Length == 4)
                Pin = nuevoPin;
            else
            {
                throw new Exception("PIN actual incorrecto o nuevo PIN inválido.");
            }
        }
    }
}
