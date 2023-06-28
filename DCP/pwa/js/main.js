// sidebar functon...

function openNav() {
  document.getElementById("mySidenav").style.width = "100%";
}

function closeNav() {
  document.getElementById("mySidenav").style.width = "0";
}


// audio file
$(document).ready(function(){
  $(".audio-up").click(function(){
    $("audio").addClass("show");
  });
});

function previewFile() {
 var preview = document.querySelector('audio');
 var file = document.querySelector('input[type=file]').files[0];
 var reader = new FileReader();

 reader.addEventListener("load", function () {
  preview.src = reader.result;
 }, false);

 if (file) {
  reader.readAsDataURL(file);
 }
}