namespace POS_API_Front_MVC.Entities
{
    public class VentaItem
    {
        public Guid Id { get; set; }
        public Guid VentaId { get; set; }
        public Guid ProductoId { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal TotalLinea { get; set; }
    }
}
