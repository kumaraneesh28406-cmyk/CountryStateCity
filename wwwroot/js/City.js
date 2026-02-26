$(document).ready(function () {
    loadDataTable();
});

function loadDataTable() {
    $('#tblData').DataTable({
        ajax: {
            url: '/City/GetAll',
            type: 'GET',
            dataSrc: 'data'
        },
        columns: [
            { data: "name", width: "40%" },
            { data: "state.name", width: "30%" },
            { data: "state.country.name", width: "30%" }
        ]
    });
}

