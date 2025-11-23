var Registration = function () {
    var FormValidation = function () {
        // for more info visit the official plugin documentation: 
        // http://docs.jquery.com/Plugins/Validation

        var form1 = $('#RegistrationForm');
        var error1 = $('.alert-danger', form1);
        var success1 = $('.alert-success', form1);
        form1.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'text-danger small', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",  // validate all fields including form hidden input
            messages: {

            },
            rules: {
                FirstName: {
                    required: true
                },
                LastName: {
                    required: true
                },
                Email: {
                    required: true,
                    email: true
                },
                "PhoneNumber": {
                    required: true,
                    "KSAMobile": true,
                    maxlength: 10,
                },
                MembershipType: {
                    required: true,
                    "Default": ""
                },
                BrokerSubtype: {
                    required: function () {
                        return $("MembershipType").val() == "broker";
                    },
                    "Default": ""
                },
                password: {
                    required: true,
                    minlength: 6
                },
                ConfirmPassword: {
                    required: true,
                    equalTo: "#password"
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit              
                success1.hide();
                error1.show();
            },

            errorPlacement: function (error, element) { // render error placement for each input type
                var cont = $(element).closest('div');
                if (cont) {
                    if (cont.hasClass("align-items-center"))
                        cont.after(error);
                    else
                        cont.append(error);
                } else {
                    element.after(error);
                }
            },

            highlight: function (element) { // hightlight error inputs

                $(element)
                    .closest('div')
                    .addClass('has-error'); // set error class to the control group
            },

            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                    .closest('div')
                    .removeClass('has-error'); // set error class to the control group
            },

            success: function (label) {
                label
                    .closest('div').removeClass('has-error'); // set success class to the control group
            },

            submitHandler: function (form) {
                success1.show();
                error1.hide();
                form.submit();
            }
        });
    }
    var Components = function () {

    }
    var Events = function () {
        $("#PhoneNumber").on("input", function () {
            $(this).val($(this).val().replace(/[^0-9]/g, ''));
        });
    }
    return {
        init: function () {
            
            FormValidation();
            Components();
            Events();
        },
    };
}();