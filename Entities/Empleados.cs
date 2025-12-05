namespace proyectofinal.Entities
{
    public class Empleados
    {
        public int EmpleadoId { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Puesto { get; set; }
        public DateTime FechaContratacion { get; set; }
        public decimal Salario { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }

        // PROPIEDAD DE NAVEGACIÓN (Colección)
        public ICollection<Ventas> Ventas { get; set; } = new List<Ventas>();
    }
}
