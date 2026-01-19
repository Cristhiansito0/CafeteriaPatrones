using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeteriaPatrones
{
    public class PagoTarjeta : IStrategyPago
    {
        public void ProcesarPago(double monto)
        {
            Console.WriteLine($"    > Pagando con TARJETA: ${monto:0.00}");
            Console.WriteLine("    > (Simulación) Aprobado por el banco.");
        }

        public string Nombre() => "Tarjeta";
    }
}
