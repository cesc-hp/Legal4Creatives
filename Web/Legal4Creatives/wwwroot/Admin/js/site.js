function fnActiveMenuLink(q) {
    //treeview is - expanded
    $(q).parent().parent().addClass("is-expanded");
    $(q).find("a").addClass('active');
}


//AlertMessage
$("#successAlert").fadeTo(15000, 500).slideUp(500, function () {
    $("#successAlert").slideUp(1000);
});

//Space trim
$('input:not(input[type="file"]):not(input[type="password"])').change(function () {
    $(this).val($.trim($(this).val()));
    if ($(this).validate) {
        $(this).validate();
        $(this).valid();
    }
});
$('textarea').change(function () {
    $(this).val($.trim($(this).val()));
    if ($(this).validate) {
        $(this).validate();
        $(this).valid();
    }
});

//Remove scripting tag
function htmlEscape(str) {
    return str
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;');
}
function htmldeEscape(str) {
    return str
        .replace(/&lt;/g, '<')
        .replace(/&gt;/g, '>');
}

$(() => {
    $('input:not(input[type="file"]):not(input[type="password"])').each(function () {
        $(this).val(htmldeEscape($(this).val()));
    });
});

$("form").on("submit", function () {
    if ($(this).validate) {
        $(this).validate();
        if ($(this).valid()) {
            $('input:not(input[type="file"]):not(input[type="password"])').each(function () {
                $(this).val(htmlEscape($(this).val()));
            });
        }
    }
});


window.onload = function () {
    setTimeout(function () {
        var pageloader = document.getElementById('pageloader');
        pageloader.style.display = "none";
    }, 1000); //Delay just used for example and must be set to 0.
};

$("#sidemenu").click(function () {
    var result = localStorage.getItem('isopen');
    if (result == null)
        result = localStorage.setItem('isopen', false);
    if (result=="false")
        result = localStorage.setItem('isopen', true);
    else {
        result = localStorage.setItem('isopen', false);
    }
    window.location.reload();
});


function bindStatus(data) {
    if (data === 1)
        return 'Active';
    else if (data === 3)
        return 'Pending';
    else if (data === 4)
        return 'Deleted';
    else
        return 'InActive';
}

function bindSubscriptionStatus(data) {
    if (data === 1)
        return 'Active';
    else if (data === 3)
        return 'Pending';
    else if (data === 4)
        return 'Deleted';
    else if (data === 5)
        return 'Cancelled';
    else
        return 'InActive';
}