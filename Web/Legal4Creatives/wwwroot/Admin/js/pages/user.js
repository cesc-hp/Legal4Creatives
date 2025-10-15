
var dtList = $('#userTable').DataTable({
    pageLength: 10,
    responsive: true,
    processing: true,
    serverSide: true,
    orderCellsTop: true,
    autoWidth: false,
    ajax: {
        "url": "user/GetList",
        "type": "POST",
    },
    columns: [
        {
            data: "id",
            render: function (data, type, row, meta) {
                return meta.row + meta.settings._iDisplayStart + 1;
            }, orderable: false
        },
        {
            name: 'FirstName', data: 'firstName', orderable: true
        },
        {
            name: 'LastName', data: 'lastName', orderable: true
        },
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
                var html = "<a href='user/edit/" + data.id + "'><i class='fa fa-edit fa-lg pl-2'></i></a>&nbsp;";
                    return "<div class='text-center'>" + html + "</div>";
            }
        }
    ],
    order: [[0, "asc"]]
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
        text: "You will not be able to recover this User!",
        type: "warning",
        showCancelButton: true,
        confirmButtonColor: "#DD6B55",
        confirmButtonText: "Yes, delete it!",
        closeOnConfirm: true
    }, function (isConfirm) {
        if (isConfirm) {
            deleteUser(id);
        } else {
            swal("Cancelled", "FAQ is safe :)", "error");
        }
    });
});
//This method is use to delete the blog with given id parameter
function deleteUser(id) {
    $.ajax({
        url: "user/Delete",
        type: "POST",
        async: false,
        data: { id: id },
        dataType: 'json',
        success: function (data) {
            if (data.status) {
                swal("Deleted!", "Record has been deleted.", "success");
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


