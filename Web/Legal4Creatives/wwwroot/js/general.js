$(document).ready(function(){
	new WOW().init();

	//btn js
	$('.btn')
    .on('mouseenter', function(e) {
			var parentOffset = $(this).offset(),
      		relX = e.pageX - parentOffset.left,
      		relY = e.pageY - parentOffset.top;
			$(this).find('span').css({top:relY, left:relX})
    })
    .on('mouseout', function(e) {
			var parentOffset = $(this).offset(),
      		relX = e.pageX - parentOffset.left,
      		relY = e.pageY - parentOffset.top;
    	$(this).find('span').css({top:relY, left:relX})
    });


    $('.parentbtn')
    .on('mouseenter', function(e) {
      var parentOffset2 = $(this).find('.btn').offset(),
          relX = e.pageX - parentOffset2.left,
          relY = e.pageY - parentOffset2.top;
      $(this).find('.btn').find('span').css({top:relY, left:relX})
    })
    .on('mouseout', function(e) {
      var parentOffset2 = $(this).find('.btn').offset(),
          relX2 = e.pageX - parentOffset2.left,
          relY2 = e.pageY - parentOffset2.top;
      $(this).find('.btn').find('span').css({top:relY2, left:relX2})
    });

  	$('[href=#]').click(function(){return false});

    $("a[href*=#]:not([href=#])").on('click', function(event) {
      // Make sure this.hash has a value before overriding default behavior
      if (this.hash !== "") {
        // Prevent default anchor click behavior
        event.preventDefault();

        // Store hash
        var hash = this.hash;

        // Using jQuery's animate() method to add smooth page scroll
        // The optional number (800) specifies the number of milliseconds it takes to scroll to the specified area
        $('html, body').animate({
          scrollTop: $(hash).offset().top
        }, 800, function(){
     
          // Add hash (#) to URL when done scrolling (default click behavior)
          window.location.hash = hash;
        });
      } // End if
    });

    //Menu Toggle
    $('header .menu--toggle').click(function(){
      $(this).toggleClass('open');
      $('header .header--menu').slideToggle();
    });
    $('header .header--menu > ul > li.has-children .mobArrow').click(function(){
      $(this).closest('li').toggleClass('open');
      $(this).next('ul').slideToggle();
    });

});

