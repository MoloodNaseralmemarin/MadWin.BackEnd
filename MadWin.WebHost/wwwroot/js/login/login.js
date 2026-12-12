$(document).ready(function () {



    var errorMessage = $('#toastrError').val();
    if (errorMessage) {
        toastr.error(errorMessage);
    }
});