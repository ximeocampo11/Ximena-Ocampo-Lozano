using System;

class Nodo
{
    public int Dato;
    public Nodo Siguiente;

    public Nodo(int dato)
    {
        Dato = dato;
        Siguiente = null;
    }
}

class Program
{
    static void Main()
    {
        Nodo nodo1 = new Nodo(10);
        Nodo nodo2 = new Nodo(20);
        Nodo nodo3 = new Nodo(30);
        Nodo nodo4 = new Nodo(40);

        nodo1.Siguiente = nodo2;
        nodo2.Siguiente = nodo3;
        nodo3.Siguiente = nodo4;

        Nodo cabeza = nodo1;
        Nodo actual = cabeza;
        int contador = 0;
        int suma = 0;

        Console.WriteLine("NODOS ENLAZADOS");
        while (actual != null)
        {
            Console.Write(actual.Dato + " -> ");
            suma += actual.Dato;
            contador++;
            actual = actual.Siguiente;
        }
        Console.WriteLine("NULL");

        Console.WriteLine($"Cantidad de nodos: {contador}");
        Console.WriteLine($"Suma de los datos: {suma}");
        if (contador > 0)
            Console.WriteLine($"Promedio: {(double)suma / contador:F2}");
    }
}
  