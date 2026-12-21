$(document).ready(function () {

    // Search + pagination (function in site.js)
    initTable("#tblBodyDegree");

    // Open Create Degree modal (#btnNew)
    $("#btnNew").on("click", function (e) {
        e.preventDefault();
        $("#frmDegree")[0].reset();
        $("#Id").val(0);
        $(".modal-title").text("Add New Degree");
        $("#modalDegree").modal("show");
    });

    // AJAX SAVE / UPDATE (#btnSubmit)
    $("#btnSubmit").on("click", function (e) {
        e.preventDefault();
        saveData("/api/Degree/SaveChange", "#frmDegree");
    });

});

// FUNCTION EDIT DEGREE
function editDegree(id) {
    $.ajax({
        url: "/api/Degree/GetDegreeById/" + id,
        type: "GET",
        success: function (data) {
            if (data) {
                $("#Id").val(data.id);
                $("#EnglishName").val(data.englishName);
                $("#KhmerName").val(data.khmerName);
                $(".modal-title").text("Edit Degree");
                $("#modalDegree").modal("show");
            }
        },
        error: function () {
            alert("Error fetching degree details!");
        }
    });
}

// FUNCTION DELETE DEGREE
function deleteDegree(id) {
    deleteData("/api/Degree/Delete/" + id, "#frmDegree");
}
