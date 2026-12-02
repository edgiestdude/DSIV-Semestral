/* ============================================================
   Reparación de Herramientas — Utilidades compartidas (JS)
   Archivo: utils.js
   ============================================================ */

/* ---------- Utilidades de almacenamiento ---------- */
// Lee una lista guardada en localStorage.
function leerLocal(key) {
    return JSON.parse(localStorage.getItem(key) || '[]');
}
// Guarda una lista en localStorage y devuelve el mismo contenido.
function guardarLocal(key, data) {
    localStorage.setItem(key, JSON.stringify(data));
    return data;
}
// Añade una entrada a la actividad local del sistema.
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
// Formatea una cantidad como moneda colombiana.
function fmtMoney(v) {
    const n = parseFloat(v) || 0;
    return new Intl.NumberFormat('es-CO', { style: 'currency', currency: 'COP' }).format(n);
}
// Convierte una fecha en una fecha legible para el usuario.
function fmtFecha(v) {
    if (!v) return '-';
    return new Date(v).toLocaleDateString('es-CO');
}
// Relaciona el estado de una orden con su clase visual.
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

/* ---------- Noticias con enlaces a recursos oficiales de fabricantes ---------- */
const NOTICIAS = [
    {
        fecha: 'Guía de servicio',
        categoria: 'Reparación · Bosch Professional',
        titulo: 'Repara tu herramienta con el servicio técnico Bosch',
        resumen: 'Información oficial para solicitar reparación y repuestos para herramientas eléctricas.',
        fuente: 'Bosch Professional',
        url: 'https://www.bosch-professional.com/gb/en/service/after-sales-service/online-repair-service/'
    },
    {
        fecha: 'Guía de mantenimiento',
        categoria: 'Mantenimiento · DEWALT',
        titulo: 'Consulta el manual correcto para tu herramienta',
        resumen: 'Los manuales DEWALT incluyen instrucciones de uso, mantenimiento y solución de problemas.',
        fuente: 'DEWALT',
        url: 'https://www.dewalt.com/en-us/support/how-locate-your-product-manual'
    }
];

/* Renderiza dos noticias de fabricantes y enlaza cada fuente externa. */
function renderNoticias() {
    const container = document.getElementById('newsGrid');
    if (!container) return;
    container.innerHTML = '';
    NOTICIAS.forEach(n => {
        const article = document.createElement('article');
        article.className = 'news-card';
        const meta = document.createElement('span');
        meta.className = 'news-meta';
        meta.textContent = `${n.fecha} · ${n.categoria}`;
        const title = document.createElement('h3');
        title.textContent = n.titulo;
        const summary = document.createElement('p');
        summary.textContent = n.resumen;
        const link = document.createElement('a');
        link.className = 'news-link';
        link.href = n.url;
        link.target = '_blank';
        link.rel = 'noopener noreferrer';
        link.textContent = `Leer en ${n.fuente}`;
        article.append(meta, title, summary, link);
        container.appendChild(article);
    });
}

/* ---------- Selects genéricos ---------- */
// Llena un selector con opciones de una colección.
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
// Presenta errores requeridos y limpia el estado al corregir cada campo.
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

// Un nombre válido empieza con una letra y solo contiene letras, espacios, apóstrofes, puntos o guiones (sin números).
function nombreValido(v) {
    return /^\p{L}[\p{L}\s'.\-]+$/u.test((v || '').trim());
}
// Cantidad mínima de dígitos que debe tener un teléfono (más de 7).
const TELEFONO_MIN_DIGITOS = 8;
// Un teléfono válido solo usa números, espacios, +, guiones y paréntesis, y cumple el mínimo de dígitos.
function telefonoValido(v) {
    const t = (v || '').trim();
    if (!/^\+?[\d\s\-()]+$/.test(t)) return false;
    return t.replace(/\D/g, '').length >= TELEFONO_MIN_DIGITOS;
}

/* ============================================================
   SALIR
   ============================================================ */
// Cierra la sesión local y devuelve al formulario de ingreso.
window.salir = function () {
    localStorage.removeItem('rh_sesion');
    location.replace('/reparacion/html/Paginadeinicio.html');
};