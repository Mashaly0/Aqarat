var MapIndex = function () {
    var apiBaseUrl = "";
    var DetailsUrl = "";
   
    var loadProperties = function () {

        var Data = new FormData();
        $("input:radio:checked").each(function (i, el) {
           
            Data.append(el.name, el.value);
        })
        var _paramsd = $("#AdvanceSearch").serializeArray();
        $(_paramsd).each(function (i, el) {
            Data.append(el.name, el.value);
        });
        $.ajax({
            url: $("#PropertyList").data("target"),
            type: "POST",
            contentType: false,
            processData: false,
            cache: false,
            data: Data,
            success: function (data) {
                clearMarkers();
                $("#PropertyList").html(data)
                SetMarkers();
            },
            error: function (data) {
            }
        });
    }
    var clearMarkers = function () {
        markers.forEach(m => m.setMap(null));
        markers = [];
    }
    var SetMarkers = function () {
        $(".list-thumb").each((i, el) => {
            p = $(el);

            lati = p.data("latitude").toString();
            long = p.data("longitude").toString();

            lati = parseFloat(lati.indexOf('٫') > -1 ? lati.replace('٫', '.') : lati);
            long = parseFloat(long.indexOf('٫') > -1 ? long.replace('٫', '.') : long);
            const marker = new google.maps.Marker({
                position: { lat: lati, lng: long },
                map: map,
                title: `${p.propertyTypeName} - ${p.city}`
            });
            marker.addListener("click", () => {
                map.setZoom(15);
                map.setCenter(marker.getPosition());
                infoWindow.setContent('<div class="loading-spinner">Loading...</div>');
                infoWindow.open(map, marker);

                // Make an AJAX call to fetch content
                $.ajax({
                    url: DetailsUrl, // Replace with your actual data endpoint
                    method: 'GET',
                    data: { id: $(el).data("id") }, // Pass any necessary data to the server
                    success: function (data) {
                        // Update InfoWindow content with fetched data
                        infoWindow.setContent(data);
                    },
                    error: function () {
                        infoWindow.setContent('Error loading content.');
                    }
                });
            });
        });
    }
    var Events = function () {
        $(".reset-button").on("click", function () {
            $('#cityid')
                .selectpicker("deselectAll")
                .selectpicker("val", $(".selectpicker option:first"))
                .selectpicker('refresh');
            $('#DistrictId')
                .selectpicker("deselectAll")
                .selectpicker("val", $(".selectpicker option:first"));

            $('#AdvanceSearch')[0].reset();
            $('#cityid').selectpicker('val', '-1').selectpicker('refresh');
            $('#DistrictId').selectpicker('val', '-1').selectpicker('refresh');
            return false;
        });

        $('.Apply').on("click", function () {
            $(this).parents("li").find(".dropdown-toggle").dropdown('toggle');
            loadProperties();
        });
        $("#AdvanceSearch").on("submit", function () {
            $("#exampleModal").modal("hide");
            loadProperties();
            return false;
        });
    }
    return {
        init: function (Path,DetailsPath) {
            apiBaseUrl = Path;
            DetailsUrl= DetailsPath;
            Events();
        },
        initMap: function () {
            map = new google.maps.Map(document.getElementById("map"), {
                center: { lat: 23.89, lng: 45.08 },
                zoom: 6
            });
            SetMarkers();
            infoWindow = new google.maps.InfoWindow();
        }
    };
}();