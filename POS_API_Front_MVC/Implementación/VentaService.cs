using Microsoft.EntityFrameworkCore;
using POS_API_Front_MVC.Data;
using POS_API_Front_MVC.DTOs;
using POS_API_Front_MVC.Entities;
using POS_API_Front_MVC.Interfaces;

namespace POS_API_Front_MVC.Implementación
{
    public class VentaService : IVentaService
    {
        private readonly AppDbContext _context;
        private const decimal IVA = 0.16m;

        public VentaService(AppDbContext context)
        => _context = context;
        


        public Guid CrearVenta(CrearVentaRequest request)
        {
            if (request.Items == null || !request.Items.Any())
                throw new Exception("La venta debe tener al menos un producto.");

            var venta = new Venta
            {
                Id = Guid.NewGuid(),
                Folio = GenerarFolio()
            };

            decimal subtotal = 0;

            foreach(var item in request.Items)
            {
                var producto = _context.Productos.Find(item.ProductoId)
                    ?? throw new Exception("Cantidad invalida.");

                var totalLinea = producto.Precio * item.Cantidad;

                venta.Items.Add(new VentaItem
                {
                    Id = Guid.NewGuid(),
                    VentaId = venta.Id,
                    ProductoId = producto.Id,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = producto.Precio,
                    TotalLinea = totalLinea
                });

                subtotal += totalLinea;
            }

            venta.Subtotal = subtotal;
            venta.Impuestos = Math.Round(subtotal * IVA, 2);
            venta.Total = venta.Subtotal + venta.Impuestos;

            _context.Ventas.Add(venta);
            _context.SaveChanges();

            return venta.Id;

        }

        public Venta? ObtenerPorId(Guid id)
        {
            return _context.Ventas
                .Where(v => v.Id == id)
                .Select(v => v)
                .FirstOrDefault();
        }

        private string GenerarFolio()
        {
            return $"VEN-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..6]}";
        }

        public CancelarVentaResponse CancelarVenta(Guid ventaId)
        {
            using var tx = _context.Database.BeginTransaction();

            var venta = _context.Ventas
                .Include(v => v.Items)
                .FirstOrDefault(v => v.Id == ventaId)
                ?? throw new Exception("Venta no encontrada");

            if (venta.Estado != "PAID")
                throw new Exception("Solo se pueden cancelar ventas pagadas");

            foreach (var item in venta.Items)
            {
                var producto = _context.Productos
                    .First(p => p.Id == item.ProductoId);

                producto.Stock += item.Cantidad;
            }

            venta.Estado = "CANCELED";

            _context.SaveChanges();
            tx.Commit();

            return new CancelarVentaResponse
            {
                Message = "Venta cancelada y stock revertido"
            };
        }
    }
}
