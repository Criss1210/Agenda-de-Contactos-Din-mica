using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agenda_de_Contactos_Dinámica
{
    public class ListaEnlazadaAgenda
    {
        private Nodo cabeza;

        public ListaEnlazadaAgenda()
        {
            cabeza = null;
        }

        // Agrega un contacto al final
        public void AgregarContacto(Contacto contacto)
        {
            Nodo nuevo = new Nodo(contacto);
            if (cabeza == null)
            {
                cabeza = nuevo;
            }
            else
            {
                Nodo actual = cabeza;
                while (actual.Siguiente != null)
                {
                    actual = actual.Siguiente;
                }
                actual.Siguiente = nuevo;
            }
        }

        // Elimina un contacto por nombre
        public void EliminarContacto(string nombre)
        {
            if (cabeza == null)
            {
                Console.WriteLine("La lista esta vacia");
                return;
            }

            if (cabeza.Datos.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))
            {
                cabeza = cabeza.Siguiente;
                Console.WriteLine($"Contacto '{nombre}' eliminado");
                return;
            }

            Nodo actual = cabeza;
            Nodo anterior = null;

            while (actual != null && !actual.Datos.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))
            {
                anterior = actual;
                actual = actual.Siguiente;
            }

            if (actual == null)
            {
                Console.WriteLine($"Contacto '{nombre}' no encontrado");
            }
            else
            {
                anterior.Siguiente = actual.Siguiente;
                Console.WriteLine($"Contacto '{nombre}' eliminado");
            }
        }

        // Muestra todos los contactos
        public void MostrarContactos()
        {
            if (cabeza == null)
            {
                Console.WriteLine("La agenda esta vacia");
                return;
            }

            Nodo actual = cabeza;
            while (actual != null)
            {
                Console.WriteLine(actual.Datos.ToString());
                actual = actual.Siguiente;
            }
        }
    }
}
