using proyectofinal.Entities;

namespace proyectofinal.DTOs
{
    public class CompraDTO
    {
        public int CompraId { get; set; }
        public DateTime FechaCompra { get; set; }
        public decimal MontoTotal { get; set; }

        public int? CarroId { get; set; }
        public int ProveedorId { get; set; }
        public string Descripcion { get; set; }

        // PROPIEDADES DE NAVEGACIÓN (Objetos)
        public Proveedor Proveedor { get; set; }
        public Carros Carro { get; set; }
    }
}
