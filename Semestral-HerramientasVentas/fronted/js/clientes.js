let clientesActuales = [];
async function cargarClientes() {
    clientesActuales = await apiRequest('clientes');
    const tbody = document.getElementById('tblClientes');
    tbody.textContent = '';
    clientesActuales.forEach(c => {
        const tr = fila(tbody, [c.nombre, c.telefono, c.email, c.direccion || '—']);
        const td = tr.insertCell();
        const editar = document.createElement('button');
        editar.type = 'button'; editar.className = 'btn btn-sm btn-primary'; editar.textContent = 'Editar';
        editar.addEventListener('click', () => prepararEdicion(c));
        td.appendChild(editar);
    });
}
function prepararEdicion(c) {
    document.getElementById('clienteId').value = c.id;
    document.getElementById('clienteNombre').value = c.nombre || '';
    document.getElementById('clienteTelefono').value = c.telefono || '';
    document.getElementById('clienteEmail').value = c.email || '';
    document.getElementById('clienteDireccion').value = c.direccion || '';
    document.getElementById('tituloFormulario').textContent = 'Editar cliente';
    document.getElementById('btnGuardarCliente').textContent = 'Guardar cambios';
    document.getElementById('btnCancelarEdicion').hidden = false;
    window.scrollTo({ top: 0, behavior: 'smooth' });
}
function limpiarFormularioCliente() {
    document.getElementById('formCliente').reset();
    document.getElementById('clienteId').value = '';
    document.getElementById('tituloFormulario').textContent = 'Añadir cliente';
    document.getElementById('btnGuardarCliente').textContent = 'Guardar cliente';
    document.getElementById('btnCancelarEdicion').hidden = true;
}
document.addEventListener('DOMContentLoaded', async () => {
    const form = document.getElementById('formCliente');
    document.getElementById('btnCancelarEdicion').addEventListener('click', limpiarFormularioCliente);
    form.addEventListener('submit', async e => {
        e.preventDefault();
        const id = document.getElementById('clienteId').value;
        const datos = {
            nombre: document.getElementById('clienteNombre').value.trim(),
            telefono: document.getElementById('clienteTelefono').value.trim(),
            email: document.getElementById('clienteEmail').value.trim(),
            direccion: document.getElementById('clienteDireccion').value.trim()
        };
        if (!nombreValido(datos.nombre)) {
            alert('El nombre solo puede contener letras y espacios (sin números) y debe tener al menos 2 caracteres.');
            return;
        }
        if (!telefonoValido(datos.telefono)) {
            alert('El teléfono debe tener más de 7 dígitos y solo puede contener números, espacios, +, guiones y paréntesis.');
            return;
        }
        try {
            if (id) await apiRequest(`clientes/${id}`, 'PUT', datos);
            else await apiRequest('clientes', 'POST', datos);
            alert(id ? 'Cliente actualizado correctamente.' : 'Cliente registrado correctamente.');
            limpiarFormularioCliente();
            await cargarClientes();
        } catch (error) { mostrarError(error); }
    });
    try { await cargarClientes(); } catch (error) { mostrarError(error); }
});
