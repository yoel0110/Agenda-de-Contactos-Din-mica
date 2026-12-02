namespace AgendadeContactosDinámica;

public class ListaEnlazadaAgenda
{
    private Nodo? cabeza;

    // Agregar un contacto al final
    // Notación: O(n)
    public void AgregarContacto(Contacto contacto)
    {
        Nodo nuevoNodo = new Nodo(contacto);

        if (cabeza == null)
        {
            cabeza = nuevoNodo;
            return;
        }

        Nodo actual = cabeza;

        while (actual.Siguiente != null)
        {
            actual = actual.Siguiente;
        }

        actual.Siguiente = nuevoNodo;

        Console.WriteLine("Contacto agregado correctamente.");
    }

    // Eliminar un contacto por nombre
    // Notación: O(n)
    public void EliminarContacto(string nombre)
    {
        if (cabeza == null)
        {
            Console.WriteLine("La agenda está vacía.");
            return;
        }

        // Verificar si el contacto está en la cabeza
        if (cabeza.Dato.Nombre.Equals(
            nombre, StringComparison.OrdinalIgnoreCase))
        {
            cabeza = cabeza.Siguiente;
            Console.WriteLine("Contacto eliminado correctamente.");
            return;
        }

        Nodo? actual = cabeza;

        while (actual.Siguiente != null)
        {
            if (actual.Siguiente.Dato.Nombre.Equals(
                nombre, StringComparison.OrdinalIgnoreCase))
            {
                actual.Siguiente = actual.Siguiente.Siguiente;

                Console.WriteLine("Contacto eliminado correctamente.");
                return;
            }

            actual = actual.Siguiente;
        }

        Console.WriteLine("No se encontró el contacto.");
    }

    // Mostrar todos los contactos
    // Notación: O(n)
    public void MostrarContactos()
    {
        if (cabeza == null)
        {
            Console.WriteLine("La agenda está vacía.");
            return;
        }

        Nodo? actual = cabeza;

        Console.WriteLine("\n===== AGENDA DE CONTACTOS =====");

        while (actual != null)
        {
            Console.WriteLine($"Nombre: {actual.Dato.Nombre}");
            Console.WriteLine($"Teléfono: {actual.Dato.Telefono}");
            Console.WriteLine($"Correo: {actual.Dato.CorreoElectronico}");
            Console.WriteLine("-------------------------------");

            actual = actual.Siguiente;
        }
    }
}