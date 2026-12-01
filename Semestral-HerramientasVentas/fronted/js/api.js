// Envía solicitudes HTTP a los controladores del mismo servidor.
async function apiRequest(path, method = 'GET', body) {
    const opciones = { method: method };

    // POST y PUT pueden enviar datos en formato JSON.
    if (body !== undefined) {
        opciones.headers = { 'Content-Type': 'application/json' };
        opciones.body = JSON.stringify(body);
    }

    const response = await fetch('/api/' + path, opciones);
    const data = await response.json().catch(() => null);

    // El middleware y las validaciones de ASP.NET usan formatos distintos.
    if (!response.ok) {
        let mensaje = data?.error;
        if (!mensaje && data?.errors) {
            mensaje = Object.values(data.errors).flat().join(' ');
        }
        throw new Error(mensaje || `HTTP ${response.status}`);
    }

    return data;
}

// Muestra al usuario un error recibido de la API o de la conexión.
function mostrarError(error) {
    alert(error.message || 'Error de conexión');
}

// Inserta una fila y usa textContent para no interpretar datos como HTML.
function fila(tbody, values) {
    const tr = tbody.insertRow();
    for (const value of values) {
        const td = tr.insertCell();
        td.textContent = value ?? '-';
    }
    return tr;
}
