using Microsoft.AspNetCore.Mvc;
using POS_API_Front_MVC.DTOs;
using POS_API_Front_MVC.Interfaces;

namespace POS_API_Front_MVC.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class VentasController : ControllerBase
    {
     
        private readonly IVentaService _service;

        public VentasController(IVentaService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult CrearVenta(CrearVentaRequest request)
        {
            var ventaId = _service.CrearVenta(request);
            return Ok(new 
                    {
                     id = ventaId
              }
            );
        }
        [HttpGet("{id}")]
        public IActionResult GetById(Guid id)
        {
            var venta = _service.ObtenerPorId(id);
            return venta == null ? NotFound() : Ok(venta);
        }

        [HttpPost("{id}/cancelar")]
        public IActionResult Cancelar(Guid id)
        {
            var result = _service.CancelarVenta(id);
            return Ok(result);
        }
    }
}
