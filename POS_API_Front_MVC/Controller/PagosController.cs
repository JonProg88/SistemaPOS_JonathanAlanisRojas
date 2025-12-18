using Microsoft.AspNetCore.Mvc;
using POS_API_Front_MVC.DTOs;
using POS_API_Front_MVC.Interfaces;

namespace POS_API_Front_MVC.Controller
{
    [ApiController]
    [Route("api/ventas/{ventaId}/pagos")]
    public class PagosController : ControllerBase
    {

        private readonly IPagoService _service;

        public PagosController(IPagoService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Pagar(Guid ventaId, PagarVentaRequest request)
        {
            var response = _service.PagarVenta(ventaId, request);
            return Ok(response);
        }
    }
}
