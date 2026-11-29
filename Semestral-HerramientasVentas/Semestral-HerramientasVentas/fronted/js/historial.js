/* ============================================================
   Reparación de Herramientas — Página: Historial (JS)
   Archivo: historial.js
   ============================================================ */

function initHistorial() {
  const tbody = document.getElementById('tblHistorial');
  const buscador = document.getElementById('buscadorHistorial');
  if (!tbody) return;

  let filtroTexto = '';

  function render() {
    let historial = leerLocal('rh_historial');
    const ordenes = leerLocal('rh_ordenes');

    if (historial.length === 0 && ordenes.length > 0) {
      historial = ordenes.map((o, index) => ({
        id: index + 1,
        tipo: 'Orden registrada',
        referencia: o.numeroOrden,
        descripcion: `Orden registrada para ${o.cliente}; equipo ${o.marca || ''} ${o.modelo || o.equipo || ''}.`,
        responsable: 'Administrador',
        fecha: o.fechaIngreso
      }));
      guardarLocal('rh_historial', historial);
    }

    historial = [...historial].sort((a, b) => new Date(b.fecha) - new Date(a.fecha));

    if (filtroTexto) {
      const q = filtroTexto.toLowerCase();
      historial = historial.filter(r =>
        (r.tipo || '').toLowerCase().includes(q) ||
        (r.referencia || '').toLowerCase().includes(q) ||
        (r.descripcion || '').toLowerCase().includes(q) ||
        (r.responsable || '').toLowerCase().includes(q)
      );
    }

    tbody.innerHTML = '';
    if (historial.length === 0) {
      tbody.innerHTML = '<tr><td colspan="5" style="text-align:center;color:var(--muted)">No hay movimientos registrados</td></tr>';
      return;
    }

    historial.forEach(r => {
      const tr = document.createElement('tr');
      tr.innerHTML = `
        <td><strong>${r.tipo}</strong></td>
        <td>${r.referencia || '-'}</td>
        <td>${r.descripcion || '-'}</td>
        <td>${r.responsable || '-'}</td>
        <td>${fmtFecha(r.fecha)} ${r.fecha ? new Date(r.fecha).toLocaleTimeString('es-CO', { hour: '2-digit', minute: '2-digit' }) : ''}</td>
      `;
      tbody.appendChild(tr);
    });
  }

  buscador.addEventListener('input', (e) => {
    filtroTexto = e.target.value.trim();
    render();
  });

  render();
}

document.addEventListener('DOMContentLoaded', () => {
  initHistorial();
});
