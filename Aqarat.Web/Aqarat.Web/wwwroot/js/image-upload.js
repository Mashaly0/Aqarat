// image upload
$(document).ready(function () {
   var maxImages = 10;

   $(".image-upload-input").on("change", function (event) {
      var files = event.target.files;
      var $uploadBox = $(".image-upload-box");
      var currentImages = $(".preview-box").length;

      if (currentImages >= maxImages) {
         alert("يمكنك تحميل 10 صور كحد أقصى");
         return;
      }

      for (let i = 0; i < files.length; i++) {
         if (currentImages >= maxImages) {
            alert("تم الوصول للحد الأقصى للصور (10 صور)");
            break;
         }

         var reader = new FileReader();
         reader.onload = function (e) {
            var $previewBox = $(
               '<div class="preview-box"><img src="' +
                  e.target.result +
                  '"></div>'
            );
            $previewBox.insertBefore($uploadBox);
         };
         reader.readAsDataURL(files[i]);

         currentImages++;
      }

      // Reset the input so the same image can be re-selected later
      $(this).val("");
   });
});