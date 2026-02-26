$(document).ready(function () {
    loadDataTable();
});

function loadDataTable() {
    $('#tblData').DataTable({
        destroy: true,
        ajax: {
            url: "/State/GetAll",
            type: "GET",
            dataSrc: "data"
        },
        columns: [
            { data: "name", width: "60%" },
            { data: "country", width: "40%" }
        ]
    });
}

