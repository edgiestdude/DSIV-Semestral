/* ============================================================
   Reparación de Herramientas — Página: Nueva Orden (JS)
   Archivo: nueva-orden.js
   ============================================================ */

function initNuevaOrden() {
  const clientes = leerLocal('rh_clientes');
  const marcas = leerLocal('rh_marcas');
  const equipos = leerLocal('rh_equipos');

  llenarSelect('nuevaCliente', clientes, c => c.nombre, c => c.id, 'Seleccione un cliente');
  llenarSelect('nuevaMarca', marcas, m => m.nombreMarca, m => m.id, 'Seleccione marca');
  llenarSelect('nuevaEquipo', equipos, e => `${e.marca} ${e.modelo} (${e.serie})`, e => e.id, 'Usar equipo existente…');

  configurarValidaciones('formNuevaOrden');

  document.getElementById('formNuevaOrden').addEventListener('submit', (e) => {
    e.preventDefault();
    const clienteId = parseInt(document.getElementById('nuevaCliente').value);
    const marcaId = parseInt(document.getElementById('nuevaMarca').value);
    const modelo = document.getElementById('nuevaModelo').value.trim();
    const serie = document.getElementById('nuevaSerie').value.trim();
    const tipo = document.getElementById('nuevaTipo').value;
    const estadoRec = document.getElementById('nuevaEstadoRecepcion').value;
    const fallas = document.getElementById('nuevaFallas').value.trim();
    const notas = document.getElementById('nuevaNotasRecepcion').value.trim();
    const fotos = document.getElementById('nuevaFotos').files;

    if (!clienteId || !marcaId || !modelo || !fallas) return;

    const ordenes = leerLocal('rh_ordenes');
    const nuevaId = ordenes.length ? Math.max(...ordenes.map(o => o.id)) + 1 : 1;
    const nuevaOrden = {
      id: nuevaId,
      numeroOrden: 'OT-' + String(nuevaId).padStart(6, '0'),
      idEquipo: document.getElementById('nuevaEquipo').value ? parseInt(document.getElementById('nuevaEquipo').value) : null,
      idCliente: clienteId,
      cliente: document.getElementById('nuevaCliente').selectedOptions[0]?.text || '',
      idMarca: marcaId,
      marca: document.getElementById('nuevaMarca').selectedOptions[0]?.text || '',
      modelo,
      serie,
      tipoHerramienta: tipo,
      estadoRecepcion: estadoRec,
      fallasReportadas: fallas,
      notasRecepcion: notas,
      fotos: Array.from(fotos).map(f => f.name),
      fechaIngreso: new Date().toISOString(),
      estado: 'Pendiente',
      costoManoObra: 0,
      costoRepuestos: 0,
      total: 0,
      diagnostico: '',
      trabajosRealizados: '',
      partes: [],
      notasInternas: ''
    };

    ordenes.push(nuevaOrden);
    guardarLocal('rh_ordenes', ordenes);
    registrarHistorial(
      'Nueva orden',
      nuevaOrden.numeroOrden,
      `Se registró la orden para ${nuevaOrden.cliente}; equipo ${nuevaOrden.marca} ${nuevaOrden.modelo}.`
    );
    alert(`Orden ${nuevaOrden.numeroOrden} creada correctamente.`);
    location.href = 'inventario.html';
  });
}

document.addEventListener('DOMContentLoaded', () => {
  initNuevaOrden();
});