using Microsoft.EntityFrameworkCore;
using POS_API_Front_MVC.Data;
using POS_API_Front_MVC.DTOs;
using POS_API_Front_MVC.Entities;
using POS_API_Front_MVC.Interfaces;

namespace POS_API_Front_MVC.Implementación
{
    public class PagoService : IPagoService
    {
        private readonly AppDbContext _context;

        public PagoService(AppDbContext context)
            => _context = context;

        public PagoResponse PagarVenta(Guid ventaId, PagarVentaRequest request)
        {
            using var tx = _context.Database.BeginTransaction();

            var venta = _context.Ventas
                .Include(v => v.Items)
                .FirstOrDefault(v => v.Id == ventaId)
                ?? throw new Exception("Venta no encontrada");

            if (venta.Estado != "CREATED")
                throw new Exception("La venta no se puede pagar");

            if (request.Monto <= 0)
                throw new Exception("Monto inválido");

            decimal cambio = 0;
            string status = "APPROVED";
            string? authCode = null;

            // VALIDAR Y CREAR PAGO
            if (request.Metodo == "CARD")
            {
                if (string.IsNullOrWhiteSpace(request.Reference))
                    throw new Exception("Referencia requerida para pago con tarjeta");

                if (request.Reference.Contains("FAIL"))
                {
                    tx.Rollback();
                    return new PagoResponse
                    {
                        Status = "DECLINED",
                        Message = "Pago rechazado"
                    };
                }

                if (request.Monto < venta.Total)
                    throw new Exception("Monto insuficiente");

                authCode = Guid.NewGuid().ToString()[..8];

                var pago = new Pago
                {
                    Id = Guid.NewGuid(),
                    VentaId = venta.Id,
                    Metodo = "CARD",
                    Monto = request.Monto,
                    Reference = request.Reference,
                    Status = "APPROVED",
                    AuthCode = authCode
                };

                _context.Pagos.Add(pago);
            }
            else if (request.Metodo == "CASH")
            {
                if (request.Monto < venta.Total)
                    throw new Exception("Monto insuficiente");

                cambio = request.Monto - venta.Total;

                var pago = new Pago
                {
                    Id = Guid.NewGuid(),
                    VentaId = venta.Id,
                    Metodo = "CASH",
                    Monto = request.Monto,
                    Status = "APPROVED"
                };

                _context.Pagos.Add(pago);
            }
            else
            {
                throw new Exception("Método de pago no válido");
            }

            // DESCONTAR STOCK (INVENTARIO)
            foreach (var item in venta.Items)
            {
                var producto = _context.Productos
                    .First(p => p.Id == item.ProductoId);

                if (producto.Stock < item.Cantidad)
                    throw new Exception($"Stock insuficiente para el producto {producto.Nombre}");

                producto.Stock -= item.Cantidad;
            }

            // MARCAR VENTA COMO PAGADA
            venta.Estado = "PAID";

            //  GUARDAR TODO JUNTO
            _context.SaveChanges();
            tx.Commit();

            return new PagoResponse
            {
                Status = status,
                Cambio = cambio,
                AuthCode = authCode,
                Message = "Pago aplicado correctamente"
            };
        }
    }
}

