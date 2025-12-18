using POS_API_Front_MVC.DTOs;

namespace POS_API_Front_MVC.Interfaces
{
    public interface IPagoService
    {
        PagoResponse PagarVenta(Guid ventaId, PagarVentaRequest request);
    }
}
