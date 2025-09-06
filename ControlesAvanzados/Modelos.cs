using System.Collections.Generic;
using System.Linq;

namespace ControlesAvanzados
{
    public class Categoria
    {
        public string Nombre { get; set; }
        public override string ToString() => Nombre;
    }

    public class Platillo
    {
        public string Nombre { get; set; }
        public Categoria Categoria { get; set; }
        public decimal Precio { get; set; }
        public override string ToString() => Nombre;
    }

    public class DetalleOrden
    {
        public Platillo Platillo { get; set; }
        public int Cantidad { get; set; }
        public decimal Subtotal => Platillo.Precio * Cantidad;
    }

    public class Orden
    {
        public List<DetalleOrden> Detalles { get; set; } = new List<DetalleOrden>();
        public decimal Total => Detalles.Sum(d => d.Subtotal);
    }
}