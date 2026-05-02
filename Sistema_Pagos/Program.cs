using Sistema_Pagos.Estructura;

class Program
{
    static void Main()
    {
        List<MetodoPago> pagos = new List<MetodoPago>();
      
        pagos.Add(new TarjetaCredit(100));

        foreach (var pago in pagos)
        {
            pago.Pagar();
        }
    }
}
