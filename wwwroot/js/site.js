// Function For Bind Data into Select Option
// Use: BindSelectOption("/api/Degree/GetAllDegree", "DegreeId", "id", "englishName");
async function BindSelectOption(url, cbo, key, val) {
    try {
        const response = await $.ajax({
            url: url,
            type: "GET",
        });

        const selectOptions = $(`#${cbo}`);
        if (response.success && response.data && response.data.length > 0) {
            selectOptions.empty();
            selectOptions.append(`<option value="" disabled selected>-- Select --</option>`);

            for (const item of response.data) {
                const label = typeof val === "function" ? val(item) : item[val];
                selectOptions.append(new Option(label, item[key]));
            }
        }

        if ($.fn.select2) {
            if (selectOptions.hasClass("select2-hidden-accessible")) {
                selectOptions.select2("destroy");
            }
            const modal = selectOptions.closest(".modal");
            selectOptions.select2({
                theme: "bootstrap4",
                width: "100%",
                dropdownParent: modal.length ? modal : $(document.body)
            });
        }
    } catch (err) {
        console.error("Error:", err);
    }
}

$(document).on("reset", "form", function () {
    const form = this;
    setTimeout(() => $(form).find("select.select2-hidden-accessible").trigger("change"), 0);
});

// Function For Pagination, Search, and Page Size
// Use: initTable("#tblBodyStudent");
// Need: class "data-row" on <tr>, class "search" on <td>
function initTable(tbody) {
    let currentPage = 1;

    function render() {
        const text = $("#inputSearch").val().toLowerCase().trim();
        const size = parseInt($("#selectPageSize").val()) || 5;
        const allRows = $(`${tbody} tr.data-row`);
        const rows = allRows.filter(function () {
            return $(this).find(".search").text().toLowerCase().includes(text);
        });

        const total = rows.length;
        const pages = Math.ceil(total / size) || 1;
        currentPage = Math.min(Math.max(currentPage, 1), pages);
        const start = (currentPage - 1) * size;
        const end = Math.min(start + size, total);

        allRows.hide();
        rows.slice(start, end).show();
        $("#lblTableInfo").text(`Showing ${total ? start + 1 : 0} to ${end} of ${total} entries`);

        const item = (page, label, css) =>
            `<li class="page-item ${css}"><a class="page-link" href="javascript:void(0);" data-page="${page}">${label}</a></li>`;

        let html = item(currentPage - 1, "Previous", currentPage === 1 ? "disabled" : "");

        if (pages <= 5) {
            for (let i = 1; i <= pages; i++) html += item(i, i, i === currentPage ? "active" : "");
        } else {
            let slots;
            if (currentPage <= 3) {
                slots = [1, 2, 3, "...", pages];
            } else if (currentPage >= pages - 2) {
                slots = [1, "...", pages - 2, pages - 1, pages];
            } else {
                slots = [1, "...", currentPage, "...", pages];
            }

            for (const s of slots) {
                if (s === "...") {
                    html += `<li class="page-item disabled"><span class="page-link">...</span></li>`;
                } else {
                    html += item(s, s, s === currentPage ? "active" : "");
                }
            }
        }

        html += item(currentPage + 1, "Next", currentPage === pages ? "disabled" : "");
        $("#paginationControls").html(html);
    }

    $("#inputSearch").on("keyup", () => { currentPage = 1; render(); });
    $("#selectPageSize").on("change", () => { currentPage = 1; render(); });
    $("#paginationControls").on("click", "a.page-link", function () {
        if ($(this).parent().hasClass("disabled")) return;
        const page = $(this).data("page");
        if (!page || page === currentPage) return;
        currentPage = page;
        render();
    });

    render();
}

// Function For Reading Error Message from Server
function errorText(err) {
    const body = err.responseJSON;
    if (body && body.errors) return Object.values(body.errors).flat().join("\n");
    if (body && body.message) return body.message;
    return err.status === 400 || err.status === 404 ? err.responseText : "";
}

// Function For Save (Add / Update)
// Use: saveData("/api/Grade/SaveChange", "#frmGrade");
function saveData(url, form) {
    if (!$(form)[0].reportValidity()) return;

    $.ajax({
        url: url,
        type: "POST",
        data: new FormData($(form)[0]),
        contentType: false,
        processData: false,
        success: function () {
            location.reload();
        },
        error: function (err) {
            alert("Error: Can't save!\n" + errorText(err));
        }
    });
}

// Function For Delete
// Use: deleteData("/api/Grade/Delete/" + id, "#frmGrade");
function deleteData(url, form) {
    if (!confirm("Are you sure you want to delete this?")) return;

    $.ajax({
        url: url,
        type: "POST",
        headers: { RequestVerificationToken: $(form).find('input[name="__RequestVerificationToken"]').val() },
        success: function () {
            location.reload();
        },
        error: function (err) {
            alert("Error: Can't delete!\n" + errorText(err));
        }
    });
}
