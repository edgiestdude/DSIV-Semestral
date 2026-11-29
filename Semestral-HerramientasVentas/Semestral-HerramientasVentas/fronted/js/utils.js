/* ============================================================
   Reparación de Herramientas — Utilidades compartidas (JS)
   Archivo: utils.js
   ============================================================ */

/* ---------- Utilidades de almacenamiento ---------- */
function leerLocal(key) {
  return JSON.parse(localStorage.getItem(key) || '[]');
}
function guardarLocal(key, data) {
  localStorage.setItem(key, JSON.stringify(data));
  return data;
}
function registrarHistorial(tipo, referencia, descripcion) {
  const historial = leerLocal('rh_historial');
  historial.unshift({
    id: historial.length ? Math.max(...historial.map(r => r.id || 0)) + 1 : 1,
    tipo,
    referencia,
    descripcion,
    responsable: 'Administrador',
    fecha: new Date().toISOString()
  });
  guardarLocal('rh_historial', historial);
  return historial;
}

/* ---------- Utilidades de formato ---------- */
function fmtMoney(v) {
  const n = parseFloat(v) || 0;
  return new Intl.NumberFormat('es-CO', { style: 'currency', currency: 'COP' }).format(n);
}
function fmtFecha(v) {
  if (!v) return '-';
  return new Date(v).toLocaleDateString('es-CO');
}
function badgeClass(estado) {
  const map = {
    Pendiente: 'badge-pending',
    'En Diagnóstico': 'badge-diagnostico',
    'En Reparación': 'badge-reparacion',
    Listo: 'badge-listo',
    Entregado: 'badge-entregado',
    Cancelado: 'badge-cancelado'
  };
  return map[estado] || '';
}

/* ---------- Noticias (fácil de editar) ---------- */
const NOTICIAS = [
  {
    fecha: '27 Nov 2026',
    categoria: 'Actualización',
    titulo: 'Nuevo sistema de órdenes',
    resumen: 'Se ha implementado el registro de repuestos consumidos y cálculo automático de totales.'
  },
  {
    fecha: '25 Nov 2026',
    categoria: 'Inventario',
    titulo: 'Control de stock mínimo',
    resumen: 'Ahora se puede filtrar el inventario por marca y ver repuestos críticos.'
  },
  {
    fecha: '20 Nov 2026',
    categoria: 'Sistema',
    titulo: 'Nueva pestaña de historial',
    resumen: 'Consulta el registro completo de órdenes de trabajo con buscador integrado.'
  }
];

function renderNoticias() {
  const container = document.getElementById('newsGrid');
  if (!container) return;
  container.innerHTML = '';
  NOTICIAS.forEach(n => {
    const article = document.createElement('article');
    article.className = 'news-card';
    article.innerHTML = `
      <span class="news-meta">${n.fecha} · ${n.categoria}</span>
      <h3>${n.titulo}</h3>
      <p>${n.resumen}</p>
    `;
    container.appendChild(article);
  });
}

/* ---------- Selects genéricos ---------- */
function llenarSelect(idSelect, items, textoFn, valorFn, primero = 'Seleccione…') {
  const sel = document.getElementById(idSelect);
  if (!sel) return;
  sel.innerHTML = `<option value="">${primero}</option>`;
  items.forEach(it => {
    const op = document.createElement('option');
    op.value = valorFn ? valorFn(it) : it.id;
    op.textContent = textoFn(it);
    sel.appendChild(op);
  });
}

/* ---------- Validaciones simples ---------- */
function configurarValidaciones(formId) {
  const form = document.getElementById(formId);
  if (!form) return;
  form.querySelectorAll('[required]').forEach(campo => {
    campo.addEventListener('input', () => {
      if (campo.value.trim()) {
        campo.classList.remove('error');
        const err = document.getElementById('err-' + campo.id);
        if (err) err.style.display = 'none';
      }
    });
  });
  form.addEventListener('submit', (e) => {
    let valido = true;
    form.querySelectorAll('[required]').forEach(campo => {
      if (!campo.value.trim()) {
        campo.classList.add('error');
        const err = document.getElementById('err-' + campo.id);
        if (err) {
          err.textContent = 'Este campo es requerido';
          err.style.display = 'block';
        }
        valido = false;
      }
    });
    if (!valido) e.preventDefault();
  });
}

/* ============================================================
   SALIR
   ============================================================ */
window.salir = function() {
  localStorage.removeItem('rh_sesion');
  location.href = 'login.html';
};