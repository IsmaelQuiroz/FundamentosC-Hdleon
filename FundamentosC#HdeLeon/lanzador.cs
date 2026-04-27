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
    }
}
