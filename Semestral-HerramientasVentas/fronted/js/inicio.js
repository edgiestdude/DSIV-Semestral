// Carga los datos del servidor al abrir el dashboard.
async function initInicio() {
    const publicHome = document.getElementById('publicHome');
    const dashboard = document.getElementById('dashboard');
    const hasSession = localStorage.getItem('rh_sesion') === 'activa';

    if (!dashboard) {
        if (publicHome) publicHome.hidden = false;
        renderNoticias();
        return;
    }

    if (!hasSession) {
        location.replace('login.html');
        return;
    }

    // El panel se abre únicamente después de iniciar sesión.
    if (publicHome) publicHome.hidden = true;
    dashboard.hidden = false;
    const [ordenes, inventario] = await Promise.all([apiRequest('ordenes'), apiRequest('inventario-herramientas')]);
    actualizarIndicadores(ordenes);
    const disponibles = inventario.reduce((s, h) => s + h.cantidadDisponible, 0);
    const vendidas = inventario.reduce((s, h) => s + h.cantidadVendida, 0);
    const totalVentasHerramientas = inventario.reduce((s, h) => s + Number(h.totalVendido || 0), 0);
    const ventasKpi = document.getElementById('kpi-ventas-herramientas');
    if (ventasKpi) ventasKpi.textContent = fmtMoney(totalVentasHerramientas);
    document.getElementById('kpi-stock').textContent = disponibles;
    document.getElementById('kpi-vendidas').textContent = vendidas;
    mostrarOrdenesRecientes(ordenes);
}

// Cuenta las órdenes que siguen abiertas.
function contarActivas(ordenes) {
    return ordenes.filter(o => o.estado !== 'Entregado' && o.estado !== 'Cancelado').length;
}

// Cuenta las órdenes que ya están listas para entregar.
function contarListas(ordenes) {
    return ordenes.filter(o => o.estado === 'Listo').length;
}

// Suma las órdenes entregadas dentro del mes actual.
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

// Pinta los indicadores principales del panel.
function actualizarIndicadores(ordenes) {
    document.getElementById('kpi-activas').textContent = contarActivas(ordenes);
    document.getElementById('kpi-listas').textContent = contarListas(ordenes);
    document.getElementById('kpi-ingresos').textContent = fmtMoney(calcularIngresosMes(ordenes));
}

// Muestra hasta cinco órdenes recientes con acceso a su actualización.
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

// Inicia la carga y presenta los errores de API al usuario.
document.addEventListener('DOMContentLoaded', () => {
    initInicio().catch(mostrarError);
});
