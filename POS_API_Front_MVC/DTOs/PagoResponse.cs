namespace POS_API_Front_MVC.DTOs
{
    public class PagoResponse
    {
        public string Status { get; set; } = null!;
        public decimal Cambio { get; set; }
        public string? AuthCode { get; set; }
        public string Message { get; set; } = null!;
    }
}
