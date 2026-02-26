$(document).ready(function () {
    loadDataTable();
});

function loadDataTable() {
    $('#tblData').DataTable({
        ajax: {
            url: '/Country/GetAll',
            type: 'GET',
            dataSrc: 'data' // 👈 make it explicit
        },
        columns: [
            { data: 'name' }
        ]
    });
}



// Load countries for dropdown
//$.get("/Country/GetAll", function (Data) {
//    $("#ddlCountry").append('<option value="">Select Country</option>');
//    $.each(Data, function (i, v) {
//        $("#ddlCountry").append(`<option value="${v.id}">${v.name}</option>`);
//    });
//});
//});
