$(document).ready(function () {

    // Search + pagination (function in site.js)
    initTable("#tblBodyStudentGroup");

    // Load Group and Student dropdowns
    BindSelectOption("/api/Group/GetAllGroup", "GroupId", "id", "name");
    BindSelectOption("/api/Student/GetAllStudent", "StudentId", "id",
        x => `${x.studentCode} - ${x.englishName}`);

    // Open Create StudentGroup modal (#btnNew)
    $("#btnNew").on("click", function (e) {
        e.preventDefault();
        $("#frmStudentGroup")[0].reset();
        $("#Id").val(0);
        $(".modal-title").text("Add Student to Group");
        $("#modalStudentGroup").modal("show");
    });

    // AJAX SAVE / UPDATE (#btnSubmit)
    $("#btnSubmit").on("click", function (e) {
        e.preventDefault();
        saveData("/api/StudentGroup/SaveChange", "#frmStudentGroup");
    });

});

// FUNCTION EDIT STUDENT GROUP
function editStudentGroup(id) {
    $.ajax({
        url: "/api/StudentGroup/GetStudentGroupById/" + id,
        type: "GET",
        success: function (data) {
            if (data) {
                $("#Id").val(data.id);
                $("#GroupId").val(data.groupId).trigger("change");
                $("#StudentId").val(data.studentId).trigger("change");
                $(".modal-title").text("Edit Student Group");
                $("#modalStudentGroup").modal("show");
            }
        },
        error: function () {
            alert("Error fetching student group details!");
        }
    });
}

// FUNCTION DELETE STUDENT GROUP
function deleteStudentGroup(id) {
    deleteData("/api/StudentGroup/Delete/" + id, "#frmStudentGroup");
}
