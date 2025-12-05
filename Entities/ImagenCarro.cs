namespace proyectofinal.Entities
{
    public class ImagenCarro
    {
        public int ImagenCarroId { get; set; }
        public int CarroId { get; set; }
        public string UrlImagen { get; set; }
        public string Descripcion { get; set; }
        public bool EsPrincipal { get; set; }

        // PROPIEDAD DE NAVEGACIÓN (Objeto)
        public Carros Carro { get; set; }
    }
}
