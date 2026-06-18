function iniciarNivel2(urlObtenerNivel2) {
    $("#IdNivel1").change(async function () {

        const valorSeleccionado = $(this).val();        
        const respuesta = await fetch(urlObtenerNivel2, {
            method: 'POST',
            body: JSON.stringify(valorSeleccionado) ,
            headers: {
                'Content-Type': 'application/json'
            }
        });
        const json = await respuesta.json();
        //console.log("Respuesta=" + json);
        const opciones = json.map(nivel2 => `<option value="${nivel2.value}">${nivel2.text}</option>`);
        $("#IdNivel2").html(opciones);
    })
}

function iniciarNivel3(urlObtenerNivel3) {
    $("#IdNivel2").change(async function () {

        const valorSeleccionado = $(this).val();
        console.log("Valor:" + valorSeleccionado);
        const respuesta = await fetch(urlObtenerNivel3, {
            method: 'POST',
            body: JSON.stringify(valorSeleccionado),
            headers: {
                'Content-Type': 'application/json'
            }
        });
        const json = await respuesta.json();
        console.log(json);
        const opciones = json.map(nivel3 => `<option value=${nivel3.value}>${nivel3.text}</option>`);
        $("#IdNivel3").html(opciones);
    })
}

function ObtenerUsuario(urlBuscarUsuario) {
    $("#UserName").change(async function () {
        const valorSeleccionado = $(this).val();
        const respuesta = await fetch(urlBuscarUsuario, {
            method: 'POST',
            body: JSON.stringify(valorSeleccionado),
            headers: {
                'Content-Type': 'application/json'
            }
        });

        const datos = await respuesta.json();
        $("#IdDepartamento").html('<option value="">Seleccionar</option>');
        $("#IdUsuario").val("");

        if (datos != null) {
            $("#IdUsuario").val(datos.id);

            const opciones = datos.departamentos.map(dept =>
                `<option value="${dept.id}">${dept.nombre}</option>`
            );

            $("#IdDepartamento").html(opciones);

        }

    })
}
