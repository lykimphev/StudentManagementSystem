$(document).ready(function () {

    // Search + pagination (function in site.js)
    initTable("#tblBodyYear");

    // Load the Promotion & Grade dropdowns (with Degree name)
    BindSelectOption("/api/Promotion/GetAllPromotion", "PromotionId", "id",
        x => x.degree ? `${x.promotionNo} (${x.degree.englishName})` : x.promotionNo);
    BindSelectOption("/api/Grade/GetAllGrade", "GradeId", "id",
        x => x.degree ? `${x.englishName} (${x.degree.englishName})` : x.englishName);

    // Open Create Year modal (#btnNew)
    $("#btnNew").on("click", function (e) {
        e.preventDefault();
        $("#frmYear")[0].reset();
        $("#Id").val(0);
        $(".modal-title").text("Add New Year");
        $("#modalYear").modal("show");
    });

    // AJAX SAVE / UPDATE (#btnSubmit)
    $("#btnSubmit").on("click", function (e) {
        e.preventDefault();
        saveData("/api/Year/SaveChange", "#frmYear");
    });

});

// FUNCTION EDIT YEAR
function editYear(id) {
    $.ajax({
        url: "/api/Year/GetYearById/" + id,
        type: "GET",
        success: function (data) {
            if (data) {
                $("#Id").val(data.id);
                $("#PromotionId").val(data.promotionId).trigger("change");
                $("#GradeId").val(data.gradeId).trigger("change");
                $("#YearNo").val(data.yearNo);
                $("#StartDate").val(data.startDate);
                $("#EndDate").val(data.endDate);
                $(".modal-title").text("Edit Year");
                $("#modalYear").modal("show");
            }
        },
        error: function () {
            alert("Error fetching year details!");
        }
    });
}

// FUNCTION DELETE YEAR
function deleteYear(id) {
    deleteData("/api/Year/Delete/" + id, "#frmYear");
}
