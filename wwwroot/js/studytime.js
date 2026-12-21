$(document).ready(function () {

    // Search + pagination (function in site.js)
    initTable("#tblBodyStudyTime");

    // Open Create StudyTime modal (#btnNew)
    $("#btnNew").on("click", function (e) {
        e.preventDefault();
        $("#frmStudyTime")[0].reset();
        $("#Id").val(0);
        $(".modal-title").text("Add New Study Time");
        $("#modalStudyTime").modal("show");
    });

    // AJAX SAVE / UPDATE (#btnSubmit)
    $("#btnSubmit").on("click", function (e) {
        e.preventDefault();
        saveData("/api/StudyTime/SaveChange", "#frmStudyTime");
    });

});

// FUNCTION EDIT STUDY TIME
function editStudyTime(id) {
    $.ajax({
        url: "/api/StudyTime/GetStudyTimeById/" + id,
        type: "GET",
        success: function (data) {
            if (data) {
                $("#Id").val(data.id);
                $("#Name").val(data.name);
                $(".modal-title").text("Edit Study Time");
                $("#modalStudyTime").modal("show");
            }
        },
        error: function () {
            alert("Error fetching study time details!");
        }
    });
}

// FUNCTION DELETE STUDY TIME
function deleteStudyTime(id) {
    deleteData("/api/StudyTime/Delete/" + id, "#frmStudyTime");
}
