function ActualizarOrdenes(urlIndex) {

    function FormatearFecha(fechaStr) {
        const fecha = new Date(fechaStr);
        if (isNaN(fecha)) {
            return "";
        }
        if (fecha.getTime() === new Date("0001-01-01T00:00:00").getTime()) {
            return "";
        }
        return fecha.toISOString().split("T")[0]; // yyyy-MM-dd
    }

    function FormatearFecha2(fechaStr) {
        const fecha = new Date(fechaStr);
        if (isNaN(fecha)) {
            return "";
        }

        const year = fecha.getFullYear();
        const month = String(fecha.getMonth() + 1).padStart(2, "0");
        const day = String(fecha.getDate()).padStart(2, "0");
        const hours = String(fecha.getHours()).padStart(2, "0");
        const minutes = String(fecha.getMinutes()).padStart(2, "0");

        return `${year}-${month}-${day} ${hours}:${minutes}`; // yyyy-MM-dd HH:mm
    }

    $("#Filtro_EstatusNivel").change(async function () {
        const valorSeleccionado = $(this).val();
        const respuesta = await fetch(urlIndex, {
            method: 'POST',
            body: JSON.stringify({
                Filtro: {
                    EstatusNivel: valorSeleccionado
                },
                
                Ordenes: []
            }),
            headers: {
                'Content-Type': 'application/json'
            }
        });


        
        var json = await respuesta.json();

        const filas = json.map(orden => `
            <tr>
                <td>${orden.codigo}</td>
                <td>${orden.titulo}</td>
                <td>${FormatearFecha2(orden.fechaAlta)}</td>
                <td>${orden.nivel3}</td>
                <td>${orden.usuario}</td>
                <td>${orden.horasHombre}</td>
                <td>${orden.horasTrabajadas}</td>
                <td>${orden.responsable ?? ""}</td>
                <td>${FormatearFecha(orden.fechaEstimaEntrega)}</td>
                <td>${orden.estatus}</td>
                <td>
                    <a class="btn btn-primary" href="/OrdenResponsable/Editar?idOrden=${orden.idOrden}&idusuario=${orden.idUsuario}">Revisar</a>
                </td>
                ${[2, 4, 5, 6].includes(orden.estatusNivel) ? `
                    <td>
                        <a class="btn btn-success"
                           href="/OrdenAdmin/Asignar?idOrden=${orden.idOrden}&codigo=${orden.codigo}">
                           Asignar
                        </a>
                    </td>
                ` : ''}
            </tr>
        `);

        $("#IdFiltro").html(filas);
    })

}