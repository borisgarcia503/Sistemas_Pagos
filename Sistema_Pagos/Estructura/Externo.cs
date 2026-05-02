using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_Pagos.Estructura
{
    public class Externo
    {
        public void salida(decimal amount, string currencyCode)
        {
            Console.WriteLine($"Cargo de {amount} {currencyCode} procesado en servidores externos.");
        }
    }
}
