/* ============================================================
   Reparación de Herramientas — Página: Inventario (JS)
   Archivo: inventario.js
   ============================================================ */

function initInventario() {
  const marcas = leerLocal('rh_marcas');
  const repuestos = leerLocal('rh_repuestos');

  llenarSelect('filtroMarca', marcas, m => m.nombreMarca, m => m.id, 'Todas las marcas');

  let filtroMarca = '';
  let filtroCliente = '';
  let filtroMaquina = '';
  let filtroEstadoMaquina = '';
  let filtroAlquiler = '';
  let filtroEstadoAlquiler = '';

  function renderRepuestos() {
    const filtrados = filtroMarca
      ? repuestos.filter(r => r.idMarca == filtroMarca)
      : repuestos;
    const disponibles = filtrados.filter(r => r.stock > r.stockMinimo);
    const tbody = document.getElementById('tblDisponibles');
    tbody.innerHTML = '';

    if (disponibles.length === 0) {
      tbody.innerHTML = '<tr><td colspan="7" style="text-align:center;color:var(--muted)">Sin repuestos disponibles</td></tr>';
      return;
    }

    disponibles.forEach(r => {
      const tr = document.createElement('tr');
      tr.innerHTML = `
        <td><strong>${r.codigo}</strong></td>
        <td>${r.nombre}</td>
        <td>${r.marca}</td>
        <td>${fmtMoney(r.precioCosto)}</td>
        <td>${fmtMoney(r.precioVenta)}</td>
        <td><strong>${r.stock}</strong></td>
        <td>${r.stockMinimo}</td>
      `;
      tbody.appendChild(tr);
    });
  }

  function renderClientes() {
    const q = filtroCliente.toLowerCase();
    let clientes = leerLocal('rh_clientes');
    if (q) {
      clientes = clientes.filter(c =>
        (c.nombre || '').toLowerCase().includes(q) ||
        (c.telefono || '').toLowerCase().includes(q) ||
        (c.email || '').toLowerCase().includes(q)
      );
    }

    const tbody = document.getElementById('tblClientesInventario');
    tbody.innerHTML = '';
    if (clientes.length === 0) {
      tbody.innerHTML = '<tr><td colspan="5" style="text-align:center;color:var(--muted)">Sin clientes encontrados</td></tr>';
      return;
    }

    clientes.forEach(c => {
      const tr = document.createElement('tr');
      tr.innerHTML = `
        <td><strong>${c.nombre}</strong></td>
        <td>${c.telefono || '-'}</td>
        <td>${c.email || '-'}</td>
        <td>${c.direccion || '-'}</td>
        <td>${fmtFecha(c.fechaRegistro)}</td>
      `;
      tbody.appendChild(tr);
    });
  }

  function renderMaquinas() {
    let maquinas = leerLocal('rh_maquinas');
    if (maquinas.length === 0) {
      maquinas = [
        { id: 1, codigo: 'MAQ-001', nombre: 'Taladro industrial', marca: 'Bosch', modelo: 'GBH 2-28', estado: 'Disponible', precioDia: 25 },
        { id: 2, codigo: 'MAQ-002', nombre: 'Sierra circular', marca: 'DeWalt', modelo: 'DWE575', estado: 'Alquilada', precioDia: 30 },
        { id: 3, codigo: 'MAQ-003', nombre: 'Compresor', marca: 'Truper', modelo: 'COMP-50', estado: 'En mantenimiento', precioDia: 20 }
      ];
      guardarLocal('rh_maquinas', maquinas);
    }

    const q = filtroMaquina.toLowerCase();
    maquinas = maquinas.filter(m =>
      (!filtroEstadoMaquina || m.estado === filtroEstadoMaquina) &&
      (!q || `${m.nombre} ${m.marca} ${m.modelo} ${m.codigo}`.toLowerCase().includes(q))
    );

    const tbody = document.getElementById('tblMaquinas');
    tbody.innerHTML = '';
    if (maquinas.length === 0) {
      tbody.innerHTML = '<tr><td colspan="6" style="text-align:center;color:var(--muted)">Sin máquinas encontradas</td></tr>';
      return;
    }

    maquinas.forEach(m => {
      const tr = document.createElement('tr');
      tr.innerHTML = `
        <td><strong>${m.codigo}</strong></td>
        <td>${m.nombre}</td>
        <td>${m.marca}</td>
        <td>${m.modelo}</td>
        <td>${m.estado}</td>
        <td>${fmtMoney(m.precioDia)}</td>
      `;
      tbody.appendChild(tr);
    });
  }

  function renderAlquileres() {
    let alquileres = leerLocal('rh_alquileres');
    if (alquileres.length === 0) {
      alquileres = [
        { id: 1, codigo: 'ALQ-001', cliente: 'Juan Pérez', maquina: 'Sierra circular DeWalt DWE575', fechaInicio: '2026-11-26', fechaDevolucion: '2026-11-30', estado: 'Activo', total: 120 },
        { id: 2, codigo: 'ALQ-002', cliente: 'María Gómez', maquina: 'Taladro industrial Bosch GBH 2-28', fechaInicio: '2026-11-20', fechaDevolucion: '2026-11-24', estado: 'Devuelto', total: 125 }
      ];
      guardarLocal('rh_alquileres', alquileres);
    }

    const q = filtroAlquiler.toLowerCase();
    alquileres = alquileres.filter(a =>
      (!filtroEstadoAlquiler || a.estado === filtroEstadoAlquiler) &&
      (!q || `${a.codigo} ${a.cliente} ${a.maquina}`.toLowerCase().includes(q))
    );

    const tbody = document.getElementById('tblAlquileres');
    tbody.innerHTML = '';
    if (alquileres.length === 0) {
      tbody.innerHTML = '<tr><td colspan="7" style="text-align:center;color:var(--muted)">Sin alquileres encontrados</td></tr>';
      return;
    }

    alquileres.forEach(a => {
      const tr = document.createElement('tr');
      tr.innerHTML = `
        <td><strong>${a.codigo}</strong></td>
        <td>${a.cliente}</td>
        <td>${a.maquina}</td>
        <td>${fmtFecha(a.fechaInicio)}</td>
        <td>${fmtFecha(a.fechaDevolucion)}</td>
        <td>${a.estado}</td>
        <td><strong>${fmtMoney(a.total)}</strong></td>
      `;
      tbody.appendChild(tr);
    });
  }

  document.getElementById('filtroMarca').addEventListener('change', e => {
    filtroMarca = e.target.value;
    renderRepuestos();
  });
  document.getElementById('filtroCliente').addEventListener('input', e => {
    filtroCliente = e.target.value.trim();
    renderClientes();
  });
  document.getElementById('filtroMaquina').addEventListener('input', e => {
    filtroMaquina = e.target.value.trim();
    renderMaquinas();
  });
  document.getElementById('filtroEstadoMaquina').addEventListener('change', e => {
    filtroEstadoMaquina = e.target.value;
    renderMaquinas();
  });
  document.getElementById('filtroAlquiler').addEventListener('input', e => {
    filtroAlquiler = e.target.value.trim();
    renderAlquileres();
  });
  document.getElementById('filtroEstadoAlquiler').addEventListener('change', e => {
    filtroEstadoAlquiler = e.target.value;
    renderAlquileres();
  });

  renderRepuestos();
  renderClientes();
  renderMaquinas();
  renderAlquileres();
}

document.addEventListener('DOMContentLoaded', () => {
  initInventario();
});
