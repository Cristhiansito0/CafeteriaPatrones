using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeteriaPatrones
{
    public class PostreFactory : ProductFactory
    {
        public override IProducto CrearProducto(string tipo)
        {
            if (tipo == "3") return new Postre("Postre de la casa", 3.00);

            return new Postre("Postre genérico", 2.00);
        }
    }
}
