using proyectofinal.Entities;

namespace proyectofinal.DTOs
{
    public class CompraDTO
    {
        public int IdCompra { get; set; }

        public int IdProveedor { get; set; }
        public Proveedor Proveedor { get; set; }

        public int IdVehiculo { get; set; }
        public Carros Vehiculo { get; set; }

        public DateTime FechaCompra { get; set; }
        public decimal PrecioCompra { get; set; }
    }
}
