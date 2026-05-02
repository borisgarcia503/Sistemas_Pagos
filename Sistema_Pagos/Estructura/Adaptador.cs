using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_Pagos.Estructura
{
    public class Adaptador : Externo
    {
        private readonly Externo _externo;

        public Adaptador(Externo sdk)
        {
            _externo = sdk;
        }
        public void RealizarOperacion(double cantidad)
        {

            decimal montoAdaptado = (decimal)cantidad;

        
            _externo.salida(montoAdaptado, "USD");
        }
    }

}
