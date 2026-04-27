using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FundamentosC_HdeLeon.Models
{
    //al heredar de Bebida tiene acceso a sus metodos publicos, protected e internal
    public class Cerveza : Bebida
    {
        public Cerveza():base("Cerveza",500)
        {

        }
    }
}
