namespace POS_API_Front_MVC.Entities
{
    public class Producto
    {
        public Guid Id { get; set; }
        public string SKU { get; set; } = null!;
        public string Nombre { get; set; } = null!;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public bool Activo { get; set; } = true;
    }
}
