// Solicita el historial existente y prepara la búsqueda de registros.
async function initHistorial() {
  const registros = await apiRequest('historial');
  const tbody = document.getElementById('tblHistorial');
  const buscador = document.getElementById('buscadorHistorial');

  // Filtra por texto y muestra primero los eventos más recientes.
  function render() {
    tbody.textContent = '';
    const consulta = buscador.value.trim().toLowerCase();
    registros
      .filter(registro => `${registro.tipo} ${registro.referencia} ${registro.descripcion} ${registro.responsable}`
        .toLowerCase().includes(consulta))
      .sort((a, b) => new Date(b.fecha) - new Date(a.fecha))
      .forEach(registro => fila(tbody, [
        registro.tipo,
        registro.referencia,
        registro.descripcion,
        registro.responsable,
        fmtFecha(registro.fecha)
      ]));
  }

  // Actualiza los resultados en cada cambio del campo de búsqueda.
  buscador.oninput = render;
  render();
}

// Inicia la consulta al terminar de cargar el documento.
document.addEventListener('DOMContentLoaded', () => initHistorial().catch(mostrarError));
