using System;
using System.Globalization;

public class NodoProducto
{
    public int Codigo;
    public string Nombre;
    public decimal Precio;
    public int Cantidad;
    public NodoProducto Siguiente;

    public NodoProducto(int codigo, string nombre, decimal precio, int cantidad)
    {
        Codigo = codigo;
        Nombre = nombre;
        Precio = precio;
        Cantidad = cantidad;
        Siguiente = null;
    }
}

class Program
{
    static void Main()
    {
        CultureInfo cultura = new CultureInfo("es-CO");

        NodoProducto prod1 = new NodoProducto(101, "Teclado", 45000m, 5);
        NodoProducto prod2 = new NodoProducto(102, "Mouse", 25000m, 10);
        NodoProducto prod3 = new NodoProducto(103, "Monitor", 550000m, 3);
        NodoProducto prod4 = new NodoProducto(104, "Audifonos", 85000m, 6);
        NodoProducto prod5 = new NodoProducto(105, "Webcam", 120000m, 4);

        prod1.Siguiente = prod2;
        prod2.Siguiente = prod3;
        prod3.Siguiente = prod4;
        prod4.Siguiente = prod5;

        NodoProducto cabeza = prod1;

        Console.WriteLine("=== INVENTARIO INICIAL (5 PRODUCTOS) ===");
        MostrarYProcesarInventario(cabeza, cultura);

        NodoProducto prod6 = new NodoProducto(106, "Silla ergonomica", 780000m, 2);
        prod5.Siguiente = prod6;

        Console.WriteLine("\n=== INVENTARIO ACTUALIZADO (6 PRODUCTOS) ===");
        MostrarYProcesarInventario(cabeza, cultura);
    }

    static void MostrarYProcesarInventario(NodoProducto cabeza, CultureInfo cultura)
    {
        NodoProducto actual = cabeza;
        decimal valorTotalInventario = 0m;
        NodoProducto mayorPrecio = actual;

        while (actual != null)
        {
            Console.WriteLine(
                "Codigo: " + actual.Codigo +
                " | Nombre: " + actual.Nombre +
                " | Precio: " + actual.Precio.ToString("C0", cultura) +
                " | Cantidad: " + actual.Cantidad
            );

            valorTotalInventario += actual.Precio * actual.Cantidad;

            if (mayorPrecio == null || actual.Precio > mayorPrecio.Precio)
            {
                mayorPrecio = actual;
            }

            actual = actual.Siguiente;
        }

        Console.WriteLine("\nValor total del inventario: " + valorTotalInventario.ToString("C0", cultura));

        if (mayorPrecio != null)
        {
            Console.WriteLine(
                "Producto con mayor precio unitario: " + mayorPrecio.Nombre +
                " (Codigo: " + mayorPrecio.Codigo +
                ", Precio: " + mayorPrecio.Precio.ToString("C0", cultura) + ")"
            );
        }
    }
}