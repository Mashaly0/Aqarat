// logout-confirm.js
$(function(){
  $(document).on('click', 'button.logout-btn', function(e){
    e.preventDefault();
    var $btn = $(this);
    var $form = $btn.closest('form.logout-form');

    var conf = window.logoutConfirmation;
    Swal.fire({
      icon: 'warning',
      title: conf.title,
      text:  conf.text,
      showCancelButton: true,
      confirmButtonText: conf.confirmButtonText,
      cancelButtonText:  conf.cancelButtonText,
      reverseButtons: conf.reverseButtons
    }).then(function(result) {
      if (result.isConfirmed) {
        $form.off('submit');
        $form.submit();
      }
    });
  });
});