$(document).ready(function () {

    // Search + pagination (function in site.js)
    initTable("#tblBodyRoom");

    // Load the Building dropdown
    BindSelectOption("/api/Building/GetAllBuilding", "BuildingId", "id", "name");

    // Open Create Room modal (#btnNew)
    $("#btnNew").on("click", function (e) {
        e.preventDefault();
        $("#frmRoom")[0].reset();
        $("#Id").val(0);
        $(".modal-title").text("Add New Room");
        $("#modalRoom").modal("show");
    });

    // AJAX SAVE / UPDATE (#btnSubmit)
    $("#btnSubmit").on("click", function (e) {
        e.preventDefault();
        saveData("/api/Room/SaveChange", "#frmRoom");
    });

});

// FUNCTION EDIT ROOM
function editRoom(id) {
    $.ajax({
        url: "/api/Room/GetRoomById/" + id,
        type: "GET",
        success: function (data) {
            if (data) {
                $("#Id").val(data.id);
                $("#BuildingId").val(data.buildingId).trigger("change");
                $("#Name").val(data.name);
                $(".modal-title").text("Edit Room");
                $("#modalRoom").modal("show");
            }
        },
        error: function () {
            alert("Error fetching room details!");
        }
    });
}

// FUNCTION DELETE ROOM
function deleteRoom(id) {
    deleteData("/api/Room/Delete/" + id, "#frmRoom");
}
