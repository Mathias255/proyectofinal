namespace proyectofinal.Entities
{
    public class Carros
    {
        public int IdVehiculo { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Anio { get; set; }
        public string Tipo { get; set; }
        public decimal Precio { get; set; }
        public string Color { get; set; }
        public string VIN { get; set; }
        public string Estado { get; set; }

        public List<Servicio> Servicios { get; set; }

        // 🔥 Agregar esta línea para que EF pueda mapear las compras del vehículo
        public List<Compra> Compras { get; set; }

        // 🔥 También para ventas (si lo usas)
        public List<Ventas> Ventas { get; set; }
    }
}
