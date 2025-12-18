namespace POS_Web_MVC.Models
{
    public class ProductoVm
    {
        public Guid Id { get; set; }
        public string SKU { get; set; } = "";
        public string Nombre { get; set; } = "";
        public decimal Precio { get; set; }
        public int Stock { get; set; }
    }
}
