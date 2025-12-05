using proyectofinal.Entities;

namespace proyectofinal.DTOs
{
    public class VentasDTO
    {
        public int VentaId { get; set; }
        public DateTime FechaVenta { get; set; }
        public decimal MontoTotal { get; set; }

        public int? CarroId { get; set; }
        public int ClienteId { get; set; }
        public int EmpleadoId { get; set; }
        public string MetodoPago { get; set; }

    }
}
