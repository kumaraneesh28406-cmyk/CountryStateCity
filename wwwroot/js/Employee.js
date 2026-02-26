$(document).ready(function () {
    loadEmployeeTable();
});

function loadEmployeeTable() {
    $('#tblData').DataTable({
        "ajax": {
            "url": "/Employee/GetAll",
            "type": "GET",
            "datatype": "json"
        },
        "columns": [
            { "data": "name", "width": "10%" },
            { "data": "address", "width": "10%" },
            { "data": "email", "width": "10%" },
            { "data": "phoneNumber", "width": "10%" },
            {
                "data": "gender",
                "render": function (data) {
                    return data == 1 ? "Male" : "Female";
                }
            },
            {
                "data": "issubscribe",
                "render": function (data) {
                    return data ? "Yes" : "No";
                }
            },
            { "data": "city.state.country.name" },
            { "data": "city.state.name" },
            { "data": "city.name" },
            {
                "data": "id",
                "render": function (data) {
                    return `
                        <div class="text-center">
                            <a href="/Employee/Upsert/${data}" class="btn btn-info btn-sm">
                                Edit
                            </a>
                            <a href="/Employee/Delete/${data}" class="btn btn-danger btn-sm ms-1">
                                Delete
                            </a>
                        </div>
                    `;
                }
            }
        ]
    });
}



function Delete(url) {
    swal({
        title: "Want to delete data??",
        text: "Delete Information!!!",
        icon: "warning",
        buttons: true,
        dangerModel: true
    }).then((willDelete) => {
        if (willDelete) {
            $.ajax({
                url: url,
                type: "DELETE",
                success: function (data) {
                    if (data.success) {
                        dataTable.ajax.reload();
                        toastr.success(data.message);
                    }
                    else {
                        toastr.error(data.message);
                    }
                }
            })
        }
    })
}