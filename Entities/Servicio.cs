namespace proyectofinal.Entities
{
    public class Servicio
    {
        public int ServicioId { get; set; }
        public string NombreServicio { get; set; }
        public decimal CostoManoDeObra { get; set; }
        public string Descripcion { get; set; }

        // CLAVE FORÁNEA
        public int CarroId { get; set; }

        // PROPIEDAD DE NAVEGACIÓN (Objeto)
        public Carros Carro { get; set; }
    }
}

