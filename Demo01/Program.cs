using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo01
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Persona persona = new Persona();
            persona.Nombres = "Juan";
            persona.Apellidos = "Perez";
            Console.WriteLine($"Nombre Completo: {persona.Nombres} {persona.Apellidos}");

            Persona persona2 = new Persona();
            persona2.Nombres = "Christopher";
            persona2.Apellidos = "Lozada";
            persona2.Edad = 19;
            persona2.Direccion = "San Luis";

            Console.WriteLine($"Nombre: {persona2.Nombres} {persona2.Apellidos} | Edad: {persona2.Edad} | Direccion: {persona2.Direccion}");

            //Producto

            Producto producto = new Producto()
            {
                Nombre = "Laptop",
                Precio = 2000
            };
            Console.WriteLine($"Producto: {producto.Nombre} | Precio Final: {producto.CalcularPrecioFinal()}");

            Punto p1 = new Punto(0, 0);
            Punto p2 = new Punto(4, 0);
            Punto p3 = new Punto(0, 3);

            Rectangulo rect = new Rectangulo
            {
                Punto1 = p1,
                Punto2 = p2,
                Punto3 = p3
            };
            Console.WriteLine("");
            Console.WriteLine("Área: " + rect.CalcularArea());
            Console.WriteLine("Perímetro: " + rect.CalcularPerimetro());

            Console.Read();

        }
    }
}
