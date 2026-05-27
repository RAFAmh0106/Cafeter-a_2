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
        private float precio;

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public string Tamaño
        {
            get { return tamaño; }
            set { tamaño = value; }
        }

        public float Precio
        {
            get { return precio; }
            set
            {
                if(value > 0)
                {
                    precio = value;
                }
                else
                {
                    Precio = -1;
                }
            }
        }

        //Constructor
        public Bebida(string _nombre, string _tamaño, float _precio)
        {
            Nombre = _nombre;
            Tamaño = _tamaño;
            Precio = _precio;
        }

        //Metodo virtual
        public virtual string Preparar()
        {
            return "Estamos preparando un:" + Nombre + "de tamaño:" + Tamaño;
        }

        //Metodo para aplicar descuento
        public void Descuento(float descuento)
        {
            Precio = Precio * (1 - (descuento/ 100));
            precio= precio- descuento;
        }
    }
}
