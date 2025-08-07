using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agenda_de_Contactos_Dinámica
{
    public class Nodo
    {
        public Contacto Datos { get; set; }
        public Nodo Siguiente { get; set; }

        public Nodo(Contacto contacto)
        {
            Datos = contacto;
            Siguiente = null;
        }
    }
}
