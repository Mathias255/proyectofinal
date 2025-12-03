using proyectofinal.Entities;

namespace proyectofinal.DTOs
{
    public class VeentasDTO
    {
        public int IdVenta { get; set; }

        public int IdCliente { get; set; }
        public Clientes Cliente { get; set; }

        public int IdVehiculo { get; set; }
        public Carros Vehiculo { get; set; }

        public int IdEmpleado { get; set; }
        public Empleados Empleado { get; set; }

        public DateTime FechaVenta { get; set; }
        public decimal PrecioVenta { get; set; }
    }
}
