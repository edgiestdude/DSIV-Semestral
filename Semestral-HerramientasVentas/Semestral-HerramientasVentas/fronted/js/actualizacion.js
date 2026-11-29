async function initActualizacion(){
 const ordenes=await apiRequest('ordenes');
 const el=id=>document.getElementById(id);
 llenarSelect('ordenSelect',ordenes,o=>`${o.numeroOrden} · ${o.cliente} · ${o.marca} ${o.modelo}`,o=>o.id);
 const cargar=async()=>{if(!el('ordenSelect').value)return;const o=await apiRequest('ordenes/'+el('ordenSelect').value);el('updDiagnostico').value=o.diagnostico;el('updTrabajos').value=o.trabajosRealizados;el('updManoObra').value=o.costoManoObra;el('updEstado').value=o.estado;total();};
 const total=()=>el('totalOrden').textContent=fmtMoney(el('updManoObra').value);
 el('ordenSelect').onchange=()=>cargar().catch(mostrarError);el('updManoObra').oninput=total;
 el('formActualizacion').onsubmit=async e=>{e.preventDefault();try{await apiRequest('ordenes/'+el('ordenSelect').value,'PUT',{diagnostico:el('updDiagnostico').value,trabajosRealizados:el('updTrabajos').value,costoManoObra:Number(el('updManoObra').value),estado:el('updEstado').value});location.href='index.html';}catch(error){mostrarError(error);}};
 const id=new URLSearchParams(location.search).get('orden');if(id){el('ordenSelect').value=id;await cargar();}
}
document.addEventListener('DOMContentLoaded',()=>initActualizacion().catch(mostrarError));
