var HomeIndex = function () {
    var Events = function () {
        $("#myTab .nav-item .nav-link").on("click", function () {
            $("#Purpose").val($(this).data("type"));
        });
        $("#categorySelect").on("change", function () {
            var categoryId = $(this).val();
            var propertyTypeSelect = $("#propertyTypeSelect");
            propertyTypeSelect.html(`<option value="">${jsLocalizer.GetString("Select")}</option>`);

            if (!categoryId) return;

            fetch(`${apiBaseUrl}/api/properties/property-types/by-category/${categoryId}`, {
                headers: { "Accept-Language": $("html").attr("lang") }
            })
                .then(res => res.json())
                .then(res => {
                    if (!res.isSuccess || !res.data) return;

                    res.data.forEach(type => {
                        const option = document.createElement("option");
                        option.value = type.propertyTypeId;
                        option.textContent = type.propertyTypeName;
                        propertyTypeSelect.append(option);
                    });
                    propertyTypeSelect.selectpicker('refresh');
                })
                .catch(err => {
                    console.error("❌ Error fetching property types:", err);
                });
        });
        $("#Search").autocomplete({
            minLength: 3,
            source: function (request, response) {
                $.ajax({
                    url: `${apiBaseUrl}/api/properties/get-cities/Search`,
                    dataType: "json",
                    headers: {
                        'Accept-Language': $("html").attr("lang"),
                    },
                    data: {
                        Key: request.term
                    },
                    success: function (data) {
                        response(data.data);
                    }
                });
            },
            select: function (event, ui) {
                $("#CityId").val(ui.item.cityId);
                if (ui.item.sortOrder > 0)
                    $("#DistrictId").val(ui.item.sortOrder);
                $("#Search").val(ui.item.cityName);
                $(this).val(ui.item.cityName);
                return false;
            }
        })
            .autocomplete("instance")._renderItem = function (ul, item) {
                var _name = item.cityName.replace($("#Search").val(), `<b>${$("#Search").val()}</b>`);
                return $(`<li><div class="Pb10 bb1">${item.cityName}</li>` ).appendTo(ul);
            };
    }
    return {
        init: function () {
            Events();
        },
    };
}();