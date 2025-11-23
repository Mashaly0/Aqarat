
var OTP = function () {
    var duration = 3 * 60;
    var Interval = function () {
        var countdown = setInterval(() => {
            const m = Math.floor(duration / 60).toString().padStart(2, "0");
            const s = (duration % 60).toString().padStart(2, "0");
            $("#timer").text(`${m}:${s}`);
            if (--duration < 0) {
                clearInterval(countdown);
                duration = 3 * 60;
                $("#resendText").addClass("d-none");
                $("#resendLink").removeClass("d-none");
            }
        }, 1000);
    }
    var Events = function () {
        $("#verifyBtn").on("click", function () {
            $(".alert").hide().text();
            var firstEmpty = $(".otp-input").filter(function () { return $.trim(this.value) == "" })

            if (firstEmpty.length > 0) {
                $(firstEmpty).each(function () {
                    if ($.trim(this.value) === "") {
                        this.classList.add("is-invalid");
                        this.focus();
                    }
                });
                return false;

            } else {
                var Data = new FormData();
                $($("form").serializeArray()).each(function () {
                    Data.append(this.name, this.value);
                });
                $.ajax({
                    url: $("form").attr("action"),
                    type: "POST",
                    contentType: false,
                    processData: false,
                    cache: false,
                    data: Data,
                    success: function (data) {
                        if (data.isSuccess)
                            Swal.fire({
                                title: jsLocalizer.GetString("PhoneVerifiedTitle") ,
                                icon: "success",
                                text: jsLocalizer.GetString("PhoneVerified"),
                                allowOutsideClick: false,
                                confirmButtonText: jsLocalizer.GetString("Login")
                            }).then((result) => {
                                if (result.isConfirmed) {
                                    window.location.href=$("#verifyBtn").data("target");
                                }
                            });
                        else
                            $(".alert").show().text(data.message);
                    },
                    error: function (data) {
                    }
                });
                return false;
            }
        });
        $(".otp-input")
            .on("input", function () {
                this.value = this.value.replace(/[^0-9]/g, "").slice(0, 1);
                this.classList.remove("is-invalid");
                $(this).parent().next().find(".otp-input").focus();
            })
            .keydown(function (e) {
                if (e.key === "Backspace" && !this.value) {
                    $(this).parent().prev().find(".otp-input").focus();
                }
            }).on("paste", function (e) {
                e.preventDefault();
            });
        $("#resendLink").on("click", function () {
            Data = new Object();
            Data["phoneNumber"] = $("#PhoneNumber").val();
            $.ajax({
                url: $(this).data("target"),
                type: "POST",
                dataType: "json",
                contentType: "application/json",
                data: JSON.stringify(Data),
                success: function (data) {
                    $("#resendLink").addClass("d-none");
                    $("#resendText").removeClass("d-none");
                    Interval();
                },
                error: function (data) {
                }
            });
        });
    }
    return {
        init: function () {
            Events();
            Interval();
        },
    };
}();