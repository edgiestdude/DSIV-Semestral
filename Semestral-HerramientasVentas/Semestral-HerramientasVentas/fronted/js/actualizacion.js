function initActualizacion() {
  const ordenes = leerLocal('rh_ordenes');
  const repuestos = leerLocal('rh_repuestos');

  const ordenSelect = document.getElementById('ordenSelect');
  const selParte = document.getElementById('parteRepuesto');

  // Llenar select de órdenes
  ordenSelect.innerHTML = '<option value="">Seleccione una orden</option>';
  ordenes.forEach(o => {
    const op = document.createElement('option');
    op.value = o.id;
    op.textContent = `${o.numeroOrden} · ${o.cliente} · ${o.equipo}`;
    ordenSelect.appendChild(op);
  });

  // Llenar select de repuestos
  if (selParte) {
    selParte.innerHTML = '<option value="">Seleccione repuesto</option>';
    repuestos.forEach(r => {
      const op = document.createElement('option');
      op.value = r.id;
      op.textContent = `${r.nombre} (${r.codigo})${r.stock <= r.stockMinimo ? ' bajo stock' : ''}`;
      selParte.appendChild(op);
    });
  }

  let ordenActual = null;
  let partesSeleccionadas = [];

  function cargarOrden(id) {
    const orden = ordenes.find(o => o.id === id);
    if (!orden) return;
    ordenActual = orden;
    partesSeleccionadas = orden.partes || [];

    document.getElementById('updDiagnostico').value = orden.diagnostico || '';
    document.getElementById('updTrabajos').value = orden.trabajosRealizados || '';
    document.getElementById('updManoObra').value = orden.costoManoObra || 0;

    renderPartes();
  }

  function renderPartes() {
    const tbody = document.getElementById('tblPartes');
    tbody.innerHTML = '';
    let sumaPartes = 0;
    partesSeleccionadas.forEach((p, i) => {
      sumaPartes += p.subtotal;
      const tr = document.createElement('tr');
      tr.innerHTML = `
        <td>${p.repuesto}</td>
        <td>${p.codigo}</td>
        <td>${fmtMoney(p.precioUnitario)}</td>
        <td>${p.cantidad}</td>
        <td><strong>${fmtMoney(p.subtotal)}</strong></td>
      `;
      tbody.appendChild(tr);
    });
    const manoObra = parseFloat(document.getElementById('updManoObra').value) || 0;
    const total = sumaPartes + manoObra;
    document.getElementById('sumPartes').textContent = fmtMoney(sumaPartes);
    document.getElementById('sumManoObra').textContent = fmtMoney(manoObra);
    document.getElementById('totalOrden').textContent = fmtMoney(total);
  }

  ordenSelect.addEventListener('change', (e) => {
    const id = parseInt(e.target.value);
    if (id) cargarOrden(id);
  });

  const ordenParam = new URLSearchParams(window.location.search).get('orden');
  if (ordenParam) {
    ordenSelect.value = ordenParam;
    const id = parseInt(ordenParam);
    if (id) cargarOrden(id);
  }

  document.getElementById('agregarParteBtn').addEventListener('click', () => {
    if (!ordenActual) {
      alert('Seleccione una orden primero');
      return;
    }
    const rId = parseInt(document.getElementById('parteRepuesto').value);
    const cant = parseInt(document.getElementById('parteCantidad').value) || 1;
    if (!rId) return;
    const r = repuestos.find(x => x.id === rId);
    const existe = partesSeleccionadas.find(p => p.idRepuesto === rId);
    if (existe) {
      existe.cantidad += cant;
      existe.subtotal = existe.cantidad * existe.precioUnitario;
    } else {
      partesSeleccionadas.push({
        idRepuesto: r.id,
        repuesto: r.nombre,
        codigo: r.codigo,
        cantidad: cant,
        precioUnitario: r.precioVenta,
        subtotal: cant * r.precioVenta
      });
    }
    renderPartes();
  });

  document.getElementById('updManoObra').addEventListener('input', renderPartes);

  document.getElementById('formActualizacion').addEventListener('submit', (e) => {
    e.preventDefault();
    if (!ordenActual) {
      alert('Seleccione una orden');
      return;
    }

    const diagnostico = document.getElementById('updDiagnostico').value.trim();
    const trabajos = document.getElementById('updTrabajos').value.trim();
    const manoObra = parseFloat(document.getElementById('updManoObra').value) || 0;
    const costoRepuestos = partesSeleccionadas.reduce((s, p) => s + p.subtotal, 0);
    const total = manoObra + costoRepuestos;

    const idx = ordenes.findIndex(o => o.id === ordenActual.id);
    if (idx >= 0) {
      ordenes[idx] = {
        ...ordenes[idx],
        diagnostico,
        trabajosRealizados: trabajos,
        costoManoObra: manoObra,
        costoRepuestos,
        total,
        partes: partesSeleccionadas,
        fechaActualizacion: new Date().toISOString()
      };
      guardarLocal('rh_ordenes', ordenes);
      registrarHistorial(
        'Actualización',
        ordenes[idx].numeroOrden,
        `Se actualizó la orden. Mano de obra: ${fmtMoney(manoObra)}; repuestos: ${fmtMoney(costoRepuestos)}; total: ${fmtMoney(total)}.`
      );
      alert('Orden actualizada correctamente.');
      location.href = 'inventario.html';
    }
  });
}

document.addEventListener('DOMContentLoaded', () => {
  initActualizacion();
});