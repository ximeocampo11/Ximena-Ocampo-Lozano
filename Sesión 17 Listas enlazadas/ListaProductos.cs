
using System;

public class ListaProductos
{
    private NodoProducto? cabeza;

    public ListaProductos()
    {
        cabeza = null;
    }

    // Verificar si la lista está vacía.
    public bool EstaVacia()
    {
        return cabeza == null;
    }

    // Buscar un producto por su código.
    public Producto? BuscarProducto(int codigo)
    {
        NodoProducto? actual = cabeza;

        while (actual != null)
        {
            if (actual.Dato.Codigo == codigo)
                return actual.Dato;

            actual = actual.Siguiente;
        }

        return null;
    }

    // Insertar un producto al inicio.
    public bool InsertarInicio(Producto producto)
    {
        if (BuscarProducto(producto.Codigo) != null)
            return false;

        NodoProducto nuevo = new NodoProducto(producto);
        nuevo.Siguiente = cabeza;
        cabeza = nuevo;

        return true;
    }

    // Insertar un producto al final.
    public bool InsertarFinal(Producto producto)
    {
        if (BuscarProducto(producto.Codigo) != null)
            return false;

        NodoProducto nuevo = new NodoProducto(producto);

        if (cabeza == null)
        {
            cabeza = nuevo;
            return true;
        }

        NodoProducto actual = cabeza;

        while (actual.Siguiente != null)
        {
            actual = actual.Siguiente;
        }

        actual.Siguiente = nuevo;
        return true;
    }

    // Mostrar todos los productos.
    public void MostrarProductos()
    {
        if (EstaVacia())
        {
            Console.WriteLine("El inventario está vacío.");
            return;
        }

        NodoProducto? actual = cabeza;

        while (actual != null)
        {
            Producto p = actual.Dato;

            Console.WriteLine(
                $"Código: {p.Codigo} | Nombre: {p.Nombre} | " +
                $"Categoría: {p.Categoria} | Precio: ${p.Precio} | " +
                $"Cantidad: {p.Cantidad}"
            );

            actual = actual.Siguiente;
        }
    }

    // Eliminar un producto por código.
    public bool EliminarProducto(int codigo)
    {
        if (cabeza == null)
            return false;

        if (cabeza.Dato.Codigo == codigo)
        {
            cabeza = cabeza.Siguiente;
            return true;
        }

        NodoProducto anterior = cabeza;
        NodoProducto? actual = cabeza.Siguiente;

        while (actual != null)
        {
            if (actual.Dato.Codigo == codigo)
            {
                anterior.Siguiente = actual.Siguiente;
                return true;
            }

            anterior = actual;
            actual = actual.Siguiente;
        }

        return false;
    }

    // Actualizar las existencias.
    public bool ActualizarCantidad(int codigo, int cantidad)
    {
        if (cantidad < 0)
            return false;

        Producto? producto = BuscarProducto(codigo);

        if (producto == null)
            return false;

        producto.Cantidad = cantidad;
        return true;
    }

    // Contar productos registrados.
    public int ContarProductos()
    {
        int contador = 0;
        NodoProducto? actual = cabeza;

        while (actual != null)
        {
            contador++;
            actual = actual.Siguiente;
        }

        return contador;
    }

    // Calcular el valor total del inventario.
    public decimal CalcularValorInventario()
    {
        decimal total = 0;
        NodoProducto? actual = cabeza;

        while (actual != null)
        {
            total += actual.Dato.Precio * actual.Dato.Cantidad;
            actual = actual.Siguiente;
        }

        return total;
    }

    // Encontrar el producto más caro.
    public Producto? ProductoMasCaro()
    {
        if (cabeza == null)
            return null;

        Producto mayor = cabeza.Dato;
        NodoProducto? actual = cabeza.Siguiente;

        while (actual != null)
        {
            if (actual.Dato.Precio > mayor.Precio)
                mayor = actual.Dato;

            actual = actual.Siguiente;
        }

        return mayor;
    }

    // Mostrar productos con menos de 5 unidades.
    public void ProductosBajoStock()
    {
        NodoProducto? actual = cabeza;
        bool encontrado = false;

        while (actual != null)
        {
            if (actual.Dato.Cantidad < 5)
            {
                Console.WriteLine(
                    $"{actual.Dato.Nombre} - Stock: {actual.Dato.Cantidad}"
                );

                encontrado = true;
            }

            actual = actual.Siguiente;
        }

        if (!encontrado)
            Console.WriteLine("No hay productos con bajo stock.");
    }
}
