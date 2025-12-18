namespace POS_API_Front_MVC.Entities
{
    public class Pago
    {
        public Guid Id { get; set; }
        public Guid VentaId { get; set; }
        public string Metodo { get; set; } = null!; // CASH | CARD
        public decimal Monto { get; set; }
        public string? Reference { get; set; }
        public string Status { get; set; } = "APPROVED";
        public string? AuthCode { get; set; }
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
    }
}
