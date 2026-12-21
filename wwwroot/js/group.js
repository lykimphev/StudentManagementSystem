$(document).ready(function () {

    // Search + pagination (function in site.js)
    initTable("#tblBodyGroup");

    // Load dropdowns
    BindSelectOption("/api/Semester/GetAllSemester", "SemesterId", "id",
        x => x.year && x.year.grade && x.year.promotion
            ? `${x.semesterNo} - ${x.year.yearNo} (${x.year.grade.englishName} - ${x.year.promotion.promotionNo})`
            : x.semesterNo);

    BindSelectOption("/api/Teacher/GetAllTeacher", "TeacherId", "id", "englishName");

    BindSelectOption("/api/StudyTime/GetAllStudyTime", "StudyTimeId", "id", "name");

    BindSelectOption("/api/Room/GetAllRoom", "RoomId", "id",
        x => x.building ? `${x.name} (${x.building.name})` : x.name);

    // Open Create Group modal (#btnNew)
    $("#btnNew").on("click", function (e) {
        e.preventDefault();
        $("#frmGroup")[0].reset();
        $("#Id").val(0);
        $(".modal-title").text("Add New Group");
        $("#modalGroup").modal("show");
    });

    // AJAX SAVE / UPDATE (#btnSubmit)
    $("#btnSubmit").on("click", function (e) {
        e.preventDefault();
        saveData("/api/Group/SaveChange", "#frmGroup");
    });

});

// FUNCTION EDIT GROUP
function editGroup(id) {
    $.ajax({
        url: "/api/Group/GetGroupById/" + id,
        type: "GET",
        success: function (data) {
            if (data) {
                $("#Id").val(data.id);
                $("#Name").val(data.name);
                $("#SemesterId").val(data.semesterId).trigger("change");
                $("#TeacherId").val(data.teacherId).trigger("change");
                $("#StudyTimeId").val(data.studyTimeId).trigger("change");
                $("#RoomId").val(data.roomId).trigger("change");
                $(".modal-title").text("Edit Group");
                $("#modalGroup").modal("show");
            }
        },
        error: function () {
            alert("Error fetching group details!");
        }
    });
}

// FUNCTION DELETE GROUP
function deleteGroup(id) {
    deleteData("/api/Group/Delete/" + id, "#frmGroup");
}
