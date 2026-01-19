using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeteriaPatrones
{
    public class PagoEfectivo : IStrategyPago
    {
        public void ProcesarPago(double monto)
        {
            Console.WriteLine($"    > Pagando en EFECTIVO: ${monto:0.00}");
            Console.WriteLine("    > (Simulación) Entrega de cambio / dinero recibido.");
        }

        public string Nombre() => "Efectivo";
    }
}
