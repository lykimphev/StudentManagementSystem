$(document).ready(function () {

    // Search + pagination (function in site.js)
    initTable("#tblBodyBuilding");

    // Open Create Building modal (#btnNew)
    $("#btnNew").on("click", function (e) {
        e.preventDefault();
        $("#frmBuilding")[0].reset();
        $("#Id").val(0);
        $(".modal-title").text("Add New Building");
        $("#modalBuilding").modal("show");
    });

    // AJAX SAVE / UPDATE (#btnSubmit)
    $("#btnSubmit").on("click", function (e) {
        e.preventDefault();
        saveData("/api/Building/SaveChange", "#frmBuilding");
    });

});

// FUNCTION EDIT BUILDING
function editBuilding(id) {
    $.ajax({
        url: "/api/Building/GetBuildingById/" + id,
        type: "GET",
        success: function (data) {
            if (data) {
                $("#Id").val(data.id);
                $("#Name").val(data.name);
                $(".modal-title").text("Edit Building");
                $("#modalBuilding").modal("show");
            }
        },
        error: function () {
            alert("Error fetching building details!");
        }
    });
}

// FUNCTION DELETE BUILDING
function deleteBuilding(id) {
    deleteData("/api/Building/Delete/" + id, "#frmBuilding");
}
