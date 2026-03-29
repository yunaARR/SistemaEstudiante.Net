var dataTable;

$(document).ready(function () {

    dataTable = $('#tblRepresentante').DataTable({

        ajax: {
            url: "/Representantes/GetAll",
            type: "GET",
            datatype: "json",
            dataSrc: "data"
        },

        columns: [
            { data: "idRepresentante", width: "5%" },
            { data: "nombre", width: "15%" },
           
            { data: "cedula", width: "15%" },
            { data: "telefono", width: "15%" },
            { data: "email", width: "20%" },
            { data: "estado", width: "20%" },
            { data: "idEstudiante", width: "20%" },

            {
                data: "idRepresentante",
                render: function (data) {

                    return `
                         <div class="d-flex justify-content-center gap-2">

                <!-- BOTÓN DETALLE -->
                <a href="/Representantes/Detalles/${data}"
                   class="btn btn-info btn-sm shadow-sm text-white"
                   title="Ver Detalles">
                   <i class="fa-solid fa-eye"></i>
                </a>

                <!-- BOTÓN ELIMINAR -->
                <button onclick="Delete(${data})"
                   class="btn btn-danger btn-sm shadow-sm"
                   title="Eliminar">
                   <i class="fa-solid fa-trash"></i>
                </button>

            </div>
                    `;
                },
                width: "15%"
            }
        ]

    });

});

function Delete(id) {

    Swal.fire({
        title: "¿Estás seguro?",
        text: "Este representante será eliminado",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#d33",
        confirmButtonText: "Sí, eliminar",
        cancelButtonText: "Cancelar"
    })
        .then((result) => {

            if (result.isConfirmed) {

                $.ajax({

                    type: "DELETE",
                    url: "/Representantes/Delete/" + id,

                    success: function (response) {

                        if (response.success) {

                            toastr.success(response.message);
                            dataTable.ajax.reload();

                        }
                        else {

                            toastr.error(response.message);

                        }

                    }

                });

            }

        });

}