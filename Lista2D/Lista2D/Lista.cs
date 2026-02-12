namespace Lista2D;

public class Lista
{
    public Nodo inicio;
    
    public int tamanio;
    //Al ponerse en privado (private) no se puede acceder de otro clase

    public Lista()
    {
        inicio = null;
        tamanio = 0;
    }

    public void OrdenarLista()
    {
        Nodo actuali = inicio;
        while(actuali != null)
        {
            Nodo actualj = inicio;
            while (actualj != null)
            {
                if (actuali.numero < actualj.numero)
                {
                    int temp = actuali.numero;
                    actuali.numero = actualj.numero;
                    actualj.numero = temp;
                }

                actualj = actualj.siguiente;
            }

            actuali = actuali.siguiente;
        }
    }

    public void BorrarElemento(int elemento)
    {
        if (tamanio > 0)
        {
            Nodo actual = inicio;
            int pos = 0;
            while (actual.numero != elemento && actual.siguiente != null)
            {
                actual = actual.siguiente;
                pos++;
            }

            if (actual.numero == elemento)
            {
                if (pos == 0)
                {
                    inicio = inicio.siguiente;
                }
                else
                {
                    Nodo referencia = inicio;
                    for (int i = 0; i < pos - 1; i++)
                    {
                        referencia = referencia.siguiente;
                    }
                    referencia.siguiente = referencia.siguiente.siguiente;
                }
            }
        }
    }

    public void Borrar(int pos)
    {
        if (tamanio > 0 && pos < tamanio)
        {
            if (pos == 0)
            {
                inicio = inicio.siguiente;
            }
            else
            {
                Nodo actual = inicio;
                int cont = 0;
                while (cont < pos - 1)
                {
                    actual = actual.siguiente;
                    cont++;
                }

                actual.siguiente = actual.siguiente.siguiente;
            }
        }
    }

    public void Agregar(int x)
    {
        if (tamanio == 0)
        {
            inicio = new Nodo(x);
            tamanio++;
        }
        else
        {
            Nodo actual = inicio;
            while (actual.siguiente != null)
            {
                actual = actual.siguiente;
            }

            Nodo nuevo = new Nodo(x);
            actual.siguiente = nuevo;
            tamanio++;
        }
    }

    public void Imprimir()
    {
        Nodo actual = inicio;
        while (actual != null)
        {
            Console.Write(actual.numero+" ");
            actual = actual.siguiente;
        }
        Console.WriteLine();
    }
}