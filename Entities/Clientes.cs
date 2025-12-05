namespace proyectofinal.Entities
{
    public class Clientes
    {
        public int ClienteId { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string Cedula { get; set; }

        // PROPIEDAD DE NAVEGACIÓN (Colección)
        public ICollection<Ventas> Ventas { get; set; } = new List<Ventas>();
    }
}
