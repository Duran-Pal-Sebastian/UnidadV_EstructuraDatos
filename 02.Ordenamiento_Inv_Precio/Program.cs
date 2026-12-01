using System;
using System.Globalization;

namespace Programa2_Inventario
{
    internal class Program
    {
        const int MaxProductos = 100;
        const int MinimoProductos = 10;

        static Producto[] inventario = new Producto[MaxProductos];
        static int cantidad = 0;
        static Producto[] ordenado = null;
        static Burbuja burbuja = new Burbuja();

        static void Main()
        {
            int opcion;

            do
            {
                Console.Clear();

                Console.WriteLine("=== INVENTARIO: ORDENAMIENTO POR PRECIO (BURBUJA) ===");
                Console.WriteLine($"Productos registrados: {cantidad} (mínimo para ordenar: {MinimoProductos}) | " +
                                  $"Ordenado: {(ordenado != null ? "sí" : "no")}");
                Console.WriteLine();
                Console.WriteLine("1. Registrar producto (nombre y precio)");
                Console.WriteLine("2. Cargar inventario de ejemplo (12 productos)");
                Console.WriteLine("3. Mostrar inventario (orden de captura)");
                Console.WriteLine("4. Ordenar por precio con Burbuja (ascendente)");
                Console.WriteLine("5. Buscar el producto más caro y el más barato");
                Console.WriteLine("6. Vaciar inventario");
                Console.WriteLine("0. Salir");

                opcion = LeerEntero("Seleccione una opción: ");
                Console.WriteLine();

                switch (opcion)
                {
                    case 1:
                        Registrar();
                        break;
                    case 2:
                        CargarEjemplo();
                        break;
                    case 3:
                        MostrarInventario();
                        break;
                    case 4:
                        Ordenar();
                        break;
                    case 5:
                        MostrarExtremos();
                        break;
                    case 6:
                        Vaciar();
                        break;
                    case 0:
                        Console.WriteLine("Saliendo...");
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        Pausa();
                        break;
                }
            } while (opcion != 0);
        }

        // =============== LECTURA SEGURA ===============

        static void Pausa()
        {
            Console.WriteLine();
            Console.WriteLine("Presiona una tecla para continuar...");
            Console.ReadKey();
        }

        static int LeerEntero(string mensaje)
        {
            int valor;
            Console.Write(mensaje);

            while (!int.TryParse(Console.ReadLine(), out valor))
            {
                Console.Write("Dato no válido, intenta de nuevo: ");
            }

            return valor;
        }

        static string LeerTexto(string mensaje)
        {
            string texto;

            do
            {
                Console.Write(mensaje);
                texto = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(texto));

            return texto.Trim();
        }

        static decimal LeerPrecio(string mensaje)
        {
            decimal valor;
            Console.Write(mensaje);

            while (!decimal.TryParse(Console.ReadLine()?.Trim(), NumberStyles.AllowDecimalPoint,
                                     CultureInfo.InvariantCulture, out valor) || valor <= 0)
            {
                Console.Write("Precio no válido (números con punto decimal, mayor a 0): ");
            }

            return valor;
        }

        // =============== OPCIONES ===============

