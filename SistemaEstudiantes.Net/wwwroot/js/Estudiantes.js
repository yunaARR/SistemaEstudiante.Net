var dataTable;

$(document).ready(function () {
    cargarDatatable();
});

function cargarDatatable() {
    dataTable = $('#tblEstudiantes').DataTable({
        "ajax": {
            "url": "/Estudiantes/GetAll",
            "type": "GET",
            "datatype": "json",
            "dataSrc": "data" // 🔥 IMPORTANTE
        },
        "columns": [
            { "data": "id", "width": "5%" },
            { "data": "nombre", "width": "10%" },
            { "data": "apellido", "width": "10%" },
            { "data": "telefono", "width": "10%" },
            { "data": "direccion", "width": "15%" },
            {
                "data": "fechaIngreso",
                "width": "10%",
                "render": function (data) {
                    if (!data) return '';
                    return new Date(data).toLocaleDateString('es-DO');
                }
            },
            {
                "data": "estado",
                "width": "10%",
                "render": function (data) {
                    return data
                        ? `<span class="badge bg-success">Activo</span>`
                        : `<span class="badge bg-danger">Inactivo</span>`;
                }
            },
            {
                "data": "id",
                "render": function (data) {
                    return `
                        <div class="text-center">
                            <a href="/Estudiantes/Edit/${data}"
                               class="btn btn-success btn-sm text-white" style="width:100px;">
                                <i class="far fa-edit"></i> Editar
                            </a>
                            &nbsp;
                            <a onclick="Delete('/Estudiantes/Delete/${data}')"
                               class="btn btn-danger btn-sm text-white" style="width:100px;">
                                <i class="far fa-trash-alt"></i> Borrar
                            </a>
                        </div>
                    `;
                },
                "width": "30%"
            }
        ],
        "language": {
            "emptyTable": "No hay registros",
            "info": "Mostrando _START_ a _END_ de _TOTAL_ Entradas",
            "infoEmpty": "Mostrando 0 a 0 de 0 Entradas",
            "infoFiltered": "(Filtrado de _MAX_ total entradas)",
            "lengthMenu": "Mostrar _MENU_ Entradas",
            "loadingRecords": "Cargando...",
            "processing": "Procesando...",
            "search": "Buscar:",
            "zeroRecords": "Sin resultados encontrados",
            "paginate": {
                "first": "Primero",
                "last": "Último",
                "next": "Siguiente",
                "previous": "Anterior"
            }
        },
        "width": "100%"
    });
}

function Delete(id) {
    Swal.fire({
        title: "¿Estás seguro de borrar?",
        text: "Este contenido no se puede recuperar!",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#DD6B55",
        confirmButtonText: "Sí, borrar!",
        cancelButtonText: "Cancelar"
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                type: 'DELETE',
                url: id,
                success: function (data) {
                    if (data.success) {
                        toastr.success(data.message);
                        dataTable.ajax.reload();
                    } else {
                        toastr.error(data.message);
                    }
                },
                error: function () {
                    toastr.error("Error al eliminar el estudiante.");
                }
            });
        }
    });
}
