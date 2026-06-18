function ActualizarPlan(urlIndex) {

    $('#SelectedWeek').change(async function () {

        const semana = $('#SelectedWeek').val();       
        const respuesta = await fetch(urlIndex, {
            method: 'POST',
            body: JSON.stringify(semana),
            headers: {
                'Content-Type': 'application/json'
            }
        });
        const datos = await respuesta.json();

        const diasIds = ["lun", "mar", "mie", "jue", "vie", "sab", "dom"];
        const empleado = datos.empleados[0]; 
        empleado.horasDias.forEach((diaTrabajo, i) => {
            const id = diasIds[i];
            const day = new Date(diaTrabajo.fecha).getDate(); //
            if (!isNaN(day)) {
                document.getElementById(id).textContent = `${diasIds[i]}-${day}`;
            }
        });

        const empleados = datos.empleados;
        const filas = empleados.map((empleado, i) => {
            let tds = `
        
           
            <input type="hidden" name="Empleados[${i}].IdUser" value="${empleado.idUser}" />
        
        <td>
            ${empleado.userName}
            <input type="hidden" name="Empleados[${i}].UserName" value="${empleado.userName}" />
        </td>
         `;
            for (let d = 0; d < 7; d++) {

                const dia = empleado.horasDias[d];
                tds += `
            <td>
                <input type="hidden" name="Empleados[${i}].HorasDias[${d}].Fecha" value="${dia.fecha}" />
                <input type="number" class="form-control" name="Empleados[${i}].HorasDias[${d}].Horas" value="${dia.horas}" />
            </td>
        `;
            }

            return `<tr>${tds}</tr>`;
        });

        document.querySelector('#tab').innerHTML = filas.join('');
       
;    })
}

function ObtenerSemanas(urlSemanas) {
    $('#SelectedYear, #SelectedMonth').change(async function () {

        const aa = $('#SelectedYear').val();
        const mes = $('#SelectedMonth').val();

        const respuesta = await fetch(urlSemanas, {
            method: 'POST',
            body: JSON.stringify({
                "SelectedYear": aa,
                "SelectedMonth": mes
            }),
            headers: {
                'Content-Type': 'application/json'
            }
        });
        const json = await respuesta.json();
  
        const opciones = json.map(semana => `<option value=${semana.value}>${semana.text}</option>`);
        $('#SelectedWeek').html(opciones);
        $('#SelectedWeek').trigger('change');
    });

}