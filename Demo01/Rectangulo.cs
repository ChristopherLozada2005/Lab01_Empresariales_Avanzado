using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo01
{
    internal class Rectangulo
    {
        public Punto Punto1 { get; set; }
        public Punto Punto2 { get; set; }
        public Punto Punto3 { get; set; }

        private double CalcularBase()
        {
            return Distancia.Calcular(Punto1, Punto2);
        }
        private double CalcularAltura()
        {
            return Distancia.Calcular(Punto1, Punto3);
        }
        public double CalcularArea()
        {
            return CalcularBase() * CalcularAltura();
        }
        public double CalcularPerimetro()
        {
            return 2 * (CalcularBase() + CalcularAltura());
        }
    }
}
