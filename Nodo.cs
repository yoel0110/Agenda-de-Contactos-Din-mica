namespace AgendadeContactosDinámica;

public class Nodo
{
    public Contacto Dato { get; set; }
    public Nodo? Siguiente { get; set; }

    public Nodo(Contacto dato)
    {
        Dato = dato;
        Siguiente = null;
    }
}