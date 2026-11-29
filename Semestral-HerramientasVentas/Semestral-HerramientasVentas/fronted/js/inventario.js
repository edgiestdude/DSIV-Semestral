async function initInventario(){
 const [clientes,maquinas,alquileres,ordenes]=await Promise.all(['clientes','maquinas','alquileres','ordenes'].map(x=>apiRequest(x)));
 const el=id=>document.getElementById(id);const q=id=>el(id).value.trim().toLowerCase();const match=(v,id)=>v.toLowerCase().includes(q(id));
 function render(){
 ['tblClientesInventario','tblMaquinas','tblAlquileres','tblOrdenes'].forEach(id=>el(id).textContent='');
 clientes.filter(c=>match(`${c.nombre} ${c.telefono} ${c.email}`,'filtroCliente')).forEach(c=>fila(el('tblClientesInventario'),[c.nombre,c.telefono,c.email,c.direccion,fmtFecha(c.fechaRegistro)]));
 maquinas.filter(m=>match(`${m.codigo} ${m.nombre} ${m.marca} ${m.modelo}`,'filtroMaquina')&&(!el('filtroEstadoMaquina').value||m.estado===el('filtroEstadoMaquina').value)).forEach(m=>fila(el('tblMaquinas'),[m.codigo,m.nombre,m.marca,m.modelo,m.estado,fmtMoney(m.precioDia)]));
 alquileres.filter(a=>match(`${a.codigo} ${a.cliente} ${a.maquina}`,'filtroAlquiler')&&(!el('filtroEstadoAlquiler').value||a.estado===el('filtroEstadoAlquiler').value)).forEach(a=>fila(el('tblAlquileres'),[a.codigo,a.cliente,a.maquina,fmtFecha(a.fechaInicio),fmtFecha(a.fechaDevolucion),a.estado,fmtMoney(a.total)]));
 ordenes.forEach(o=>{const tr=fila(el('tblOrdenes'),[o.numeroOrden,o.cliente,o.estado,fmtMoney(o.total)]);const a=document.createElement('a');a.textContent='Actualizar';a.href='actualizacion.html?orden='+encodeURIComponent(o.id);tr.insertCell().append(a);});
 }
 ['filtroCliente','filtroMaquina','filtroEstadoMaquina','filtroAlquiler','filtroEstadoAlquiler'].forEach(id=>el(id).addEventListener('input',render));render();
}
document.addEventListener('DOMContentLoaded',()=>initInventario().catch(mostrarError));
