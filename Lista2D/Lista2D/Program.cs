namespace Lista2D;

class Program
{
    static void Main(string[] args)
    {
        
        Lista uno = new Lista();
        uno.Agregar(9);
        uno.Agregar(8);
        uno.Agregar(7);
        uno.Agregar(10);
        
        Lista dos = new Lista();
        dos.Agregar(6);
        dos.Agregar(5);
        dos.Agregar(4);
        
        Lista tres = new Lista();
        tres.Agregar(3);
        tres.Agregar(2);
        tres.Agregar(1);
        tres.Agregar(10);
        tres.Agregar(11);

        Nodo2D lista1 = new Nodo2D(uno);
        Nodo2D lista2 = new Nodo2D(dos);
        Nodo2D lista3 = new Nodo2D(tres);
        
        Lista2D bidimensional = new Lista2D();
        bidimensional.AgregarLista(lista1);
        bidimensional.AgregarLista(lista2);
        bidimensional.AgregarLista(lista3);
        
        Console.WriteLine("Lista de listas original");
        bidimensional.Imprimir();
        
        bidimensional.BorrarLista(pos: 3);
        Console.WriteLine("Lista de listas borrando la segunda posición");
        bidimensional.Imprimir();
    }
}