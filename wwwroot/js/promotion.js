$(document).ready(function () {

    // Search + pagination (function in site.js)
    initTable("#tblBodyPromotion");

    // Load the Degree dropdown
    BindSelectOption("/api/Degree/GetAllDegree", "DegreeId", "id", "englishName");

    // Open Create Promotion modal (#btnNew)
    $("#btnNew").on("click", function (e) {
        e.preventDefault();
        $("#frmPromotion")[0].reset();
        $("#Id").val(0);
        $(".modal-title").text("Add New Promotion");
        $("#modalPromotion").modal("show");
    });

    // AJAX SAVE / UPDATE (#btnSubmit)
    $("#btnSubmit").on("click", function (e) {
        e.preventDefault();
        saveData("/api/Promotion/SaveChange", "#frmPromotion");
    });

});

// FUNCTION EDIT PROMOTION
function editPromotion(id) {
    $.ajax({
        url: "/api/Promotion/GetPromotionById/" + id,
        type: "GET",
        success: function (data) {
            if (data) {
                $("#Id").val(data.id);
                $("#DegreeId").val(data.degreeId).trigger("change");
                $("#PromotionNo").val(data.promotionNo);
                $("#StartDate").val(data.startDate);
                $("#EndDate").val(data.endDate);
                $(".modal-title").text("Edit Promotion");
                $("#modalPromotion").modal("show");
            }
        },
        error: function () {
            alert("Error fetching promotion details!");
        }
    });
}

// FUNCTION DELETE PROMOTION
function deletePromotion(id) {
    deleteData("/api/Promotion/Delete/" + id, "#frmPromotion");
}
