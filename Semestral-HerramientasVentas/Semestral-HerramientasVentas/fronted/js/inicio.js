// Carga los datos del servidor al abrir el dashboard.
async function initInicio() {
    const ordenes = await apiRequest('ordenes');
    actualizarIndicadores(ordenes);
    mostrarOrdenesRecientes(ordenes);
    renderNoticias();
}

function contarActivas(ordenes) {
    return ordenes.filter(o => o.estado !== 'Entregado' && o.estado !== 'Cancelado').length;
}

function contarListas(ordenes) {
    return ordenes.filter(o => o.estado === 'Listo').length;
}

function calcularIngresosMes(ordenes) {
    const ahora = new Date();
    const inicio = new Date(ahora.getFullYear(), ahora.getMonth(), 1);
    const fin = new Date(ahora.getFullYear(), ahora.getMonth() + 1, 1);
    let ingresos = 0;

    for (const orden of ordenes) {
        const fecha = new Date(orden.fechaEntrega);
        if (orden.estado === 'Entregado' && fecha >= inicio && fecha < fin) {
            ingresos += orden.total;
        }
    }
    return ingresos;
}

function actualizarIndicadores(ordenes) {
    document.getElementById('kpi-activas').textContent = contarActivas(ordenes);
    document.getElementById('kpi-listas').textContent = contarListas(ordenes);
    document.getElementById('kpi-ingresos').textContent = fmtMoney(calcularIngresosMes(ordenes));
}

function mostrarOrdenesRecientes(ordenes) {
    const tbody = document.getElementById('tblDashboard');
    tbody.textContent = '';
    const recientes = [...ordenes]
        .sort((a, b) => new Date(b.fechaIngreso) - new Date(a.fechaIngreso))
        .slice(0, 5);

    for (const orden of recientes) {
        const tr = fila(tbody, [orden.numeroOrden, orden.cliente,
            `${orden.marca} ${orden.modelo}`, fmtMoney(orden.total), fmtFecha(orden.fechaIngreso)]);
        const enlace = document.createElement('a');
        enlace.className = 'btn btn-sm btn-primary';
        enlace.textContent = 'Actualizar';
        enlace.href = 'actualizacion.html?orden=' + encodeURIComponent(orden.id);
        tr.insertCell().append(enlace);
    }
}

document.addEventListener('DOMContentLoaded', () => {
    initInicio().catch(mostrarError);
});
