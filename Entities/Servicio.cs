namespace proyectofinal.Entities
{
    public class Servicio
    {
        public int IdServicio { get; set; }
        public int IdVehiculo { get; set; }
        public Carros Vehiculo { get; set; }

        public string Descripcion { get; set; }
        public decimal Costo { get; set; }
        public DateTime FechaServicio { get; set; }
    }
}

