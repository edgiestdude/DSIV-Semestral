
/* ============================================================
   Reparación de Herramientas — Página: Login (JS)
   Archivo: login.js
   ============================================================ */

// Contraseña y correo únicos para acceder al sistema.
const LOGIN_PASSWORD = 'RherramientasDemoLogin2026';
const LOGIN_EMAIL = 'anyeline.arauz@utp.ac.pa';

// Valida el correo y la contraseña, y abre el inicio.
function initLogin() {
    const form = document.getElementById('formLogin');
    if (!form) return;

    form.addEventListener('submit', (e) => {
        e.preventDefault();

        const email = document.getElementById('loginEmail').value.trim();
        const password = document.getElementById('loginPassword').value;
        const message = document.getElementById('loginMessage');

        if (!email) {
            message.textContent = 'Escribe el correo.';
            return;
        }

        if (!password) {
            message.textContent = 'Escribe la contraseña.';
            return;
        }

        if (email.toLowerCase() === LOGIN_EMAIL.toLowerCase() && password === LOGIN_PASSWORD) {
            localStorage.setItem('rh_sesion', 'activa');
            location.href = 'inicio2.html';
        } else {
            message.textContent = 'Contraseña o correo incorrecto.';
        }
    });
}

// Muestra u oculta la contraseña.
function initTogglePassword() {
    const input = document.getElementById('loginPassword');
    const boton = document.getElementById('togglePassword');
    if (!input || !boton) return;

    boton.addEventListener('click', () => {
        const visible = input.type === 'text';
        input.type = visible ? 'password' : 'text';
        boton.classList.toggle('visible', !visible);
        const texto = visible ? 'Ver contraseña' : 'Ocultar contraseña';
        boton.setAttribute('aria-label', texto);
        boton.title = texto;
    });
}

// Registra el evento de acceso cuando carga el formulario.
document.addEventListener('DOMContentLoaded', () => {
    initLogin();
    initTogglePassword();
});
