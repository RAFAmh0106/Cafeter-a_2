using System.Security.Cryptography.X509Certificates;

namespace Cafetería
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //variables
            string nombre;
            string tamaño;
            double precio;

            //Bebida1
            Console.WriteLine("Ingrese los datos de la bebida 1");
            Console.Write("Nombre:");
            nombre = Console.ReadLine();
            Console.Write("Tamaño:");
            tamaño= Console.ReadLine();
            Console.Write("Precio:");
            precio= Convert.ToDouble(Console.ReadLine());

            Bebida bebida1 = new Bebida(nombre, tamaño, precio);

            Console.WriteLine("\n Ingrese los datos de la bebida 2");
            Console.Write("Nombre:");
            nombre = Console.ReadLine();
            Console.Write("Tamaño:");
            tamaño = Console.ReadLine();
            Console.Write("Precio:");
            precio = Convert.ToDouble(Console.ReadLine());

            Bebida bebida2 = new Bebida(nombre, tamaño, precio);

            Console.WriteLine("\n Ingrese los datos de la bebida 3");
            Console.Write("Nombre:");
            nombre = Console.ReadLine();
            Console.Write("Tamaño:");
            tamaño = Console.ReadLine();
            Console.Write("Precio:");
            precio = Convert.ToDouble(Console.ReadLine());

            Bebida bebida3 = new Bebida(nombre, tamaño, precio);

            //Aplicar descuento
            bebida1.AplicarDescuento(10);
            //Preparar bebidas
            bebida1.Preparar();
            bebida2.Preparar();
            bebida3.Preparar();

            //Mostrar descripcion de las bebidas
            Console.WriteLine("\n===Descripción de las bebidas:===");
            bebida1.MostrarDescripcion();
            bebida2.MostrarDescripcion();
            bebida3.MostrarDescripcion();

        }

    }
}
