using Lista2D;

namespace Lista2D;

public class Nodo2D
{
    public Nodo2D siguiente;
    public Lista contenido;

    public Nodo2D(Lista l)
    {
        contenido = l;
        siguiente = null;
    }

}