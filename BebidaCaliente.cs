using System;
using System.Collections.Generic;
using System.Text;

namespace Cafetería
{
    internal class BebidaCaliente : Bebida
    {
        private float Temperatura;

        public float temperatura
        {
            get { return Temperatura; }
            set { Temperatura = value; }
        }

        //constructor
        public BebidaCaliente(string _nombre, string _tamaño, float _temperatura, float _precio): base(_nombre, _tamaño, _precio)
        {
            Temperatura = _temperatura;
        }

        public override string Preparar()
        {
           return "Estamos preparando un:" + Nombre + " Caliente a una temperatura de:" + Temperatura + "°C Tamaño:" + Tamaño + " Precio: $" + Precio.ToString("0.00");
        }
    }
}
