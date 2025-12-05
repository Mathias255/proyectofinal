namespace proyectofinal.DTOs
{
    public class CarrrosDTO
    {
        public int CarroId { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Año { get; set; }
        public decimal PrecioCompra { get; set; }
        public decimal PrecioVenta { get; set; }
        public string Color { get; set; }
        public bool EstaVendido { get; set; }
    }
}
