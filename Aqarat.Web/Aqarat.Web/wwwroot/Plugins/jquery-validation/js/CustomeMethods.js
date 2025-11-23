var _IsArabic = this.document.dir == "rtl";

$.validator.addMethod('KSAMobile', function (value, element) {
    return this.optional(element) || /^05([0-9]{8})$/.test(value);
}, _IsArabic?"يرجى ادخال رقم جوال صحيح":"Please type valid mobile number");
$.validator.addMethod("Default", function (value, element, param) {
    return this.optional(element) || value !== param;
}, _IsArabic ? "يرجى تحديد قيمة": "Please select value");
