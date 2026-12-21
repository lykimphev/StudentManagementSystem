$(document).ready(function () {

    // Search + pagination (function in site.js)
    initTable("#tblBodyGrade");

    // Load the Degree dropdown
    BindSelectOption("/api/Degree/GetAllDegree", "DegreeId", "id", "englishName");

    // Open Create Grade modal (#btnNew)
    $("#btnNew").on("click", function (e) {
        e.preventDefault();
        $("#frmGrade")[0].reset();
        $("#Id").val(0);
        $(".modal-title").text("Add New Grade");
        $("#modalGrade").modal("show");
    });

    // AJAX SAVE / UPDATE (#btnSubmit)
    $("#btnSubmit").on("click", function (e) {
        e.preventDefault();
        saveData("/api/Grade/SaveChange", "#frmGrade");
    });

});

// FUNCTION EDIT GRADE
function editGrade(id) {
    $.ajax({
        url: "/api/Grade/GetGradeById/" + id,
        type: "GET",
        success: function (data) {
            if (data) {
                $("#Id").val(data.id);
                $("#DegreeId").val(data.degreeId).trigger("change");
                $("#EnglishName").val(data.englishName);
                $("#KhmerName").val(data.khmerName);
                $(".modal-title").text("Edit Grade");
                $("#modalGrade").modal("show");
            }
        },
        error: function () {
            alert("Error fetching grade details!");
        }
    });
}

// FUNCTION DELETE GRADE
function deleteGrade(id) {
    deleteData("/api/Grade/Delete/" + id, "#frmGrade");
}
