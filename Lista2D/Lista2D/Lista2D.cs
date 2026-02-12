namespace Lista2D;

public class Lista2D
{
    public int tamanio;
    public Nodo2D inicio;
    
    public Lista2D()
    {
        tamanio = 0;
        inicio = null;
    }

    public void Imprimir()
    {
        Nodo2D referencia = inicio;
        while (referencia != null)
        {
            Nodo actual = referencia.contenido.inicio;
            while (actual != null)
            {
                Console.Write(actual.numero + " ");
                actual = actual.siguiente;
            }
            Console.WriteLine();
            referencia = referencia.siguiente;
        }
    }

    public void BorrarLista(int pos)
    {
        Nodo2D referencia = inicio;
        for (int i = 0; i < pos -1; i++)
        {
            referencia = referencia.siguiente;
        }
        referencia.siguiente = referencia.siguiente.siguiente;
        tamanio--;
    }

    public void AgregarLista(Nodo2D nodo)
    {
        if (tamanio == 0)
        {
            inicio = nodo;
            tamanio++;
        }
        else
        {
            Nodo2D referencia = inicio;
            
            while (referencia.siguiente != null)
            {
                referencia = referencia.siguiente;
            }
            referencia.siguiente = nodo;
        }
    }
}