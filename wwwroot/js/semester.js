$(document).ready(function () {

    // Search + pagination (function in site.js)
    initTable("#tblBodySemester");

    // Load the Year dropdown (with Grade and Promotion info)
    BindSelectOption("/api/Year/GetAllYear", "YearId", "id",
        x => x.grade && x.promotion
            ? `${x.yearNo} - ${x.grade.englishName} (${x.promotion.promotionNo})`
            : x.yearNo);

    // Open Create Semester modal (#btnNew)
    $("#btnNew").on("click", function (e) {
        e.preventDefault();
        $("#frmSemester")[0].reset();
        $("#Id").val(0);
        $(".modal-title").text("Add New Semester");
        $("#modalSemester").modal("show");
    });

    // AJAX SAVE / UPDATE (#btnSubmit)
    $("#btnSubmit").on("click", function (e) {
        e.preventDefault();
        saveData("/api/Semester/SaveChange", "#frmSemester");
    });

});

// FUNCTION EDIT SEMESTER
function editSemester(id) {
    $.ajax({
        url: "/api/Semester/GetSemesterById/" + id,
        type: "GET",
        success: function (data) {
            if (data) {
                $("#Id").val(data.id);
                $("#YearId").val(data.yearId).trigger("change");
                $("#SemesterNo").val(data.semesterNo);
                $("#StartDate").val(data.startDate);
                $("#EndDate").val(data.endDate);
                $(".modal-title").text("Edit Semester");
                $("#modalSemester").modal("show");
            }
        },
        error: function () {
            alert("Error fetching semester details!");
        }
    });
}

// FUNCTION DELETE SEMESTER
function deleteSemester(id) {
    deleteData("/api/Semester/Delete/" + id, "#frmSemester");
}
