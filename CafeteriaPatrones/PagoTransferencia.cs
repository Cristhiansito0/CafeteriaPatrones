using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeteriaPatrones
{
    public class PagoTransferencia : IStrategyPago
    {
        public void ProcesarPago(double monto)
        {
            Console.WriteLine($"    > Pagando por TRANSFERENCIA: ${monto:0.00}");
            Console.WriteLine("    > (Simulación) Comprobante enviado.");
        }

        public string Nombre() => "Transferencia";
    }
}
