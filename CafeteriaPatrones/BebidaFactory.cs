using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeteriaPatrones
{
    public class BebidaFactory : ProductFactory
    {
        public override IProducto CrearProducto(string tipo)
        {
            if (tipo == "1") return new Bebida("Cappuccino", 2.50);
            if (tipo == "2") return new Bebida("Té con leche", 2.00);

            return new Bebida("Bebida genérica", 1.50);
        }
    }

}
