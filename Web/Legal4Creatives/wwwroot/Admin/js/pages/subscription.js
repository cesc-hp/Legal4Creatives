var dtList = $('#SubscriptionDataTable').DataTable({
    pageLength: 10,
    responsive: true,
    processing: true,
    serverSide: true,
    orderCellsTop: true,
    autoWidth: false,
    ajax: {
        "url": "subscription/GetList",
        "type": "POST"
    },
    columns: [
        {
            data: "id",
            render: function (data, type, row, meta) {
                return meta.row + meta.settings._iDisplayStart + 1;
            }, orderable: false
        },
        { name: 'SubscriptionName', data: 'subscriptionName', orderable: true },
        { name: 'RecurringInterval', data: 'recurringInterval', orderable: true },
        { name: 'Amount', data: 'amount', orderable: true },
        { name: 'Currency', data: 'currency', orderable: true },
        {
            name: 'Status', data: 'status', orderable: true, render: function (data) {
                return bindStatus(+data);
            }
        },
        {
            name: 'Action', data: null, orderable: false, render: function (data) {
                var html = "<a href='subscription/edit/" + data.id + "'><i class='fa fa-edit fa-lg pl-2'></i></a>";
                return "<div class='text-center'>" + html + "</div>";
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
