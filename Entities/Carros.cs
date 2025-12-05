using proyectofinal.Entities;
public class Carros
{
    public int CarroId { get; set; }
    public string Marca { get; set; }
    public string Modelo { get; set; }
    public int Año { get; set; }
    public decimal PrecioCompra { get; set; }
    public decimal PrecioVenta { get; set; }
    public string Color { get; set; }
    public bool EstaVendido { get; set; }

    // PROPIEDADES DE NAVEGACIÓN (Colecciones)
    public ICollection<Ventas> Ventas { get; set; } = new List<Ventas>();
    public ICollection<Compra> Compras { get; set; } = new List<Compra>();
    public ICollection<Servicio> Servicios { get; set; } = new List<Servicio>();
    public ICollection<ImagenCarro> Imagenes { get; set; } = new List<ImagenCarro>();
}
