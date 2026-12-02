/* Inventario completo: consulta de existencias, sin administración ni ventas. */
async function initInventarioCompleto() {
  const herramientas = await apiRequest('inventario-herramientas');

  const filtroMarca = document.getElementById('filtroMarcaCompleto');
  const filtroTipo = document.getElementById('filtroTipoCompleto');
  const buscador = document.getElementById('buscadorInventario');
  const filtroPrecio = document.getElementById('filtroStockCompleto');
  const tbody = document.getElementById('tblInventarioCompleto');

  [...new Set(herramientas.map(h => h.marca))].sort().forEach(m => filtroMarca.add(new Option(m, m)));
  [...new Set(herramientas.map(h => h.tipo))].sort().forEach(t => filtroTipo.add(new Option(t, t)));

  function render() {
    const q = buscador.value.trim().toLowerCase();
    const marca = filtroMarca.value;
    const tipo = filtroTipo.value;
    const max = filtroPrecio.value === '' ? null : Number(filtroPrecio.value);

    tbody.replaceChildren();

    herramientas
      .filter(h =>
        (!q || `${h.nombre} ${h.marca} ${h.tipo}`.toLowerCase().includes(q)) &&
        (!marca || h.marca === marca) &&
        (!tipo || h.tipo === tipo) &&
        (max === null || h.precio <= max)
      )
      .forEach(h => fila(tbody, [
        h.nombre,
        h.marca,
        h.tipo,
        fmtMoney(h.precio),
        h.cantidadDisponible,
        h.cantidadVendida
      ]));
  }

  [buscador, filtroMarca, filtroTipo, filtroPrecio].forEach(el => el.addEventListener('input', render));

  document.getElementById('btnLimpiarFiltros').addEventListener('click', () => {
    buscador.value = '';
    filtroMarca.value = '';
    filtroTipo.value = '';
    filtroPrecio.value = '';
    render();
  });

  render();
}

document.addEventListener('DOMContentLoaded', () => initInventarioCompleto().catch(mostrarError));