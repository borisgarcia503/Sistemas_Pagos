using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_Pagos.Estructura
{
    internal class TarjetaCredit: MetodoPago
    {
        public TarjetaCredit(double monto) : base(monto)
        {
        }

        public override void Pagar()
        {
            Console.WriteLine($"Pagando {Monto} con tarjeta de crédito.");
        }
    }
}
