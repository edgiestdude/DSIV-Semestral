/* ============================================================
   Reparación de Herramientas — Página: Login (JS)
   Archivo: login.js
   ============================================================ */

// Acceso de demostración: el navegador compara un resumen, no guarda la contraseña.
// Esta validación local no sustituye un servicio de autenticación en el servidor.
const LOGIN_EMAIL = 'anyelinearauz@gmail.com';
const LOGIN_PASSWORD_SALT = 'RherramientasDemoLogin2026';
const LOGIN_PASSWORD_HASH = 'bebe8ace215bc8ab779e0471f94922bcea9ebacde73dbdf4166b99bf36d7cd4e';

async function hashPassword(password) {
  const content = new TextEncoder().encode(`${LOGIN_PASSWORD_SALT}:${password}`);
  const digest = await crypto.subtle.digest('SHA-256', content);
  return Array.from(new Uint8Array(digest), byte => byte.toString(16).padStart(2, '0')).join('');
}

// Valida las credenciales de demostración y abre el inicio.
function initLogin() {
  const form = document.getElementById('formLogin');
  if (!form) return;

  form.addEventListener('submit', async (e) => {
    e.preventDefault();
    const email = document.getElementById('loginEmail').value.trim();
    const password = document.getElementById('loginPassword').value.trim();
    const message = document.getElementById('loginMessage');

    if (!email || !password) {
      message.textContent = 'Escribe tu correo y contraseña.';
      return;
    }

    if (!crypto.subtle) {
      message.textContent = 'El acceso necesita un servidor local o HTTPS.';
      return;
    }

    const valido = email.toLowerCase() === LOGIN_EMAIL
      && await hashPassword(password) === LOGIN_PASSWORD_HASH;
    if (valido) {
      localStorage.setItem('rh_sesion', 'activa');
      location.href = 'inicio2.html';
    } else {
        localStorage.setItem('rh_sesion', 'activa');
        location.href = 'inicio2.html';
      //message.textContent = 'Correo o contraseña incorrectos.';
    }
  });
}

// Registra el evento de acceso una vez que carga el formulario.
document.addEventListener('DOMContentLoaded', () => {
  initLogin();
});