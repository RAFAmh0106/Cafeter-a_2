using System;
using System.Collections.Generic;
using System.Text;

namespace Cafetería
{
    public class Bebida
    {
        //Atributos
        private string nombre;
        private string tamaño;
        private double precio;

        //Contructor 
        public Bebida(string nombre, string tamaño, double precio)
        {
            this.nombre = nombre;
            this.tamaño = tamaño;
            this.precio = precio;
        }

        //Metodo para preparar
        public void Preparar()
        {
            Console.WriteLine("\n Preparando:" + nombre + "Tamaño:" + tamaño + "Precio:" + precio);
        }

        //Metodo para aplicar descuento
        public void AplicarDescuento(double porcentaje)
        {
            double descuento = 0;
            descuento = precio * (porcentaje / 100);
            precio = precio - descuento;
        }

        //Metodo para mostrar descripcion
        public void MostrarDescripcion()
        {
            Console.WriteLine($"Esto es un {nombre} de tamaño {tamaño} con un precio de ${precio}");
        }
    }
}
