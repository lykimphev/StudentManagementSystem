$(document).ready(function () {

    // Search + pagination (function in site.js)
    initTable("#tblBodySubjectGroup");

    // Open Create SubjectGroup modal (#btnNew)
    $("#btnNew").on("click", function (e) {
        e.preventDefault();
        $("#frmSubjectGroup")[0].reset();
        $("#Id").val(0);
        $(".modal-title").text("Add New Subject Group");
        $("#modalSubjectGroup").modal("show");
    });

    // AJAX SAVE / UPDATE (#btnSubmit)
    $("#btnSubmit").on("click", function (e) {
        e.preventDefault();
        saveData("/api/SubjectGroup/SaveChange", "#frmSubjectGroup");
    });

});

// FUNCTION EDIT SUBJECT GROUP
function editSubjectGroup(id) {
    $.ajax({
        url: "/api/SubjectGroup/GetSubjectGroupById/" + id,
        type: "GET",
        success: function (data) {
            if (data) {
                $("#Id").val(data.id);
                $("#Name").val(data.name);
                $(".modal-title").text("Edit Subject Group");
                $("#modalSubjectGroup").modal("show");
            }
        },
        error: function () {
            alert("Error fetching subject group details!");
        }
    });
}

// FUNCTION DELETE SUBJECT GROUP
function deleteSubjectGroup(id) {
    deleteData("/api/SubjectGroup/Delete/" + id, "#frmSubjectGroup");
}
