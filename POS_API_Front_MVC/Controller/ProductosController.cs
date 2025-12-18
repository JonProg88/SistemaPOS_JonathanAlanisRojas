using Microsoft.AspNetCore.Mvc;
using POS_API_Front_MVC.DTOs;
using POS_API_Front_MVC.Entities;
using POS_API_Front_MVC.Interfaces;

namespace POS_API_Front_MVC.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly IProductoService _service;

        public ProductosController(IProductoService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Get([FromQuery] string? search)
            => Ok(_service.ObtenerTodos(search));


        [HttpGet("{id}")]
        public IActionResult GetById(Guid id)
        {
            var producto = _service.ObtenerPorId(id);
            return producto == null ? NotFound() : Ok(producto);
        }

        [HttpPost]
        public IActionResult Post(ProductoCreateDto dto)
        {
            var producto = new Producto
            {
                Id = Guid.NewGuid(),
                SKU = dto.SKU,
                Nombre = dto.Nombre,
                Precio = dto.Precio,
                Stock = dto.Stock
            };

            _service.Crear(producto);
            return Ok(producto);
        }


        [HttpPut("{id}")]
        public IActionResult Put(Guid id, ProductoCreateDto dto)
        {
            var producto = _service.ObtenerPorId(id);
            if (producto == null) return NotFound();

            producto.SKU = dto.SKU;
            producto.Nombre = dto.Nombre;
            producto.Precio = dto.Precio;
            producto.Stock = dto.Stock;

            _service.Actualizar(producto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            _service.Eliminar(id);
            return NoContent();
        }




    }
}
