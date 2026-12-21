$(document).ready(function () {

    // Search + pagination (function in site.js)
    initTable("#tblBodyEnrollment");

    // Load Student, Grade, and Promotion dropdowns
    BindSelectOption("/api/Student/GetAllStudent", "StudentId", "id",
        x => `${x.studentCode} - ${x.englishName}`);
    BindSelectOption("/api/Grade/GetAllGrade", "GradeId", "id",
        x => x.degree ? `${x.englishName} (${x.degree.englishName})` : x.englishName);
    BindSelectOption("/api/Promotion/GetAllPromotion", "PromotionId", "id",
        x => x.degree ? `${x.promotionNo} (${x.degree.englishName})` : x.promotionNo);

    // Open Create Enrollment modal (#btnNew)
    $("#btnNew").on("click", function (e) {
        e.preventDefault();
        $("#frmEnrollment")[0].reset();
        $("#Id").val(0);
        $(".modal-title").text("Add New Enrollment");
        $("#modalEnrollment").modal("show");
    });

    // AJAX SAVE / UPDATE (#btnSubmit)
    $("#btnSubmit").on("click", function (e) {
        e.preventDefault();
        saveData("/api/Enrollment/SaveChange", "#frmEnrollment");
    });

});

// FUNCTION EDIT ENROLLMENT
function editEnrollment(id) {
    $.ajax({
        url: "/api/Enrollment/GetEnrollmentById/" + id,
        type: "GET",
        success: function (data) {
            if (data) {
                $("#Id").val(data.id);
                $("#StudentId").val(data.studentId).trigger("change");
                $("#GradeId").val(data.gradeId).trigger("change");
                $("#PromotionId").val(data.promotionId).trigger("change");
                $("#Date").val(data.date);
                $(".modal-title").text("Edit Enrollment");
                $("#modalEnrollment").modal("show");
            }
        },
        error: function () {
            alert("Error fetching enrollment details!");
        }
    });
}

// FUNCTION DELETE ENROLLMENT
function deleteEnrollment(id) {
    deleteData("/api/Enrollment/Delete/" + id, "#frmEnrollment");
}
