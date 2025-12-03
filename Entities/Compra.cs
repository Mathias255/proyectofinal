namespace proyectofinal.Entities
{
    public class Compra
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
