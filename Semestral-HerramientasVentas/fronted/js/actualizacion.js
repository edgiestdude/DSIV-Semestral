// Carga las órdenes existentes y prepara el formulario para editar una.
async function initActualizacion() {
  const ordenes = await apiRequest('ordenes');
  const el = id => document.getElementById(id);

  // Llena el selector con datos de la API sin alterar su contrato.
  llenarSelect(
    'ordenSelect',
    ordenes,
    o => `${o.numeroOrden} · ${o.cliente} · ${o.marca} ${o.modelo}`,
    o => o.id
  );

  // Consulta los detalles de la orden seleccionada para editarla.
  const cargar = async () => {
    if (!el('ordenSelect').value) return;

    const o = await apiRequest('ordenes/' + el('ordenSelect').value);

    el('updFallasReportadas').value = o.fallasReportadas || '';
    el('updDiagnostico').value = o.diagnostico || '';
    el('updTrabajos').value = o.trabajosRealizados;
    el('updManoObra').value = o.costoManoObra;
    el('updEstado').value = o.estado;
    total();
  };

  // Refleja el costo de mano de obra en el resumen del formulario.
  const total = () => el('totalOrden').textContent = fmtMoney(el('updManoObra').value);

  el('ordenSelect').onchange = () => cargar().catch(mostrarError);
  el('updManoObra').oninput = total;

  // Envía la actualización por el endpoint PUT existente.
  el('formActualizacion').onsubmit = async e => {
    e.preventDefault();
    try {
      await apiRequest('ordenes/' + el('ordenSelect').value, 'PUT', {
        diagnostico: el('updDiagnostico').value,
        trabajosRealizados: el('updTrabajos').value,
        costoManoObra: Number(el('updManoObra').value),
        estado: el('updEstado').value
      });
      location.href = 'inicio2.html';
    } catch (error) {
      mostrarError(error);
    }
  };

  // Abre directamente la orden indicada en el parámetro de la URL.
  const id = new URLSearchParams(location.search).get('orden');
  if (id) {
    el('ordenSelect').value = id;
    await cargar();
  }
}

// Inicia el formulario cuando el HTML está listo.
document.addEventListener('DOMContentLoaded', () => initActualizacion().catch(mostrarError));