using POS_API_Front_MVC.Entities;

namespace POS_API_Front_MVC.Interfaces
{
    public interface IProductoService
    {
        IEnumerable<Producto> ObtenerTodos(string? search);
        Producto? ObtenerPorId(Guid id);
        void Crear(Producto producto);
        void Actualizar(Producto producto);
        void Eliminar(Guid id);
    }
}
