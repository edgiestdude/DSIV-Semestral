/* Nueva orden: cliente existente y marca/herramienta de texto con autocompletado. */
async function initNuevaOrden() {
  const [clientes, ordenes] = await Promise.all([apiRequest('clientes'), apiRequest('ordenes')]);

  llenarSelect(
    'nuevaCliente',
    clientes,
    c => `${c.nombre} · ${c.telefono || 'Sin teléfono'}`,
    c => c.id,
    'Seleccione un cliente registrado'
  );

  const marcas = [...new Set(ordenes.map(o => o.marca).filter(Boolean))]
    .sort((a, b) => a.localeCompare(b));
  const herramientas = [...new Set(ordenes.map(o => o.modelo).filter(Boolean))]
    .sort((a, b) => a.localeCompare(b));

  const marcasList = document.getElementById('marcasFrecuentes');
  const herramientasList = document.getElementById('herramientasFrecuentes');

  marcas.forEach(m => marcasList.append(new Option(m, m)));
  herramientas.forEach(h => herramientasList.append(new Option(h, h)));

  const form = document.getElementById('formNuevaOrden');
  configurarValidaciones(form.id);

  form.addEventListener('submit', async e => {
    e.preventDefault();

    const clienteId = Number(document.getElementById('nuevaCliente').value);
    const marcaNombre = document.getElementById('nuevaMarca').value.trim();
    const modelo = document.getElementById('nuevaModelo').value.trim();
    const tipo = document.getElementById('nuevaTipo').value.trim();
    const fallas = document.getElementById('nuevaFallas').value.trim();

    if (!clienteId || !marcaNombre || !modelo || !tipo || !fallas) {
      alert('Seleccione un cliente y complete marca, herramienta, tipo y fallas reportadas.');
      return;
    }

    try {
      const marca = await apiRequest('marcas', 'POST', { nombreMarca: marcaNombre });

      const nuevaOrden = await apiRequest('ordenes', 'POST', {
        idCliente: clienteId,
        idMarca: marca.id,
        idEquipo: null,
        modelo,
        serie: document.getElementById('nuevaSerie').value.trim(),
        tipoHerramienta: tipo,
        estadoRecepcion: document.getElementById('nuevaEstadoRecepcion').value,
        fallasReportadas: fallas,
        notasRecepcion: document.getElementById('nuevaNotasRecepcion').value.trim()
      });

      alert(`Orden ${nuevaOrden.numeroOrden} creada correctamente.`);
      location.href = 'inventario.html';
    } catch (error) {
      mostrarError(error);
    }
  });
}

document.addEventListener('DOMContentLoaded', () => initNuevaOrden().catch(mostrarError));