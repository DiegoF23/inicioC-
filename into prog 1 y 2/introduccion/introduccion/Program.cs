using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace introduccion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hola mundo en c#");
            Console.WriteLine("Sistema de Gestion de Stock");

            string nombre = "Laptop";
            int stock = 10;
            decimal precio = 1500.50m;
            bool activo = true;


            Console.WriteLine("---------------------------------------");
            Console.WriteLine("Producto: ");
            Console.WriteLine("Nombre: " + nombre);
            Console.WriteLine("Stock: " + stock + " Und");
            Console.WriteLine("$ " + precio);

            Console.WriteLine("---------------------------------------");

            Console.WriteLine("Ingrese el nombre del producto: ");
            //nombre = Console.ReadLine();
            //Console.WriteLine("Nuevo Producto Ingresado: "+nombre);

            stock = 0;


            if (stock > 0)

            {
                Console.WriteLine("tenemos stock disponible");
            }
            else
            {
                Console.WriteLine("No tenemos stock disponible");
            }


            for (int i = 0; i < 3; i = i + 1)

            {
                Console.WriteLine("Iteracion " + i);
            }


            Console.WriteLine("---------------------------------------");

            void Saludar()
            {
                Console.WriteLine("Hola desde una funcion");
            }

            Saludar();

            int Sumar()
            {
                return 5 + 3;
            }

            int resultado = Sumar();
            Console.WriteLine(resultado);

            int SumarP(int a, int b)
            {
                return a + b;
            }


            Console.WriteLine(SumarP(10, 20));
            Console.WriteLine(SumarP(4, 6));
            Console.WriteLine(SumarP(0, 5));
            Console.WriteLine(SumarP(20, 20));


            void MostrarProducto(string Nombre, decimal Precio)
            {
                Console.WriteLine("Producto: " + Nombre);
                Console.WriteLine("Precio: $" + Precio);

            }
            MostrarProducto("Heladera", 800);
            MostrarProducto("Televisor", 500);
            MostrarProducto("Laptop", 1800);
            MostrarProducto("DVD", 300);
        }


        public abstract class Producto
        {
            public int Codigo { get; set; } // Aqui aplicamos Herencia 
            public string Nombre { get; set; }
            public decimal Precio { get; set; }

            public abstract decimal CalcularPrecioFinal();
        }


        // public class Televisor : Producto 
        // string tipode pantalla = "LED";
        // string pulgadas = "32";
        //public override decimal CalcularPrecioFinal()
        //{
        //    return Precio * 1.10m;
        // }
    }
}

