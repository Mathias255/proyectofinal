namespace proyectofinal.Entities
{
    public class Ventas
    {
        public int VentaId { get; set; }
        public DateTime FechaVenta { get; set; }
        public decimal MontoTotal { get; set; }

        public int? CarroId { get; set; }
        public int ClienteId { get; set; }
        public int EmpleadoId { get; set; }
        public string MetodoPago { get; set; }

        // PROPIEDADES DE NAVEGACIÓN (Objetos)
        public Clientes Cliente { get; set; }
        public Carros Carro { get; set; }
        public Empleados Empleado { get; set; }
    }
}

