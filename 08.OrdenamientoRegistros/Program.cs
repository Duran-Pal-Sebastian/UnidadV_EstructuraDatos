using System;
using System.Globalization;

namespace Programa8_RadixVentas
{
    internal class Program
    {
        const int Maximo = 100;

        static Venta[] ventas = new Venta[Maximo];
        static int cantidad = 0;
        static RadixSort radix = new RadixSort();

        // Main
        static void Main()
        {
            int opcion;

            do
            {
                Console.Clear();

                Console.WriteLine("=== REGISTROS DE VENTAS POR FOLIO (RADIX SORT) ===");
                Console.WriteLine($"Ventas registradas: {cantidad}");
                Console.WriteLine();
                Console.WriteLine("1. Generar ventas aleatorias (reemplaza la lista)");
                Console.WriteLine("2. Registrar una venta manualmente");
                Console.WriteLine("3. Mostrar ventas (orden de registro)");
                Console.WriteLine("4. Ordenar por folio con Radix Sort");
                Console.WriteLine("5. Limitaciones de Radix Sort (claves negativas o no numéricas)");
                Console.WriteLine("6. Vaciar ventas");
                Console.WriteLine("0. Salir");

                opcion = LeerEntero("Seleccione una opción: ");
                Console.WriteLine();

                switch (opcion)
                {
                    case 1:
                        Generar();
                        break;
                    case 2:
                        Registrar();
                        break;
                    case 3:
                        MostrarVentas();
                        break;
                    case 4:
                        Ordenar();
                        break;
                    case 5:
                        MostrarLimitaciones();
                        Pausa();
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

        // Pausa
        static void Pausa()
        {
            Console.WriteLine();
            Console.WriteLine("Presiona una tecla para continuar...");
            Console.ReadKey();
        }

        // LeerEntero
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

        // LeerEnteroEnRango
        static int LeerEnteroEnRango(string mensaje, int min, int max)
        {
            int valor = LeerEntero(mensaje);

            while (valor < min || valor > max)
            {
                valor = LeerEntero($"Debe estar entre {min} y {max}: ");
            }

            return valor;
        }

        // LeerTexto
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

        // LeerMonto (solo dígitos y punto decimal, mayor a 0)
        static decimal LeerMonto(string mensaje)
        {
            decimal valor;
            Console.Write(mensaje);

            while (!decimal.TryParse(Console.ReadLine()?.Trim(), NumberStyles.AllowDecimalPoint,
                                     CultureInfo.InvariantCulture, out valor) || valor <= 0)
            {
                Console.Write("Monto no válido (números con punto decimal, mayor a 0): ");
            }

            return valor;
        }

        // SoloDigitos
        static bool SoloDigitos(string texto)
        {
            if (texto.Length == 0)
                return false;

            for (int i = 0; i < texto.Length; i++)
            {
                if (texto[i] < '0' || texto[i] > '9')
                    return false;
            }

            return true;
        }

        // LeerFolio (explica por qué se rechaza una clave que Radix Sort no puede procesar)
        static int LeerFolio(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                string texto = Console.ReadLine()?.Trim() ?? "";
                int valor;

                if (int.TryParse(texto, NumberStyles.None, CultureInfo.InvariantCulture, out valor))
                    return valor;

                if (texto.Length > 1 && texto[0] == '-' && SoloDigitos(texto.Substring(1)))
                {
                    Console.WriteLine("Folio rechazado: es NEGATIVO. Radix Sort procesa dígitos del 0 al 9 y el signo '-' no es un dígito (ver opción 5).");
                }
                else if (SoloDigitos(texto))
                {
                    Console.WriteLine("Folio rechazado: es demasiado grande (máximo 2147483647).");
                }
                else
                {
                    Console.WriteLine("Folio rechazado: NO ES NUMÉRICO (solo dígitos 0-9). Radix Sort necesita una clave numérica entera (ver opción 5).");
                }
            }
        }

        // ExisteFolio
        static bool ExisteFolio(int folio)
        {
            for (int i = 0; i < cantidad; i++)
            {
                if (ventas[i].Folio == folio)
                    return true;
            }

            return false;
        }

        // Generar
        static void Generar()
        {
            int total = LeerEnteroEnRango($"¿Cuántas ventas generar? (2-{Maximo}): ", 2, Maximo);
            string[] productos =
            {
                "Laptop", "Mouse inalámbrico", "Teclado mecánico", "Monitor 24 pulgadas", "Audífonos",
                "Bocina portátil", "Webcam", "Memoria USB", "Impresora", "Tableta"
            };

            Random azar = new Random();
            ventas = new Venta[Maximo];
            cantidad = 0;

            for (int i = 0; i < total; i++)
            {
                int folio;

                do
                {
                    folio = azar.Next(1, 100000);
                } while (ExisteFolio(folio));

                ventas[cantidad] = new Venta(folio, productos[azar.Next(productos.Length)], azar.Next(50, 5001));
                cantidad++;
            }

            Console.WriteLine($"Se generaron {total} ventas con folios de 1 a 99999.");
            Pausa();
        }

        // Registrar
        static void Registrar()
        {
            if (cantidad == Maximo)
            {
                Console.WriteLine($"Ya hay {Maximo} ventas registradas.");
                Pausa();
                return;
            }

            int folio = LeerFolio("Folio (entero no negativo): ");

            if (ExisteFolio(folio))
            {
                Console.WriteLine("Ya existe una venta con ese folio.");
                Pausa();
                return;
            }

            string descripcion = LeerTexto("Descripción: ");
            decimal monto = LeerMonto("Monto: ");

            ventas[cantidad] = new Venta(folio, descripcion, monto);
            cantidad++;

            Console.WriteLine($"Venta registrada ({cantidad} en total).");
            Pausa();
        }

        // MostrarVentas
        static void MostrarVentas()
        {
            if (cantidad == 0)
            {
                Console.WriteLine("No hay ventas registradas.");
                Pausa();
                return;
            }

            Console.WriteLine("VENTAS (orden de registro)");
            MostrarTabla(ventas, cantidad);
            Pausa();
        }

        // MostrarTabla
        static void MostrarTabla(Venta[] datos, int total)
        {
            Console.WriteLine("No.".PadRight(5) + "Folio".PadRight(12) + "Descripción".PadRight(26) + "Monto");
            Console.WriteLine(new string('-', 56));

            for (int i = 0; i < total; i++)
            {
                Console.WriteLine((i + 1).ToString().PadRight(5) +
                                  datos[i].Folio.ToString().PadRight(12) +
                                  Recortar(datos[i].Descripcion).PadRight(26) +
                                  datos[i].MontoTexto);
            }
        }

        // Ordenar
        static void Ordenar()
        {
            if (cantidad < 2)
            {
                Console.WriteLine("Se necesitan al menos 2 ventas para ordenar.");
                Pausa();
                return;
            }

            Console.Write("¿Mostrar el paso a paso con las cubetas? (s/n): ");
            string respuesta = Console.ReadLine();
            bool mostrarPasos = respuesta != null && respuesta.Trim().ToLower() == "s";

            Venta[] ordenadas = radix.Ordenar(ventas, cantidad);

            Console.WriteLine();
            Console.WriteLine("ANTES DEL ORDENAMIENTO (orden de registro)");
            MostrarTabla(ventas, cantidad);

            if (mostrarPasos)
            {
                MostrarPasos();
            }

            Console.WriteLine();
            Console.WriteLine("DESPUÉS DEL ORDENAMIENTO (por folio, ascendente)");
            MostrarTabla(ordenadas, cantidad);

            Console.WriteLine();
            Console.WriteLine("CONTEO DEL ALGORITMO");
            Console.WriteLine($"  Pasadas (dígitos del folio mayor):             {radix.Pasadas}");
            Console.WriteLine($"  Distribuciones en cubetas (n x pasadas):       {radix.Distribuciones}");
            Console.WriteLine("  Comparaciones entre folios al distribuir:      0");
            Console.WriteLine($"  Comparaciones solo para hallar el mayor:       {radix.ComparacionesParaMayor}");

            Console.WriteLine();
            if (VerificarAsociacion(ordenadas))
                Console.WriteLine("Verificación folio-registro: CORRECTA (cada folio conserva su descripción y su monto).");
            else
                Console.WriteLine("Verificación folio-registro: ERROR (hay folios con datos que no les corresponden).");

            Pausa();
        }

        // VerificarAsociacion
        static bool VerificarAsociacion(Venta[] ordenadas)
        {
            for (int i = 0; i < cantidad; i++)
            {
                bool encontrada = false;

                for (int j = 0; j < cantidad; j++)
                {
                    if (ordenadas[i].Folio == ventas[j].Folio)
                    {
                        if (ordenadas[i].Descripcion != ventas[j].Descripcion || ordenadas[i].Monto != ventas[j].Monto)
                            return false;

                        encontrada = true;
                        break;
                    }
                }

                if (!encontrada)
                    return false;
            }

            return true;
        }

        // MostrarPasos
        static void MostrarPasos()
        {
            for (int k = 0; k < radix.Pasos.Count; k++)
            {
                PasoRadix paso = radix.Pasos[k];

                Console.WriteLine();
                Console.WriteLine(new string('-', 70));
                Console.WriteLine($"PASADA {k + 1}: {paso.Posicion.ToUpper()}  (dígito = (folio / {paso.Divisor}) % 10)");
                Console.WriteLine(new string('-', 70));

                for (int d = 0; d < 10; d++)
                {
                    string contenido = paso.Cubetas[d].Length == 0
                        ? "-"
                        : string.Join("  ", paso.Cubetas[d]);

                    Console.WriteLine($"  Cubeta {d}: {contenido}");
                }

                Console.WriteLine("Folios después de recoger las cubetas: " + string.Join("  ", paso.Resultado));
            }
        }

        // MostrarLimitaciones
        static void MostrarLimitaciones()
        {
            Console.WriteLine("LIMITACIONES DE RADIX SORT CON CLAVES");
            Console.WriteLine(new string('-', 70));
            Console.WriteLine("1. Claves NEGATIVAS");
            Console.WriteLine("   Radix reparte por dígitos (0-9) y el signo '-' no es un dígito. Si se ignora");
            Console.WriteLine("   el signo, se ordena por valor absoluto: [-12, -5, 3, 8] quedaría 3, -5, 8, -12.");
            Console.WriteLine("   Solución: sumar el valor absoluto del menor para volver todas las claves no");
            Console.WriteLine("   negativas ([-12, -5, 3, 8] -> [0, 7, 15, 20]), ordenar y restar al final;");
            Console.WriteLine("   o separar negativos y positivos y ordenar cada grupo por separado.");
            Console.WriteLine();
            Console.WriteLine("2. Claves NO NUMÉRICAS (letras o símbolos, por ejemplo \"A-102\")");
            Console.WriteLine("   No existe un dígito del 0 al 9 que repartir. Se puede adaptar procesando");
            Console.WriteLine("   carácter por carácter (con más cubetas, una por carácter posible), pero las");
            Console.WriteLine("   claves de distinta longitud requieren relleno. Este programa solo admite");
            Console.WriteLine("   folios numéricos enteros, por eso rechaza todo lo demás al registrar.");
            Console.WriteLine();
            Console.WriteLine("3. Cantidad de dígitos");
            Console.WriteLine("   El costo es proporcional a (dígitos de la clave mayor x n). Si las claves son");
            Console.WriteLine("   muy largas, hacen falta muchas pasadas y deja de ser conveniente.");
            Console.WriteLine();
            Console.WriteLine("4. Memoria auxiliar");
            Console.WriteLine("   Necesita las cubetas (estructura auxiliar) además del arreglo original,");
            Console.WriteLine("   a diferencia de ShellSort o Quicksort, que ordenan en el mismo lugar.");
        }

        // Vaciar
        static void Vaciar()
        {
            if (cantidad == 0)
            {
                Console.WriteLine("No hay ventas registradas.");
                Pausa();
                return;
            }

            Console.Write($"¿Seguro que quieres borrar {cantidad} venta(s)? (s/n): ");
            string respuesta = Console.ReadLine();

            if (respuesta != null && respuesta.Trim().ToLower() == "s")
            {
                ventas = new Venta[Maximo];
                cantidad = 0;
                Console.WriteLine("Ventas borradas.");
            }
            else
            {
                Console.WriteLine("No se borró nada.");
            }

            Pausa();
        }

        // Recortar
        static string Recortar(string texto)
        {
            return texto.Length > 24 ? texto.Substring(0, 24) : texto;
        }
    }
}