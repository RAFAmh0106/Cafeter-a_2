using System.Security.Cryptography.X509Certificates;
using System.Collections.Generic;
namespace Cafetería
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Bebida> pedido = new List<Bebida>();

            //Agregar bebidas calientes
            pedido.Add(new BebidaCaliente("Cafe Americano", "Grande", 90.5f, 45.00f));
            pedido.Add(new BebidaCaliente("Chocolate Caliente espeso", "Mediano", 85.6f, 60.00f));
            pedido.Add(new BebidaCaliente("Té chai latte", "Grande", 92.0f, 70.00f));
            //Agregar bebidas frias
            pedido.Add(new BebidaFrio("Frrape de capuchino", "Mediano", 5, 70.00f));
            pedido.Add(new BebidaFrio("Té Helado de durazno", "Grande", 9, 60.00f));

            float total = 0;

            foreach(Bebida bebida in pedido)
            {
                Console.WriteLine(bebida.Preparar());
                if(bebida is BebidaCaliente caliente)
                {
                    if(caliente.temperatura > 88)
                    {
                        Console.WriteLine("[!] ADVERTENCIA: ¡Cuidado, bebida muy caliente!");
                    }
                }

                total += bebida.Precio;
                Console.WriteLine();
            }

            //Total del pedido
            Console.WriteLine("Total del pedido: $" + total.ToString("0.00"));
        }

    }
}
