/* ============================================================
   Reparación de Herramientas — Página: Nueva Orden (JS)
   Archivo: nueva-orden.js
   ============================================================ */

async function initNuevaOrden() {
  const [clientes, marcas, equipos] = await Promise.all(['clientes','marcas','equipos'].map(x=>apiRequest(x)));

  llenarSelect('nuevaCliente', clientes, c => c.nombre, c => c.id, 'Seleccione un cliente');
  llenarSelect('nuevaMarca', marcas, m => m.nombreMarca, m => m.id, 'Seleccione marca');
  llenarSelect('nuevaEquipo', equipos, e => `${e.marca} ${e.modelo} (${e.serie})`, e => e.id, 'Usar equipo existente…');

  configurarValidaciones('formNuevaOrden');

  document.getElementById('formNuevaOrden').addEventListener('submit', async (e) => {
    e.preventDefault();
    const clienteId = parseInt(document.getElementById('nuevaCliente').value);
    const marcaId = parseInt(document.getElementById('nuevaMarca').value);
    const modelo = document.getElementById('nuevaModelo').value.trim();
    const serie = document.getElementById('nuevaSerie').value.trim();
    const tipo = document.getElementById('nuevaTipo').value;
    const estadoRec = document.getElementById('nuevaEstadoRecepcion').value;
    const fallas = document.getElementById('nuevaFallas').value.trim();
    const notas = document.getElementById('nuevaNotasRecepcion').value.trim();
    try {
      const nuevaOrden = await apiRequest('ordenes','POST',{idCliente:clienteId,idMarca:marcaId,idEquipo:Number(document.getElementById('nuevaEquipo').value)||null,modelo,serie,tipoHerramienta:tipo,estadoRecepcion:estadoRec,fallasReportadas:fallas,notasRecepcion:notas});
      alert(`Orden ${nuevaOrden.numeroOrden} creada correctamente.`);
    } catch(error) { mostrarError(error); return; }
    location.href = 'inventario.html';
  });
}

document.addEventListener('DOMContentLoaded', () => {
  initNuevaOrden().catch(mostrarError);
});