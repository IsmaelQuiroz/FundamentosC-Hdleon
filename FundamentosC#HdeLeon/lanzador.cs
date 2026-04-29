using FundamentosC_HdeLeon.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace FundamentosC_HdeLeon
{
    public static class lanzador
    {
        public static void clases1()
        {
            Console.WriteLine("-------------Bebida-----------------");
            Bebida bebida = new Bebida("Coca Cola", 1000);
            bebida.Beberse(500);
            Console.WriteLine($"Bebida: {bebida.Nombre}, Se Bebieron:500, Restante: {bebida.Cantidad}");

            Console.WriteLine("\n-------------Cerveza-----------------");
            Cerveza cerveza = new Cerveza();
            Console.WriteLine($"Cerveza: {cerveza.Nombre}, Cantidad:{cerveza.Cantidad}");
            cerveza.Beberse(200);
            Console.WriteLine($"Cerveza: {cerveza.Nombre}, Se Bebieron:200, Restante:{cerveza.Cantidad}");

            Console.WriteLine("\n-------------Vino-----------------");
            Vino vino = new Vino(230);
            Console.WriteLine($"Vino: {vino.Nombre}, Cantidad:{vino.Cantidad}");
            vino.Beberse(100);
            Console.WriteLine($"Vino: {vino.Nombre}, Se Bebieron 100, Restante:{vino.Cantidad}");
        }

        public static void arreglos()
        {
            //Declaracion de arreglos

            int[] calificaciones = new int[5] { 6, 6, 8, 10, 9 };
            int numero = calificaciones[4];
            Console.WriteLine($"Lectura Simple calificaciones[4]: {numero}");

            Console.WriteLine("\nLectura con For:");

            string textToPrint = "";
            for (int i = 0; i < calificaciones.Length; i++)
            {
                //string impresion = $"{i} => {calificaciones[i]},";
                textToPrint += $"{calificaciones[i]},";
                if (i == calificaciones.Length - 1)
                {
                    textToPrint = textToPrint.Remove(textToPrint.Length - 1, 1);
                }
            }
            Console.WriteLine(textToPrint);

            Console.WriteLine("\nLectura con foreach:");
            textToPrint = "";
            foreach (int valor in calificaciones)
            {
                textToPrint += $"{valor},";
            }
            Console.WriteLine(textToPrint.Remove(textToPrint.Length - 1));
        }


        public static void listas()
        {
            List<int> tallas = new List<int>() { 1,2,3,6,5,7,8,4,9};
            tallas.Add(12);
            tallas.Add(11);
            tallas.Remove(12);
            Console.WriteLine("Imprime lista:");
            foreach(int valor in tallas){
                Console.WriteLine($"{valor},");
            }

            Console.WriteLine("\n Listas de Objetos");
            //Formas de crear listas de objetos

           
        }
    }
}
