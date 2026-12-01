using System;
using System.Globalization;

namespace Programa2_Inventario
{
    public class Producto
    {
        public string Nombre { get; private set; }
        public decimal Precio { get; private set; }

        public Producto(string nombre, decimal precio)
        {
            Nombre = nombre;
            Precio = precio;
        }

        public string PrecioTexto
        {
            get { return "$" + Precio.ToString("N2", CultureInfo.InvariantCulture); }
        }

        public override string ToString()
        {
            return $"{Nombre} - {PrecioTexto}";
        }
    }
}