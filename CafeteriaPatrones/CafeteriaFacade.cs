using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeteriaPatrones
{
    public class CafeteriaFacade
    {
        private readonly BebidaFactory bebidaFactory = new BebidaFactory();
        private readonly PostreFactory postreFactory = new PostreFactory();

        // Extras (simples)
        private const double PRECIO_LECHE = 0.50;
        private const double PRECIO_CHOCOLATE = 0.75;
        private const double PRECIO_SHOT = 1.00;

        public IProducto PedirProducto(string opcion, bool leche, bool chocolate, bool shotExtra)
        {
            LogFacade($"Pedido recibido. Opción = {opcion}");

            IProducto baseProd;

            if (opcion == "1" || opcion == "2")
            {
                LogFactory("Usando BebidaFactory...");
                baseProd = bebidaFactory.CrearProducto(opcion);
                return AplicarExtras(baseProd, leche, chocolate, shotExtra);
            }
            else if (opcion == "3")
            {
                LogFactory("Usando PostreFactory...");
                baseProd = postreFactory.CrearProducto(opcion);
                return baseProd; // postre sin extras para mantenerlo simple
            }
            else
            {
                LogFacade("Opción inválida. Se creará producto genérico.");
                LogFactory("Usando BebidaFactory (fallback)...");
                baseProd = bebidaFactory.CrearProducto("0");
                return baseProd;
            }
        }

        private IProducto AplicarExtras(IProducto p, bool leche, bool chocolate, bool shotExtra)
        {
            double total = p.GetPrecio();
            string nombre = p.GetNombre();

            LogFacade("Aplicando extras (si hay)...");
            if (leche)
            {
                total += PRECIO_LECHE;
                nombre += " + Leche";
                LogFacade("Extra agregado: Leche");
            }
            if (chocolate)
            {
                total += PRECIO_CHOCOLATE;
                nombre += " + Chocolate";
                LogFacade("Extra agregado: Chocolate");
            }
            if (shotExtra)
            {
                total += PRECIO_SHOT;
                nombre += " + Shot Extra";
                LogFacade("Extra agregado: Shot Extra");
            }

            // devolvemos un "producto final"
            return new Bebida(nombre, total);
        }

        public void Pagar(IStrategyPago estrategia, double total)
        {
            LogFacade($"Iniciando pago de ${total:0.00}");
            LogStrategy($"Estrategia seleccionada: {estrategia.Nombre()}");

            estrategia.ProcesarPago(total);

            LogFacade("Pago completado.");
        }

        private void LogFactory(string msg) => Console.WriteLine($"[FACTORY] {msg}");
        private void LogFacade(string msg) => Console.WriteLine($"[FACADE ] {msg}");
        private void LogStrategy(string msg) => Console.WriteLine($"[STRATEGY] {msg}");
    }
}
