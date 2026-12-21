$(document).ready(function () {

    // Search + pagination (function in site.js)
    initTable("#tblBodySubject");

    // Load SubjectGroup dropdown
    BindSelectOption("/api/SubjectGroup/GetAllSubjectGroup", "SubjectGroupId", "id", "name");

    // Open Create Subject modal (#btnNew)
    $("#btnNew").on("click", function (e) {
        e.preventDefault();
        $("#frmSubject")[0].reset();
        $("#Id").val(0);
        $(".modal-title").text("Add New Subject");
        $("#modalSubject").modal("show");
    });

    // AJAX SAVE / UPDATE (#btnSubmit)
    $("#btnSubmit").on("click", function (e) {
        e.preventDefault();
        saveData("/api/Subject/SaveChange", "#frmSubject");
    });

});

// FUNCTION EDIT SUBJECT
function editSubject(id) {
    $.ajax({
        url: "/api/Subject/GetSubjectById/" + id,
        type: "GET",
        success: function (data) {
            if (data) {
                $("#Id").val(data.id);
                $("#SubjectGroupId").val(data.subjectGroupId).trigger("change");
                $("#Name").val(data.name);
                $(".modal-title").text("Edit Subject");
                $("#modalSubject").modal("show");
            }
        },
        error: function () {
            alert("Error fetching subject details!");
        }
    });
}

// FUNCTION DELETE SUBJECT
function deleteSubject(id) {
    deleteData("/api/Subject/Delete/" + id, "#frmSubject");
}
