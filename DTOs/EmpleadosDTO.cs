namespace proyectofinal.DTOs
{
    public class EmpleadosDTO
    {
        public int EmpleadoId { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Puesto { get; set; }
        public DateTime FechaContratacion { get; set; }
        public decimal Salario { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
    }
}
