$(document).ready(function () {

    // Search + pagination (function in site.js)
    initTable("#tblBodyScore");

    // Load dropdowns
    BindSelectOption("/api/Semester/GetAllSemester", "SemesterId", "id",
        x => x.year && x.year.grade && x.year.promotion
            ? `${x.semesterNo} - ${x.year.yearNo} (${x.year.grade.englishName} - ${x.year.promotion.promotionNo})`
            : x.semesterNo);

    BindSelectOption("/api/StudentGroup/GetAllStudentGroup", "StudentGroupId", "id",
        x => x.student && x.group
            ? `${x.student.studentCode} - ${x.student.englishName} (${x.group.name})`
            : x.id);

    BindSelectOption("/api/Subject/GetAllSubject", "SubjectId", "id",
        x => x.subjectGroup ? `${x.name} (${x.subjectGroup.name})` : x.name);

    // Open Create Score modal (#btnNew)
    $("#btnNew").on("click", function (e) {
        e.preventDefault();
        $("#frmScore")[0].reset();
        $("#Id").val(0);
        $(".modal-title").text("Add New Score");
        $("#modalScore").modal("show");
    });

    // AJAX SAVE / UPDATE (#btnSubmit)
    $("#btnSubmit").on("click", function (e) {
        e.preventDefault();
        saveData("/api/Score/SaveChange", "#frmScore");
    });

});

// FUNCTION EDIT SCORE
function editScore(id) {
    $.ajax({
        url: "/api/Score/GetScoreById/" + id,
        type: "GET",
        success: function (data) {
            if (data) {
                $("#Id").val(data.id);
                $("#SemesterId").val(data.semesterId).trigger("change");
                $("#StudentGroupId").val(data.studentGroupId).trigger("change");
                $("#SubjectId").val(data.subjectId).trigger("change");
                $("#Month").val(data.month);
                $("#Total").val(data.total);
                $(".modal-title").text("Edit Score");
                $("#modalScore").modal("show");
            }
        },
        error: function () {
            alert("Error fetching score details!");
        }
    });
}

// FUNCTION DELETE SCORE
function deleteScore(id) {
    deleteData("/api/Score/Delete/" + id, "#frmScore");
}
