namespace POS_API_Front_MVC.DTOs
{
    public class CrearVentaRequest
    {
        public List<VentaItemRequest> Items { get; set; } = [];
    }

    public class VentaItemRequest
    {
        public Guid ProductoId { get; set; }
        public int Cantidad { get; set; }
    }
}
