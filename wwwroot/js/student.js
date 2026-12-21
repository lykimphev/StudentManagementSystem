$(document).ready(function () {

    // Search + pagination (function in site.js)
    initTable("#tblBodyStudent");

    // Open Create Student modal (#btnNew)
    $("#btnNew").on("click", function () {
        resetForm();
        $(".modal-title").text("Add New Student");
        $("#modalStudent").modal("show");
    });

    // Preview the selected photo
    $("#Photo").on("change", function () {
        const file = this.files[0];
        if (file) showPreview(URL.createObjectURL(file));
    });

    // AJAX SAVE / UPDATE (#btnSubmit)
    $("#btnSubmit").on("click", function (e) {
        e.preventDefault();
        saveData("/api/Student/SaveChange", "#frmStudent");
    });

});

function resetForm() {
    $("#frmStudent")[0].reset();
    $("#Id").val(0);
    $("#imgPreview").addClass("d-none").removeAttr("src");
    $("#divRemovePhoto").addClass("d-none");
}

function showPreview(src) {
    $("#imgPreview").attr("src", src).removeClass("d-none");
}

// FUNCTION EDIT STUDENT
function editStudent(id) {
    $.ajax({
        url: "/api/Student/GetStudentById/" + id,
        type: "GET",
        success: function (data) {
            resetForm();
            $("#Id").val(data.id);
            $("#StudentCode").val(data.studentCode);
            $("#EnglishName").val(data.englishName);
            $("#KhmerName").val(data.khmerName);
            $("#Gender").val(data.gender);
            $("#DOB").val(data.dob);
            $("#Phone").val(data.phone);
            $("#POB").val(data.pob);
            $("#Major").val(data.major);
            if (data.photo) {
                showPreview(data.photo);
                $("#divRemovePhoto").removeClass("d-none");
            }
            $(".modal-title").text("Edit Student");
            $("#modalStudent").modal("show");
        },
        error: function () {
            alert("Error fetching student details!");
        }
    });
}

// FUNCTION DELETE STUDENT
function deleteStudent(id) {
    deleteData("/api/Student/Delete/" + id, "#frmStudent");
}
