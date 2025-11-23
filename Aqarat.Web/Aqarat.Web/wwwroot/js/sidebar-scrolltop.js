// sidebar active
$(document).ready(function () {
   $('.sidebar-toggle').click(function () {
      $('.sidebar, .sidebar-overlay').toggleClass('active');
   });

   $('.sidebar-close, .sidebar-overlay').click(function () {
      $('.sidebar, .sidebar-overlay').removeClass('active');
   });
});

// ====== SCROLL TO TOP SCRIPT ======
var scrollToTopBtn = document.querySelector(".scrollToTopBtn");
var rootElement = document.documentElement;

function handleScroll() {
   var scrollTotal = rootElement.scrollHeight - rootElement.clientHeight;
   if (rootElement.scrollTop / scrollTotal > 0.02) {
      scrollToTopBtn.classList.add("showBtn");
   } else {
      scrollToTopBtn.classList.remove("showBtn");
   }
}

function scrollToTop() {
   rootElement.scrollTo({
      top: 0,
      behavior: "smooth",
   });
}

scrollToTopBtn.addEventListener("click", scrollToTop);
document.addEventListener("scroll", handleScroll);