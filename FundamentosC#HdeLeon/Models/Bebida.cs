using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FundamentosC_HdeLeon.Models
{
    public class Bebida
    {
        public string Nombre { get; set; }
        public int Cantidad { get; set; }

        //El constructor es un metodo, no tiene tipo, no regresa tipo, puede ser privado o público
        public Bebida(string Nombre, int Cantidad)
        {
            this.Nombre = Nombre; 
            this.Cantidad = Cantidad;
        }

        public void Beberse(int CuantoBebio)
        {
            this.Cantidad -= CuantoBebio;
        }
    }
}
