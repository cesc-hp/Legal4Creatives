var dtList = $('#FaqDataTable').DataTable({
    pageLength: 10,
    responsive: true,
    processing: true,
    serverSide: true,
    orderCellsTop: true,
    autoWidth: false,
    ajax: {
        "url": "faq/GetList",
        "type": "POST"
    },
    columns: [
        {
            data: "id",
            render: function (data, type, row, meta) {
                return meta.row + meta.settings._iDisplayStart + 1;
            }, orderable: false
        },
        {
            name: 'Question', data: 'question', orderable: true
        },
        {
            name: 'DisplayOrder', data: 'displayOrder', orderable: true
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
                var html = "<a href='faq/edit/" + data.id + "'><i class='fa fa-edit fa-lg pl-2'></i></a>&nbsp; | &nbsp;" +
                    "<a href='#' class='btnDelete' id=" + data.id + "><i class='fa fa-trash fa-lg'></i></a>";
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


//Generate the confirmation pop-up for user confirmations
$(document).on('click', 'a.btnDelete', function () {
    var id = $(this).attr('id');
    swal({
        title: "Are you sure?",
        text: "You will not be able to recover this FAQ!",
        type: "warning",
        showCancelButton: true,
        confirmButtonColor: "#DD6B55",
        confirmButtonText: "Yes, delete it!",
        closeOnConfirm: true,
    }, function (isConfirm) {
        if (isConfirm) {
            $(".confirm").attr('disabled', 'disabled'); 
            deleteFaq(id);
        } else {
            swal("Cancelled", "FAQ is safe :)", "error");
        }
    }).done;
});
//This method is use to delete the blog with given id parameter
function deleteFaq(id) {
    $.ajax({
        url: "faq/Delete",
        type: "POST",
        async: false,
        data: { id: id },
        dataType: 'json',
        success: function (data) {
            if (data.status) {
                location.reload();
            } else {
                swal("Exception!", data.Message, "error");
            }
        },
        error: function (_, __, error) {
            swal("Exception!", error.message, "error");
        }
    });
}