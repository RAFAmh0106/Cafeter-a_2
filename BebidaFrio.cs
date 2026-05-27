using System;
using System.Collections.Generic;
using System.Text;

namespace Cafetería
{
    internal class BebidaFrio : Bebida
    {
        private int CantidadHielo;
        
        public int cantidadHielo
        {
            get { return CantidadHielo; }
            set { CantidadHielo = value;}
        }

        //constructor 
        public BebidaFrio(string _nombre, string _tamaño, int _cantidadHielo, float _precio):base(_nombre, _tamaño, _precio)
        {
            CantidadHielo = _cantidadHielo;
        }

        public override string Preparar()
        {
            return "Estamos preparando un:" + Nombre + " Helado con" + CantidadHielo + " cubos de hielo tamaño:" + Tamaño + " Precio: $" + Precio.ToString("0.00");
        }
    }
}
