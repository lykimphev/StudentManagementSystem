$(document).ready(function () {

    // Search + pagination (function in site.js)
    initTable("#tblBodyTeacher");

    // Open Create Teacher modal (#btnNew)
    $("#btnNew").on("click", function (e) {
        e.preventDefault();
        $("#frmTeacher")[0].reset();
        $("#Id").val(0);
        $(".modal-title").text("Add New Teacher");
        $("#modalTeacher").modal("show");
    });

    // AJAX SAVE / UPDATE (#btnSubmit)
    $("#btnSubmit").on("click", function (e) {
        e.preventDefault();
        saveData("/api/Teacher/SaveChange", "#frmTeacher");
    });

});

// FUNCTION EDIT TEACHER
function editTeacher(id) {
    $.ajax({
        url: "/api/Teacher/GetTeacherById/" + id,
        type: "GET",
        success: function (data) {
            if (data) {
                $("#Id").val(data.id);
                $("#EnglishName").val(data.englishName);
                $("#KhmerName").val(data.khmerName);
                $(".modal-title").text("Edit Teacher");
                $("#modalTeacher").modal("show");
            }
        },
        error: function () {
            alert("Error fetching teacher details!");
        }
    });
}

// FUNCTION DELETE TEACHER
function deleteTeacher(id) {
    deleteData("/api/Teacher/Delete/" + id, "#frmTeacher");
}
