const API = "http://localhost:5037";

let carrito = [];
let total = 0;

document.addEventListener("DOMContentLoaded", () => {

    const searchInput = document.getElementById("search");
    const productosUl = document.getElementById("productos");
    const carritoUl = document.getElementById("carrito");
    const totalSpan = document.getElementById("total");

    searchInput.addEventListener("input", buscarProductos);

    // ===== UI =====
    function showSpinner() {
        document.getElementById("spinner").classList.remove("d-none");
    }

    function hideSpinner() {
        document.getElementById("spinner").classList.add("d-none");
    }

    function showAlert(message, type = "success") {
        const c = document.getElementById("alertContainer");
        const a = document.createElement("div");
        a.className = `alert alert-${type} alert-dismissible fade show`;
        a.innerHTML = `
            ${message}
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        `;
        c.appendChild(a);
        setTimeout(() => a.remove(), 3000);
    }

    // ===== POS =====
    async function buscarProductos() {
        const q = searchInput.value.trim();
        if (q.length === 0) {
            productosUl.innerHTML = "";
            return;
        }

        const res = await fetch(`${API}/api/productos?search=${q}`);
        if (!res.ok) return;

        const productos = await res.json();

        productosUl.innerHTML = "";
        productos.forEach(p => {
            productosUl.innerHTML += `
            <li class="list-group-item d-flex justify-content-between align-items-center">
                ${p.nombre} - $${p.precio}
                <button class="btn btn-sm btn-primary"
                    onclick="agregar('${p.id}', '${p.nombre}', ${p.precio})">
                    <i class="bi bi-plus"></i>
                </button>
            </li>`;
        });
    }

    window.agregar = function (id, nombre, precio) {
        const item = carrito.find(x => x.id === id);
        if (item) item.cantidad++;
        else carrito.push({ id, nombre, precio, cantidad: 1 });

        renderCarrito();
    };

    window.quitar = function (id) {
        carrito = carrito.filter(i => i.id !== id);
        renderCarrito();
    };

    function renderCarrito() {
        carritoUl.innerHTML = "";
        total = 0;

        carrito.forEach(i => {
            total += i.precio * i.cantidad;
            carritoUl.innerHTML += `
            <li class="list-group-item d-flex justify-content-between">
                ${i.nombre} x ${i.cantidad}
                <button class="btn btn-sm btn-danger" onclick="quitar('${i.id}')">-</button>
            </li>`;
        });

        totalSpan.innerText = total.toFixed(2);
    }

    window.pagar = async function () {
        if (carrito.length === 0) {
            showAlert("Carrito vacío", "warning");
            return;
        }

        showSpinner();

        try {
            // Crear venta
            const ventaRes = await fetch(`${API}/api/ventas`, {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({
                    items: carrito.map(i => ({
                        productoId: i.id,
                        cantidad: i.cantidad
                    }))
                })
            });

            if (!ventaRes.ok) throw new Error();
            const venta = await ventaRes.json();

            // Pagar
            const metodo = document.getElementById("metodo").value;
            const monto = parseFloat(document.getElementById("monto").value);

            const pagoRes = await fetch(`${API}/api/ventas/${venta.id}/pagos`, {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({
                    metodo,
                    monto,
                    reference: metodo === "CARD" ? "123456" : null
                })
            });

            if (!pagoRes.ok) throw new Error();
            const pago = await pagoRes.json();

            showAlert(pago.message ?? "Venta pagada correctamente", "success");

            carrito = [];
            renderCarrito();
        }
        catch {
            showAlert("Error al procesar la venta", "danger");
        }
        finally {
            hideSpinner();
        }
    };
});
