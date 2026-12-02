// Consulta las colecciones existentes y conecta los filtros de inventario.
async function initInventario() {
  // Conserva los endpoints actuales para órdenes, clientes, máquinas y alquileres.
  const [clientes, maquinas, alquileres, ordenes, herramientas] = await Promise.all(
    ['clientes', 'maquinas', 'alquileres', 'ordenes', 'herramientas'].map(x => apiRequest(x))
  );

  const el = id => document.getElementById(id);
  const q = id => el(id).value.trim().toLowerCase();
  const match = (v, id) => v.toLowerCase().includes(q(id));

  // Actualiza las tablas aplicando los filtros de texto y estado.
  function render() {
    ['tblClientesInventario', 'tblMaquinas', 'tblAlquileres', 'tblOrdenes', 'tblHerramientas']
      .forEach(id => el(id).textContent = '');

    clientes
      .filter(c => match(`${c.nombre} ${c.telefono} ${c.email}`, 'filtroCliente'))
      .forEach(c => fila(el('tblClientesInventario'), [
        c.nombre,
        c.telefono,
        c.email,
        c.direccion,
        fmtFecha(c.fechaRegistro)
      ]));

    maquinas
      .filter(m =>
        match(`${m.codigo} ${m.nombre} ${m.marca} ${m.modelo}`, 'filtroMaquina') &&
        (!el('filtroEstadoMaquina').value || m.estado === el('filtroEstadoMaquina').value)
      )
      .forEach(m => fila(el('tblMaquinas'), [
        m.codigo,
        m.nombre,
        m.marca,
        m.modelo,
        m.estado,
        fmtMoney(m.precioDia)
      ]));

    alquileres
      .filter(a =>
        match(`${a.codigo} ${a.cliente} ${a.maquina}`, 'filtroAlquiler') &&
        (!el('filtroEstadoAlquiler').value || a.estado === el('filtroEstadoAlquiler').value)
      )
      .forEach(a => fila(el('tblAlquileres'), [
        a.codigo,
        a.cliente,
        a.maquina,
        fmtFecha(a.fechaInicio),
        fmtFecha(a.fechaDevolucion),
        a.estado,
        fmtMoney(a.total)
      ]));

    herramientas.forEach(h => fila(el('tblHerramientas'), [
      h.nombre,
      h.marca,
      h.tipo,
      fmtMoney(h.precio)
    ]));

    ordenes.forEach(o => {
      const tr = fila(el('tblOrdenes'), [
        o.numeroOrden,
        o.cliente,
        o.estado,
        fmtMoney(o.total)
      ]);
      const a = document.createElement('a');
      a.textContent = 'Actualizar';
      a.href = 'actualizacion.html?orden=' + encodeURIComponent(o.id);
      tr.insertCell().append(a);
    });
  }

  // Re-renderiza las tablas al cambiar cualquier criterio de búsqueda.
  ['filtroCliente', 'filtroMaquina', 'filtroEstadoMaquina', 'filtroAlquiler', 'filtroEstadoAlquiler']
    .forEach(id => el(id).addEventListener('input', render));

  render();
}

// Inicia la consulta al terminar de cargar el documento.
document.addEventListener('DOMContentLoaded', () => initInventario().catch(mostrarError));