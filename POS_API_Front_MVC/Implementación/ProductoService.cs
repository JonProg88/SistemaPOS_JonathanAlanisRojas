using POS_API_Front_MVC.Data;
using POS_API_Front_MVC.Entities;
using POS_API_Front_MVC.Interfaces;

namespace POS_API_Front_MVC.Implementación
{
    public class ProductoService : IProductoService
    {
        private readonly AppDbContext _context;

        public ProductoService(AppDbContext context)
        => _context = context;
        

        public IEnumerable<Producto> ObtenerTodos(string? search)
        {
            var query = _context.Productos.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p =>
                    p.SKU.Contains(search) ||
                    p.Nombre.Contains(search));
            }

            return query.ToList();
        }
        public Producto? ObtenerPorId(Guid id)
        => _context.Productos.Find(id);

        public void Crear(Producto producto)
        {
            if (producto.Precio <= 0)
                throw new Exception("El precio debe ser mayor a 0");

            _context.Productos.Add(producto);
            _context.SaveChanges();
        }

        public void Actualizar(Producto producto)
        {
            _context.Productos.Update(producto);
            _context.SaveChanges();
        }

       

        public void Eliminar(Guid id)
        {
            var producto = _context.Productos.Find(id);
            if (producto == null) return;

            _context.Productos.Remove(producto);
            _context.SaveChanges();
        }

        

      
    }
}
