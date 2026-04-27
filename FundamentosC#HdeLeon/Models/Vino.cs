using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FundamentosC_HdeLeon.Models
{
    public class Vino : Bebida
    {
        //Se pueden poner valor por defecto a los ultimos parametros de una funcion
        //cuando se cree un vino pedira un parametro obligado la cantidad y el Nombre opcional
        public Vino(int Cantidad, string Nombre="Lambrusco")
            :base(Nombre,Cantidad) 
        {

        }
    }
}
