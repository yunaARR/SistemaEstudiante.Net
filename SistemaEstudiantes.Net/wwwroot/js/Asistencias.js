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
            { "data": "id", "width": "14%" },
            { "data": "nombre", "width": "10%" },
            { "data": "apellido", "width": "15%" },
            {
                "data": "fechaIngreso",
                "width": "10%",
                "render": function (data) {
                    if (!data) return '';
                    return new Date(data).toLocaleDateString('es-DO');
                }
            },

            {
                "data": "id",
                "render": function (data) {
                    return `
                      <div class="text-center">
    <a onclick="Excuse('/Asistencias/Excuse/${data}')"
       class="btn btn-success btn-sm text-white mb-1" style="width:100px;">
        <i class="far fa-edit"></i> Excusa
    </a>

    <a onclick="Present('/Asistencias/Present/${data}')"
       class="btn btn-primary btn-sm text-white mb-1" style="width:100px;">
        <i class="far fa-check-circle"></i> Presente
    </a>

    <a onclick="Absent('/Asistencias/Absent/${data}')"
       class="btn btn-danger btn-sm text-white mb-1" style="width:100px;">
        <i class="far fa-times-circle"></i> Ausente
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




    function Excuse(id) {
        Swal.fire({
            title: "Agregar excusa",
            input: "textarea",
            inputPlaceholder: "Escribe aquí la excusa...",
            inputAttributes: {
                "aria-label": "Escribe la excusa aquí"
            },
            showCancelButton: true,
            confirmButtonText: "Guardar",
            cancelButtonText: "Cancelar",
            inputValidator: (value) => {
                if (!value) {
                    return "Debes escribir una excusa";
                }
            }
        }).then((result) => {
            if (result.isConfirmed) {

                $.ajax({
                    type: "POST",
                    url: "/Asistencias/Excuse",
                    data: {
                        id: id,
                        comentario: result.value
                    },
                    success: function (data) {
                        if (data.success) {
                            toastr.success(data.message);
                            dataTable.ajax.reload();
                        } else {
                            toastr.error(data.message);
                        }
                    },
                    error: function () {
                        toastr.error("Error al guardar la excusa.");
                    }
                });

            }
        });
    }