var dataTable;

$(document).ready(function () {
    cargarDatatable();
});

function cargarDatatable() {
    dataTable = $('#tblCursos').DataTable({
        ajax: {
            url: "/Cursos/GetAll",
            
            type: "GET"
        },
        columns: [
            { data: "idGrado", width: "5%" },
            { data: "nombreGrado", width: "25%" },
            { data: "nivel", width: "15%" },
            { data: "idProfesorGuia", width: "20%" },
            
            {
                data: "idGrado",
                render: function (data) {
                    return `
                        <div class="d-flex justify-content-center gap-2">

                            <a href="/Cursos/Edit/${data}" 
                               class="btn btn-success btn-sm text-white">
                                <i class="far fa-edit"></i>Editar
                            </a>

                            <a href="/Cursos/Asistencias/${data}" 
                               class="btn btn-primary btn-sm text-white">
                                <i class="far fa-calendar-check"></i>Asistencias
                            </a>

                            <a onclick="Delete('/Cursos/Delete/${data}')" 
                               class="btn btn-danger btn-sm text-white">
                                <i class="far fa-trash-alt"></i>Borrar
                            </a>

                        </div>
                    `;
                },
                width: "20%"
            }
        ],
        language: {
            emptyTable: "No hay registros",
            info: "Mostrando _START_ a _END_ de _TOTAL_ entradas",
            infoEmpty: "Mostrando 0 a 0 de 0 entradas",
            infoFiltered: "(filtrado de _MAX_ entradas totales)",
            lengthMenu: "Mostrar _MENU_ entradas",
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
        width: "100%"
    });
}

function Delete(url) {
    Swal.fire({
        title: "¿Estás seguro?",
        text: "Este registro no se puede recuperar",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#d33",
        confirmButtonText: "Sí, borrar",
        cancelButtonText: "Cancelar"
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                type: "DELETE",
                url: url,
                success: function (data) {
                    if (data.success) {
                        toastr.success(data.message);
                        dataTable.ajax.reload();
                    } else {
                        toastr.error(data.message);
                    }
                },
                error: function () {
                    toastr.error("Error al eliminar el curso");
                }
            });
        }
    });
}
