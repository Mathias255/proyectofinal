namespace proyectofinal.DTOs
{
    public class ImagenCarroDTO
    {
        public int ImagenCarroId { get; set; }
        public int CarroId { get; set; }
        public string UrlImagen { get; set; }
        public string Descripcion { get; set; }
        public bool EsPrincipal { get; set; }
    }
}
