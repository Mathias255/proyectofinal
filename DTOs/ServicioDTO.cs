using proyectofinal.Entities;

namespace proyectofinal.DTOs
{
    public class ServicioDTO
    {
        public int ServicioId { get; set; }
        public string NombreServicio { get; set; }
        public decimal CostoManoDeObra { get; set; }
        public string Descripcion { get; set; }

        // CLAVE FORÁNEA
        public int CarroId { get; set; }
    }
}
