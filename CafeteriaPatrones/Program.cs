using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeteriaPatrones
{
    internal class Program
    {
        static void Main()
        {
            var facade = new CafeteriaFacade();
            var carrito = new List<IProducto>();

            Console.WriteLine("=== CAFETERIA (Factory + Facade + Strategy) ===");

            bool salir = false;
            while (!salir)
            {
                Console.WriteLine("\n--- MENU ---");
                Console.WriteLine("1) Cappuccino");
                Console.WriteLine("2) Té con leche");
                Console.WriteLine("3) Postre de la casa");
                Console.WriteLine("4) Ver carrito");
                Console.WriteLine("5) Pagar");
                Console.WriteLine("0) Salir");
                Console.Write("Elige una opción: ");
                string op = Console.ReadLine();

                if (op == "0")
                {
                    salir = true;
                }
                else if (op == "1" || op == "2" || op == "3")
                {
                    bool leche = false, chocolate = false, shot = false;

                    if (op == "1" || op == "2") // bebidas
                    {
                        leche = PreguntarSi("¿Agregar leche? (+$0.50) [s/n]: ");
                        chocolate = PreguntarSi("¿Agregar chocolate? (+$0.75) [s/n]: ");
                        shot = PreguntarSi("¿Agregar shot extra? (+$1.00) [s/n]: ");
                    }

                    Console.WriteLine("\n--- PROCESO DE PEDIDO ---");
                    var producto = facade.PedirProducto(op, leche, chocolate, shot);

                    carrito.Add(producto);
                    Console.WriteLine($"\n✅ Agregado al carrito: {producto.GetNombre()}  (${producto.GetPrecio():0.00})");
                }
                else if (op == "4")
                {
                    MostrarCarrito(carrito);
                }
                else if (op == "5")
                {
                    if (carrito.Count == 0)
                    {
                        Console.WriteLine("Carrito vacío. Agrega algo primero.");
                        continue;
                    }

                    double total = CalcularTotal(carrito);
                    Console.WriteLine($"\nTotal a pagar: ${total:0.00}");

                    var estrategia = ElegirPago();
                    Console.WriteLine("\n--- PROCESO DE PAGO ---");
                    facade.Pagar(estrategia, total);

                    carrito.Clear();
                    Console.WriteLine("🧾 Ticket listo. Carrito limpiado.");
                }
                else
                {
                    Console.WriteLine("Opción inválida.");
                }
            }

            Console.WriteLine("\nFin del programa.");
        }

        static bool PreguntarSi(string texto)
        {
            Console.Write(texto);
            string r = Console.ReadLine().Trim().ToLower();
            return (r == "s" || r == "si" || r == "sí");
        }

        static void MostrarCarrito(List<IProducto> carrito)
        {
            Console.WriteLine("\n--- CARRITO ---");
            if (carrito.Count == 0)
            {
                Console.WriteLine("(vacío)");
                return;
            }

            for (int i = 0; i < carrito.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {carrito[i].GetNombre()} - ${carrito[i].GetPrecio():0.00}");
            }

            Console.WriteLine($"TOTAL: ${CalcularTotal(carrito):0.00}");
        }

        static double CalcularTotal(List<IProducto> carrito)
        {
            double total = 0;
            foreach (var p in carrito) total += p.GetPrecio();
            return total;
        }

        static IStrategyPago ElegirPago()
        {
            Console.WriteLine("\nMétodo de pago:");
            Console.WriteLine("1) Efectivo");
            Console.WriteLine("2) Tarjeta");
            Console.WriteLine("3) Transferencia");
            Console.Write("Elige: ");
            string op = Console.ReadLine();

            if (op == "1") return new PagoEfectivo();
            if (op == "2") return new PagoTarjeta();
            return new PagoTransferencia();
        }
    }
}

