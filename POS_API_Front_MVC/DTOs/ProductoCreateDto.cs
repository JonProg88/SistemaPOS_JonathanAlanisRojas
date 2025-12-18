namespace POS_API_Front_MVC.DTOs
{
    public class ProductoCreateDto
    {
        public string SKU { get; set; } = null!;
        public string Nombre { get; set; } = null!;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
    }
}
