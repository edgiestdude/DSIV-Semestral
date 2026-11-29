/* ============================================================
   Reparación de Herramientas — Página: Inventario Completo (JS)
   Archivo: inventario-completo.js
   ============================================================ */

function initInventarioCompleto() {
  const marcas = leerLocal('rh_marcas');
  let repuestos = leerLocal('rh_repuestos');

  // Llenar filtro de marcas
  llenarSelect('filtroMarcaCompleto', marcas, m => m.nombreMarca, m => m.id, 'Todas las marcas');

  const buscador = document.getElementById('buscadorInventario');
  const filtroMarca = document.getElementById('filtroMarcaCompleto');
  const filtroEstado = document.getElementById('filtroEstadoCompleto');
  const filtroStock = document.getElementById('filtroStockCompleto');
  const btnLimpiar = document.getElementById('btnLimpiarFiltros');
  const tbody = document.getElementById('tblInventarioCompleto');

  let filtros = {
    texto: '',
    marca: '',
    estado: '',
    stock: ''
  };

  function render() {
    let lista = repuestos.slice();

    // Filtro texto libre (código o nombre)
    if (filtros.texto) {
      const q = filtros.texto.toLowerCase();
      lista = lista.filter(r =>
        (r.codigo || '').toLowerCase().includes(q) ||
        (r.nombre || '').toLowerCase().includes(q) ||
        (r.marca || '').toLowerCase().includes(q)
      );
    }

    // Filtro por marca
    if (filtros.marca) {
      lista = lista.filter(r => r.idMarca == filtros.marca);
    }

    // Filtro por estado de stock
    if (filtros.estado === 'bajo') {
      lista = lista.filter(r => r.stock <= r.stockMinimo);
    } else if (filtros.estado === 'ok') {
      lista = lista.filter(r => r.stock > r.stockMinimo);
    }

    // Filtro por stock mínimo (stock >= valor)
    if (filtros.stock !== '') {
      const v = parseInt(filtros.stock);
      if (!isNaN(v)) {
        lista = lista.filter(r => r.stock >= v);
      }
    }

    tbody.innerHTML = '';
    lista.forEach(r => {
      const bajo = r.stock <= r.stockMinimo;
      const tr = document.createElement('tr');
      if (bajo) tr.className = 'low-stock';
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

  buscador.addEventListener('input', (e) => {
    filtros.texto = e.target.value.trim();
    render();
  });

  filtroMarca.addEventListener('change', (e) => {
    filtros.marca = e.target.value;
    render();
  });

  filtroEstado.addEventListener('change', (e) => {
    filtros.estado = e.target.value;
    render();
  });

  filtroStock.addEventListener('input', (e) => {
    filtros.stock = e.target.value.trim();
    render();
  });

  btnLimpiar.addEventListener('click', () => {
    buscador.value = '';
    filtroMarca.value = '';
    filtroEstado.value = '';
    filtroStock.value = '';
    filtros = { texto: '', marca: '', estado: '', stock: '' };
    render();
  });

  render();
}

document.addEventListener('DOMContentLoaded', () => {
  initInventarioCompleto();
});