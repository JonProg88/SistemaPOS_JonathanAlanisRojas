const API = "http://localhost:5037";
let modal;

document.addEventListener("DOMContentLoaded", () => {
    modal = new bootstrap.Modal(document.getElementById("productoModal"));
});

// ===== UI =====
function showSpinner() {
    document.getElementById("spinner").classList.remove("d-none");
}

function hideSpinner() {
    document.getElementById("spinner").classList.add("d-none");
}

function showAlert(message, type = "success") {
    const container = document.getElementById("alertContainer");

    const alert = document.createElement("div");
    alert.className = `alert alert-${type} alert-dismissible fade show`;
    alert.innerHTML = `
        ${message}
        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
    `;

    container.appendChild(alert);

    setTimeout(() => alert.remove(), 3000);
}

function clearForm() {
    document.getElementById("id").value = "";
    document.getElementById("sku").value = "";
    document.getElementById("nombre").value = "";
    document.getElementById("precio").value = "";
    document.getElementById("stock").value = "";
}

// ===== CRUD =====
function openCreate() {
    clearForm();
    document.getElementById("modalTitle").innerText = "Nuevo Producto";
    modal.show();
}

async function openEdit(id) {
    const res = await fetch(`${API}/api/productos/${id}`);
    const p = await res.json();

    document.getElementById("id").value = p.id;
    document.getElementById("sku").value = p.sku;
    document.getElementById("nombre").value = p.nombre;
    document.getElementById("precio").value = p.precio;
    document.getElementById("stock").value = p.stock;

    document.getElementById("modalTitle").innerText = "Editar Producto";
    modal.show();
}

async function save() {
    showSpinner();

    const producto = {
        id: document.getElementById("id").value,
        sku: document.getElementById("sku").value,
        nombre: document.getElementById("nombre").value,
        precio: Number(document.getElementById("precio").value),
        stock: Number(document.getElementById("stock").value)
    };

    const isEdit = producto.id !== "";
    const url = isEdit
        ? `${API}/api/productos/${producto.id}`
        : `${API}/api/productos`;

    try {
        const res = await fetch(url, {
            method: isEdit ? "PUT" : "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(producto)
        });

        if (!res.ok) throw new Error();

        modal.hide();
        showAlert(isEdit ? "Producto actualizado" : "Producto creado");
        setTimeout(() => location.reload(), 600);
    }
    catch {
        showAlert("Error al guardar", "danger");
    }
    finally {
        hideSpinner();
    }
}

async function confirmDelete(id) {
    if (!confirm("¿Eliminar este producto?")) return;

    showSpinner();

    try {
        const res = await fetch(`${API}/api/productos/${id}`, {
            method: "DELETE"
        });

        if (!res.ok) throw new Error();

        showAlert("Producto eliminado");
        setTimeout(() => location.reload(), 600);
    }
    catch {
        showAlert("Error al eliminar", "danger");
    }
    finally {
        hideSpinner();
    }
}
