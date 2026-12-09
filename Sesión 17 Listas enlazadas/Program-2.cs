using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        ListaProductos lista = new ListaProductos();
        int opcion;

        do
        {
            Console.WriteLine("\n===== INVENTARIO INTELIGENTE =====");
            Console.WriteLine("1. Insertar producto al inicio");
            Console.WriteLine("2. Insertar producto al final");
            Console.WriteLine("3. Mostrar productos");
            Console.WriteLine("4. Buscar producto");
            Console.WriteLine("5. Eliminar producto");
            Console.WriteLine("6. Actualizar cantidad");
            Console.WriteLine("7. Contar productos");
            Console.WriteLine("8. Calcular valor del inventario");
            Console.WriteLine("9. Mostrar producto más caro");
            Console.WriteLine("10. Mostrar productos con bajo stock");
            Console.WriteLine("0. Salir");

            opcion = LeerEntero("Seleccione una opción: ");

            switch (opcion)
            {
                case 1:
                case 2:
                    Producto producto = LeerProducto();

                    bool agregado = opcion == 1
                        ? lista.InsertarInicio(producto)
                        : lista.InsertarFinal(producto);

                    Console.WriteLine(agregado
                        ? "Producto registrado correctamente."
                        : "El código ya existe.");
                    break;

                case 3:
                    lista.MostrarProductos();
                    break;

                case 4:
                    int codigoBuscar = LeerEntero("Código a buscar: ");
                    Producto? encontrado = lista.BuscarProducto(codigoBuscar);

                    Console.WriteLine(encontrado == null
                        ? "Producto no encontrado."
                        : $"{encontrado.Nombre} | ${encontrado.Precio} | Stock: {encontrado.Cantidad}");
                    break;

                case 5:
                    int codigoEliminar = LeerEntero("Código a eliminar: ");

                    Console.WriteLine(lista.EliminarProducto(codigoEliminar)
                        ? "Producto eliminado."
                        : "Producto no encontrado.");
                    break;

                case 6:
                    int codigoActualizar = LeerEntero("Código del producto: ");
                    int nuevaCantidad = LeerEntero("Nueva cantidad: ");

                    Console.WriteLine(lista.ActualizarCantidad(codigoActualizar, nuevaCantidad)
                        ? "Cantidad actualizada."
                        : "No se pudo actualizar. Verifique los datos.");
                    break;

                case 7:
                    Console.WriteLine("Total de productos: " + lista.ContarProductos());
                    break;

                case 8:
                    Console.WriteLine("Valor total: $" +
                        lista.CalcularValorInventario().ToString("N2"));
                    break;

                case 9:
                    Producto? caro = lista.ProductoMasCaro();

                    Console.WriteLine(caro == null
                        ? "El inventario está vacío."
                        : $"Producto más caro: {caro.Nombre} - ${caro.Precio}");
                    break;

                case 10:
                    lista.ProductosBajoStock();
                    break;

                case 0:
                    Console.WriteLine("Programa finalizado.");
                    break;

                default:
                    Console.WriteLine("Opción incorrecta.");
                    break;
            }

        } while (opcion != 0);
    }

    static int LeerEntero(string mensaje)
    {
        int numero;

        while (true)
        {
            Console.Write(mensaje);

            if (int.TryParse(Console.ReadLine(), out numero))
                return numero;

            Console.WriteLine("Ingrese un número entero válido.");
        }
    }

    static string LeerTexto(string mensaje)
    {
        string? texto;

        do
        {
            Console.Write(mensaje);
            texto = Console.ReadLine()?.Trim();

        } while (string.IsNullOrWhiteSpace(texto));

        return texto;
    }

    static decimal LeerDecimal(string mensaje)
    {
        decimal numero;

        while (true)
        {
            Console.Write(mensaje);
            string entrada = (Console.ReadLine() ?? "").Trim().Replace(',', '.');

            if (decimal.TryParse(entrada,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out numero) && numero > 0)
                return numero;

            Console.WriteLine("Ingrese un precio mayor que cero.");
        }
    }

    static Producto LeerProducto()
    {
        int codigo;

        do
        {
            codigo = LeerEntero("Código positivo: ");
        } while (codigo <= 0);

        string nombre = LeerTexto("Nombre: ");
        string categoria = LeerTexto("Categoría: ");
        decimal precio = LeerDecimal("Precio: ");

        int cantidad;

        do
        {
            cantidad = LeerEntero("Cantidad: ");
            if (cantidad < 0)
                Console.WriteLine("La cantidad no puede ser negativa.");

        } while (cantidad < 0);

        return new Producto(codigo, nombre, categoria, precio, cantidad);
    }
}

