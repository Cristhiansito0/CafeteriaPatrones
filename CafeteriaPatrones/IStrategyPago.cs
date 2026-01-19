using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeteriaPatrones
{
    public interface IStrategyPago
    {
        void ProcesarPago(double monto);
        string Nombre();
    }

}
