namespace POS_API_Front_MVC.Entities
{
    public class Venta
    {
        public Guid Id { get; set; }
        public string Folio { get; set; } = null!;
        public decimal Subtotal { get; set; }
        public decimal Impuestos { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; } = "CREATED";
        public DateTime Fecha { get; set; } = DateTime.UtcNow;

        public List<VentaItem> Items { get; set; } = new();
    }
}
