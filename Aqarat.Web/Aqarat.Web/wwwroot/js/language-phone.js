// language select dropdown
$(document).ready(function () {
   $(".flag__btn").on("click", function (e) {
      e.stopPropagation();
      $(".country__list").slideToggle(300);
   });

   $(".country__list").on("click", function (e) {
      e.stopPropagation();
   });

   $(document).on("click", function () {
      $(".country__list").slideUp(300);
   });

   document.querySelectorAll(".phone-input").forEach(function (input) {
      const iti = window.intlTelInput(input, {
         initialCountry: "sa",
         nationalMode: false,
         autoInsertDialCode: true,
         formatOnDisplay: true,
         utilsScript:
            "https://cdnjs.cloudflare.com/ajax/libs/intl-tel-input/25.3.1/js/utils.js",
      });

      // Optional: Force dial code on initialization
      input.value = "+" + iti.getSelectedCountryData().dialCode;
   });
});