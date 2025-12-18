using POS_API_Front_MVC.DTOs;
using POS_API_Front_MVC.Entities;

namespace POS_API_Front_MVC.Interfaces
{
    public interface IVentaService
    {
        Guid CrearVenta(CrearVentaRequest request);
        Venta? ObtenerPorId(Guid id);

        CancelarVentaResponse CancelarVenta(Guid ventaId);

    }
}
