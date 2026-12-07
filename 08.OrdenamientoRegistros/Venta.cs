using System;
using System.Globalization;

namespace Programa8_RadixVentas
{
    public class Venta
    {
        public int Folio { get; private set; }
        public string Descripcion { get; private set; }
        public decimal Monto { get; private set; }

        public Venta(int folio, string descripcion, decimal monto)
        {
            Folio = folio;
            Descripcion = descripcion;
            Monto = monto;
        }

        public string MontoTexto
        {
            get { return "$" + Monto.ToString("N2", CultureInfo.InvariantCulture); }
        }

        public override string ToString()
        {
            return $"{Folio} - {Descripcion} - {MontoTexto}";
        }
    }
}