        static bool ExisteNombre(string nombre)
        {
            for (int i = 0; i < cantidad; i++)
            {
                if (string.Equals(inventario[i].Nombre, nombre, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }

        static void Agregar(Producto producto)
        {
            inventario[cantidad] = producto;
            cantidad++;
            ordenado = null;
        }

        static void Registrar()
        {
            if (cantidad == MaxProductos)
            {
                Console.WriteLine($"El inventario está lleno ({MaxProductos} productos).");
                Pausa();
                return;
            }

            string nombre = LeerTexto("Nombre del producto: ");

            if (ExisteNombre(nombre))
            {
                Console.WriteLine("Ya existe un producto con ese nombre. Usa otro nombre.");
                Pausa();
                return;
            }

            decimal precio = LeerPrecio("Precio: ");

            Agregar(new Producto(nombre, precio));

            Console.WriteLine($"Producto registrado ({cantidad} en total).");

            if (cantidad < MinimoProductos)
                Console.WriteLine($"Faltan {MinimoProductos - cantidad} producto(s) para poder ordenar.");

            Pausa();
        }

        static void CargarEjemplo()
        {
            if (cantidad > 0)
            {
                Console.WriteLine("Ya hay productos registrados. El ejemplo solo se carga con el inventario vacío (opción 6).");
                Pausa();
                return;
            }

            Agregar(new Producto("Laptop", 12500m));
            Agregar(new Producto("Mouse", 250m));
            Agregar(new Producto("Teclado mecánico", 899.90m));
            Agregar(new Producto("Monitor 24 pulgadas", 3200m));
            Agregar(new Producto("Audífonos", 750m));
            Agregar(new Producto("Bocina portátil", 1100m));
            Agregar(new Producto("Webcam", 650m));
            Agregar(new Producto("Memoria USB", 180m));
            Agregar(new Producto("Disco duro externo", 1450m));
            Agregar(new Producto("Impresora", 2899m));
            Agregar(new Producto("Tableta", 4500m));
            Agregar(new Producto("Cable HDMI", 95m));

            Console.WriteLine("Se cargaron 12 productos de ejemplo.");
            Pausa();
        }

        static void MostrarInventario()
        {
            if (cantidad == 0)
            {
                Console.WriteLine("El inventario está vacío.");
                Pausa();
                return;
            }

            Console.WriteLine("INVENTARIO (orden de captura)");
            Console.WriteLine("No.".PadRight(5) + "Producto".PadRight(26) + "Precio");
            Console.WriteLine(new string('-', 44));

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine((i + 1).ToString().PadRight(5) +
                                  Recortar(inventario[i].Nombre).PadRight(26) +
                                  inventario[i].PrecioTexto);
            }

            Pausa();
        }

        static void Ordenar()
        {
            if (cantidad < MinimoProductos)
            {
                Console.WriteLine($"Se necesitan al menos {MinimoProductos} productos para ordenar (hay {cantidad}).");
                Pausa();
                return;
            }

            ordenado = burbuja.Ordenar(inventario, cantidad);

            Console.WriteLine("Ordenamiento ASCENDENTE por precio (Burbuja)");
            Console.WriteLine();
            Console.WriteLine("No.".PadRight(5) + "INVENTARIO ORIGINAL".PadRight(40) + "INVENTARIO ORDENADO");
            Console.WriteLine(new string('-', 80));

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine((i + 1).ToString().PadRight(5) +
                                  Fila(inventario[i]).PadRight(40) +
                                  Fila(ordenado[i]));
            }

            Console.WriteLine();
            Console.WriteLine("CONTEO DEL ALGORITMO");
            Console.WriteLine($"  Pasadas realizadas: {burbuja.Pasadas}");
            Console.WriteLine($"  Comparaciones:      {burbuja.Comparaciones}");
            Console.WriteLine($"  Intercambios:       {burbuja.Intercambios}");

            Console.WriteLine();
            if (VerificarCorrespondencia())
                Console.WriteLine("Verificación nombre-precio: CORRECTA (cada producto conserva su precio).");
            else
                Console.WriteLine("Verificación nombre-precio: ERROR (hay productos con el precio cambiado).");

            Pausa();
        }

        static bool VerificarCorrespondencia()
        {
            for (int i = 0; i < cantidad; i++)
            {
                bool encontrado = false;

                for (int j = 0; j < cantidad; j++)
                {
                    if (string.Equals(ordenado[i].Nombre, inventario[j].Nombre, StringComparison.OrdinalIgnoreCase))
                    {
                        if (ordenado[i].Precio != inventario[j].Precio)
                            return false;

                        encontrado = true;
                        break;
                    }
                }

                if (!encontrado)
                    return false;
            }

            return true;
        }

        static void MostrarExtremos()
        {
            if (ordenado == null)
            {
                Console.WriteLine("Primero ordena el inventario (opción 4).");
                Pausa();
                return;
            }

            Console.WriteLine("Como la lista está ordenada de menor a mayor, el más barato está en la");
            Console.WriteLine("primera posición y el más caro en la última.");
            Console.WriteLine();

            Console.WriteLine("PRODUCTO MÁS BARATO:");
            int k = 0;
            while (k < cantidad && ordenado[k].Precio == ordenado[0].Precio)
            {
                Console.WriteLine($"  Posición {k + 1}: {ordenado[k]}");
                k++;
            }

            Console.WriteLine();

            Console.WriteLine("PRODUCTO MÁS CARO:");
            k = cantidad - 1;
            while (k >= 0 && ordenado[k].Precio == ordenado[cantidad - 1].Precio)
            {
                Console.WriteLine($"  Posición {k + 1}: {ordenado[k]}");
                k--;
            }

            Pausa();
        }

        static void Vaciar()
        {
            if (cantidad == 0)
            {
                Console.WriteLine("El inventario ya está vacío.");
                Pausa();
                return;
            }

            Console.Write($"¿Seguro que quieres borrar {cantidad} producto(s)? (s/n): ");
            string respuesta = Console.ReadLine();

            if (respuesta != null && respuesta.Trim().ToLower() == "s")
            {
                inventario = new Producto[MaxProductos];
                cantidad = 0;
                ordenado = null;
                Console.WriteLine("Inventario vaciado.");
            }
            else
            {
                Console.WriteLine("No se borró nada.");
            }

            Pausa();
        }

        // =============== FORMATO ===============

        static string Recortar(string texto)
        {
            return texto.Length > 24 ? texto.Substring(0, 24) : texto;
        }

        static string Fila(Producto producto)
        {
            return Recortar(producto.Nombre).PadRight(26) + producto.PrecioTexto.PadLeft(10);
        }
    }
}