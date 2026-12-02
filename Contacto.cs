namespace AgendadeContactosDinámica;
public class Contacto
{
    public string Nombre { get; set; }
    public string Telefono { get; set; }
    public string CorreoElectronico { get; set; }

    public Contacto(string nombre, string telefono, string correoElectronico)
    {
        Nombre = nombre;
        Telefono = telefono;
        CorreoElectronico = correoElectronico;
    }
}