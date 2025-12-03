namespace proyectofinal.Entities
{
    public class Empleados
    {
        public int IdEmpleado { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Cargo { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }

        // Relación
        public List<Ventas> Ventas { get; set; }
    }
}
