using System;

namespace Sistema_Pagos.Estructura
{
    public interface IAdapter
    {
        void metodoPay(double amount);
    }

    public class TarjetaCredit : IAdapter
    {
        public void metodoPay(double amount)
        {
            Console.WriteLine($"Pagando {amount} con tarjeta de crédito.");
        }
    }
}
