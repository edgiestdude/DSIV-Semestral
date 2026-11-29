/* ============================================================
   Reparación de Herramientas — Página: Inicio (JS)
   Archivo: inicio.js
   ============================================================ */

function initInicio() {
  const ordenes = leerLocal('rh_ordenes');
  const repuestos = leerLocal('rh_repuestos');

  const ahora = new Date();
  const mesInicio = new Date(ahora.getFullYear(), ahora.getMonth(), 1);

  const activas = ordenes.filter(o => !['Entregado', 'Cancelado'].includes(o.estado)).length;
  const listas = ordenes.filter(o => o.estado === 'Listo').length;
  const ingresos = ordenes
    .filter(o => o.estado === 'Entregado')
    .reduce((s, o) => s + (parseFloat(o.total) || 0), 0);
  const stockBajo = repuestos.filter(r => r.stock <= r.stockMinimo).length;

  document.getElementById('kpi-activas').textContent = activas;
  document.getElementById('kpi-listas').textContent = listas;
  document.getElementById('kpi-ingresos').textContent = fmtMoney(ingresos);
  document.getElementById('kpi-stock').textContent = stockBajo;

  const tbody = document.getElementById('tblDashboard');
  if (tbody) {
    tbody.innerHTML = '';
    const recientes = [...ordenes]
      .sort((a, b) => new Date(b.fechaIngreso) - new Date(a.fechaIngreso))
      .slice(0, 5);
    recientes.forEach(o => {
      const tr = document.createElement('tr');
      tr.innerHTML = `
        <td><strong>${o.numeroOrden}</strong></td>
        <td>${o.cliente}</td>
        <td>${o.equipo}</td>
        <td>${fmtMoney(o.total)}</td>
        <td>${fmtFecha(o.fechaIngreso)}</td>
        <td><button type="button" class="btn btn-sm btn-primary" onclick="location.href='actualizacion.html?orden=${encodeURIComponent(o.id)}'">Actualizar</button></td>
      `;
      tbody.appendChild(tr);
    });
  }

  renderNoticias();
}

document.addEventListener('DOMContentLoaded', () => {
  initInicio();
});