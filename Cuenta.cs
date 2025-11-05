using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CajeroLitePOO
{
    public class Cuenta
    {

        public decimal Saldo { get; private set;}

        public Cuenta(decimal saldoInicial) 
        { 
            Saldo = saldoInicial;
        }

        public void Depositar(decimal monto)
        {
            if (monto <= 0)
                throw new ArgumentException("El monto debe ser mayor que cero.");

            Saldo += monto;
        }

        public void Retirar(decimal monto)
        {
            if (monto <= 0)
                throw new ArgumentException("El monto debe ser mayor que cero.");

            if (monto > Saldo)
                throw new InvalidOperationException("Fondos insuficientes.");

            Saldo -= monto;
        }

        public decimal ConsultarSaldo()
        {
            return Saldo;
        }
    }
}
