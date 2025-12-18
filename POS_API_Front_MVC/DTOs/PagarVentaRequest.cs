using System.Runtime.CompilerServices;

namespace POS_API_Front_MVC.DTOs
{
    public class PagarVentaRequest
    {
        public string Metodo { get; set; } = null;
        public decimal Monto { get; set; }
        public string? Reference { get; set; }
    }
}
