namespace Agenda_de_Contactos_Dinámica
{
    using System;

    class Program
    {
        static void Main()
        {
            ListaEnlazadaAgenda agenda = new ListaEnlazadaAgenda();
            bool salir = false;

            while (!salir)
            {
                Console.WriteLine("\n......AGENDA DE CONTACTOS......");
                Console.WriteLine("1. Agregar contacto");
                Console.WriteLine("2. Eliminar contacto");
                Console.WriteLine("3. Mostrar todos los contactos");
                Console.WriteLine("4. Salir");
                Console.Write("Selecciona una opción (1-4): ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.Write("Nombre: ");
                        string nombre = Console.ReadLine();

                        Console.Write("Telefono: ");
                        string telefono = Console.ReadLine();

                        Console.Write("Correo: ");
                        string correo = Console.ReadLine();

                        agenda.AgregarContacto(new Contacto(nombre, telefono, correo));
                        Console.WriteLine("Contacto agregado correctamente");
                        break;

                    case "2":
                        Console.Write("Nombre del contacto a eliminar: ");
                        string nombreEliminar = Console.ReadLine();
                        agenda.EliminarContacto(nombreEliminar);
                        break;

                    case "3":
                        Console.WriteLine("\nLista de contactos:");
                        agenda.MostrarContactos();
                        break;

                    case "4":
                        salir = true;
                        Console.WriteLine("Saliendo de la agenda ¡Hasta luego!");
                        break;

                    default:
                        Console.WriteLine("Opcion no válida, intenta de nuevo");
                        break;
                }
            }
        }
    }
}
