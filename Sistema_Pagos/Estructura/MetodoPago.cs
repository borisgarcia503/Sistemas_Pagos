using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_Pagos.Estructura
{
    public class MetodoPago
    {
        public double Monto { get; set; }

        public MetodoPago(double monto)
        {
                Monto = monto;
        }
        public virtual void Pagar()
        {
            Console.WriteLine($"Pagando {Monto} con el método de pago.");
        }
    }
}
