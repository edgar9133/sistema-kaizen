function ActualizarOrdenes(urlIndex) {

    //Formatear fecha para creacion de orden
    function FormatearFecha(fechaStr) {
        const fecha = new Date(fechaStr);
        if (isNaN(fecha)) {
            return "";
        }
        if (fecha.getTime() === new Date("0001-01-01T00:00:00").getTime()) {
            return "";
        }
        return fecha.toISOString().split("T")[0]; 
    }

    //Formatear fecha para 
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

        return `${year}-${month}-${day} ${hours}:${minutes}`; 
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


        console.log("Entro");

        var json = await respuesta.json();

        console.log(json);


        const filas = json.map(orden => `
            <tr>
                <td>${orden.codigo}</td>
                <td>${orden.titulo}</td>
                 <td>${orden.observaciones}</td>
                <td>${FormatearFecha2(orden.fechaAlta)}</td>
                <td>${FormatearFecha(orden.fechaRequerida)}</td>
                <td>${orden.nivel3S}</td>
                <td>${orden.estatus}</td>
                <td>${orden.porcentaje.toFixed(1)}%</td>
                <td>
                    <a class="btn btn-danger" href="/OrdenUsuario/Eliminar?idOrden=${orden.idOrden}">Eliminar</a>
                </td>
                <td>
                    <a class="btn btn-primary" href="/OrdenUsuario/Editar?idOrden=${orden.idOrden}">Editar</a>
                </td>
            </tr>
        `);

        $("#IdFiltro").html(filas);
    })
}