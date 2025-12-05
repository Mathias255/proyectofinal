namespace proyectofinal.Entities
{
    public class Proveedor
    {
        public int ProveedorId { get; set; }
        public string NombreEmpresa { get; set; }
        public string ContactoPrincipal { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }
        public string Email { get; set; }

        // PROPIEDAD DE NAVEGACIÓN (Colección)
        public ICollection<Compra> Compras { get; set; } = new List<Compra>();
    }
}
