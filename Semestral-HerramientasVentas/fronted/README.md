# Frontend de Rherramientas

El frontend principal está en `html/`, los estilos compartidos en `css/` y los scripts en `js/`.
Todas las vistas comparten una cabecera, un menú simple y el botón superior «Salir».
El diseño está pensado para computadoras y usa una sola tipografía en toda la interfaz.
`Paginadeinicio.html` es Home,
`sobre-nosotros.html` presenta la organización y `login.html` contiene el acceso.
El catálogo del proyecto se encuentra en `wwwroot/Oldcatalogo/index.html` y usa
`wwwroot/Oldcatalogo/catalogo.css`; conserva los endpoints `/api/herramientas`.

Las páginas existentes conservan sus formularios, identificadores y llamadas a la API:

- `inventario.html`: órdenes, clientes, máquinas y alquileres.
- `inventario-completo.html`: consulta de repuestos.
- `historial.html`: consulta de actividad.
- `nueva-orden.html` y `actualizacion.html`: creación y actualización de órdenes.
- `wwwroot/Oldcatalogo/index.html`: catálogo con consultas y administración de herramientas.

Home es la portada pública anterior al Login: incluye información de Rherramientas, acceso
al sistema, dos noticias de Bosch y DEWALT y una sección de video. El resumen de órdenes se
muestra solo con una sesión local activa. La página Sobre Nosotros incluye tarjetas de
integrantes con campos pendientes para completar con los datos reales del grupo y las rutas
sugeridas para sus fotografías.

Para iniciar el sitio, ejecuta el proyecto ASP.NET desde Visual Studio o con `dotnet run`.
El frontend se publica bajo `/reparacion`; las llamadas existentes usan `/api/` en el mismo servidor.
El enlace Catálogo abre `/Oldcatalogo/index.html`.

El acceso de Anyeline es una demostración validada en el navegador; no es autenticación
segura para producción porque el frontend no puede proteger credenciales. Para un uso real,
la verificación debe realizarse en un servicio del backend.
