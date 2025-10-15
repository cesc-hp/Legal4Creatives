var dtList = $('#NewsLetterDataTable').DataTable({
    pageLength: 10,
    responsive: true,
    processing: true,
    serverSide: true,
    orderCellsTop: true,
    autoWidth: false,
    ajax: {
        "url": "newsletter/GetList",
        "type": "POST"
    },
    columns: [
        {
            name: 'Email', data: 'email', orderable: true
        },
        {
            name: 'Status', data: 'status', orderable: true, render: function (data) {
                if (data === 1)
                    return 'Active';
                else
                    return 'Inactive';
            }
        },
        {
            name: 'Action', data: null, orderable: false, render: function (data) {
                var html = "N/A";
                return html;
            }
        }
    ],
    order: [[1, "asc"]]
});


$('.filter-submit').click(function () {
    $('.form-filter').each(function () {
        var columnName = $(this).attr('name');
        var column = dtList.column(columnName + ':name');

        var columnValue = $('.form-filter[name="' + columnName + '"]').val();
        if (column.search() !== columnValue) {
            column.search(columnValue);
        }
    });

    dtList.draw();
});



$('.filter-cancel').click(function () {
    dtList.columns().every(function () {
        var that = this;
        that.search('');
    });
    $('input.form-filter, select.form-filter').val('');
    dtList.draw();
});

$(".form-filter").keypress(function (event) {
    if (event.which === 13) {
        $('.filter-submit').trigger("click");
    }
});


// Export Data 
function exportdata() {
    var filter = dtList.ajax.params();
    filter.length = -1;
    $.ajax({
        url: "newsletter/GetList",
        type: "POST",
        async: false,
        data: { param: filter },
        dataType: 'json',
        success: function (data) {
            if (data && data.data) {
                var fileTitle = 'NewsLetter_Subscription_List';
                var itemsFormatted = [];
                var headers = {
                    no: "#",
                    email: "Email",
                    status: "Status"
                };
                for (var i = 0; i < data.data.length; i++) {
                    itemsFormatted.push({
                        no: (+i + 1),
                        email: data.data[i].email.replace(/,/g, ''),
                        status: bindStatus(data.data[i].status).replace(/,/g, ''),
                    })
                }
                exportCSVFile(headers, itemsFormatted, fileTitle);
            }
        },
        error: function (_, __, error) {
            swal("Exception!", error.message, "error");
        }
    });
}


