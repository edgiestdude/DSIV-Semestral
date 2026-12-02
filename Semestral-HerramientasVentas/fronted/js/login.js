
/* ============================================================
   Reparación de Herramientas — Página: Login (JS)
   Archivo: login.js
   ============================================================ */

// Contraseña única para acceder al sistema.
const LOGIN_PASSWORD = 'RherramientasDemoLogin2026';

// Valida la contraseña y abre el inicio.
function initLogin() {
    const form = document.getElementById('formLogin');
    if (!form) return;

    form.addEventListener('submit', (e) => {
        e.preventDefault();

        const password = document.getElementById('loginPassword').value;
        const message = document.getElementById('loginMessage');

        if (!password) {
            message.textContent = 'Escribe la contraseña.';
            return;
        }

        if (password === LOGIN_PASSWORD) {
            localStorage.setItem('rh_sesion', 'activa');
            location.href = 'PaginaSesion.html';
        } else {
            message.textContent = 'Contraseña o correo incorrecto.';
        }
    });
}

// Registra el evento de acceso cuando carga el formulario.
document.addEventListener('DOMContentLoaded', () => {
    initLogin();
});
