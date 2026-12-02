namespace AgendadeContactosDinámica;

class Program
{
    static void Main(string[] args)
    {
        ListaEnlazadaAgenda agenda = new ListaEnlazadaAgenda();

        // Agregar contactos
        agenda.AgregarContacto(new Contacto(
            "Juan Pérez", "809-555-1234", "juan@gmail.com"));

        agenda.AgregarContacto(new Contacto(
            "María López", "829-555-5678", "maria@gmail.com"));

        agenda.AgregarContacto(new Contacto(
            "Pedro Díaz", "849-555-9876", "pedro@gmail.com"));

        // Mostrar todos los contactos
        Console.WriteLine("\n--- LISTA DE CONTACTOS ---");
        agenda.MostrarContactos();

        // Eliminar un contacto por nombre
        Console.WriteLine("\n--- ELIMINAR CONTACTO ---");
        agenda.EliminarContacto("María López");

        // Mostrar agenda actualizada
        Console.WriteLine("\n--- AGENDA ACTUALIZADA ---");
        agenda.MostrarContactos();
    }
}