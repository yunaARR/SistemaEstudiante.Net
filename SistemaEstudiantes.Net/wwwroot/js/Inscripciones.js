var dataTable;

$(document).ready(function () {
    cargarDatatable();
});

function cargarDatatable() {
    dataTable = $('#tblInscripciones').DataTable({
        ajax: {
            url: "/Inscripciones/GetAll",
            type: "GET",
            dataType: "json",
            dataSrc: "data"
        },
        columns: [
            {
                data: "idInscripcion",
                width: "5%"
            },
            {
                data: "estudiante",
                width: "20%"
            },
            {
                data: "idGrado",
                width: "15%"
            },
            {
                data: "anoEscolar",
                width: "10%"
            },
            {
                data: "fechaInscripcion",
                width: "15%",
                render: function (data) {
                    if (!data) return '';
                    return new Date(data).toLocaleDateString('es-DO');
                }
            },
            {
                data: "estado",
                width: "10%",
                render: function (data) {
                    return data === true
                        ? `<span class="badge bg-success">Activo</span>`
                        : `<span class="badge bg-danger">Inactivo</span>`;
                }
            },
            {
                data: "idInscripcion",
                width: "15%",
                render: function (data) {
                    return `
                        <a href="/Inscripciones/Edit/${data}"
                           class="btn btn-success btn-sm text-white me-1">
                            <i class="far fa-edit"></i> Editar
                        </a>
                    `;
                }
            }
        ],
        language: {
            emptyTable: "No hay inscripciones registradas",
            info: "Mostrando _START_ a _END_ de _TOTAL_ registros",
            infoEmpty: "Mostrando 0 a 0 de 0 registros",
            lengthMenu: "Mostrar _MENU_ registros",
            loadingRecords: "Cargando...",
            processing: "Procesando...",
            search: "Buscar:",
            zeroRecords: "No se encontraron resultados",
            paginate: {
                first: "Primero",
                last: "Último",
                next: "Siguiente",
                previous: "Anterior"
            }
        },
        responsive: true,
        width: "100%"
    });
}
