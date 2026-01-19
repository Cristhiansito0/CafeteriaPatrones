using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeteriaPatrones
{
    public abstract class ProductFactory
    {
        public abstract IProducto CrearProducto(string tipo);
    }

}
