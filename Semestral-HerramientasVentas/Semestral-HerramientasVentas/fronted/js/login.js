/* ============================================================
   Reparación de Herramientas — Página: Login (JS)
   Archivo: login.js
   ============================================================ */

function initLogin() {
  const form = document.getElementById('formLogin');
  if (!form) return;

  form.addEventListener('submit', (e) => {
    e.preventDefault();
    const email = document.getElementById('loginEmail').value.trim();
    const password = document.getElementById('loginPassword').value.trim();

    if (!email || !password) return;

    const usuarios = leerLocal('rh_usuarios');
    const valido = usuarios.some(u => u.email === email && u.passwordHash !== '');
    if (valido) {
      localStorage.setItem('rh_sesion', 'activa');
      location.href = 'index.html';
    } else {
      alert('Credenciales incorrectas');
    }
  });
}

document.addEventListener('DOMContentLoaded', () => {
  initLogin();
});