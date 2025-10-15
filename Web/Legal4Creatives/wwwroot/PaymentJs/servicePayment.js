var stripe;
stripe = Stripe(carteServicePayment.StripePublishKey);
var elements = stripe.elements();

$(function () {
    $("#proSpinner").hide();

    var style = {
        base: {
            color: '#303238',
            fontSize: "16px",
            fontFamily: '"Open Sans", sans-serif',
            fontSmoothing: 'antialiased',
            '::placeholder': {
                color: '#CFD7DF',
            },
        },
        invalid: {
            color: '#e5424d',
            ':focus': {
                color: '#303238',
            },
        },
    };


    var cardNumber = elements.create('cardNumber', {
        style: style,
        placeholder: "4242 4242 4242 4242"
    });
    cardNumber.mount('#example2-card-number');

    var cardExpiry = elements.create('cardExpiry', {
        style: style,
        placeholder: "02/23"
    });
    cardExpiry.mount('#example2-card-expiry');

    var cardCvc = elements.create('cardCvc', {
        style: style,
        placeholder: "CVC"
    });
    cardCvc.mount('#example2-card-cvc');

    registerElements([cardNumber, cardExpiry, cardCvc], 'example2');


    function registerElements(elements, exampleName) {



        var formClass = '.' + exampleName;
        var example = document.querySelector(formClass);

        var form = example.querySelector('form');
        var resetButton = example.querySelector('a.reset');
        var error = form.querySelector('.error');
        var errorMessage = error.querySelector('.message');

        // Listen for errors from each Element, and show error messages in the UI.
        var savedErrors = {};
        elements.forEach(function (element, idx) {
            element.on('change', function (event) {
                if (event.error) {
                    $("#btnServicePayment").attr("disabled", true);
                    error.classList.add('visible');
                    savedErrors[idx] = event.error.message;
                    errorMessage.innerText = event.error.message;
                } else {
                    savedErrors[idx] = null;

                    // Loop over the saved errors and find the first one, if any.
                    var nextError = Object.keys(savedErrors)
                        .sort()
                        .reduce(function (maybeFoundError, key) {
                            return maybeFoundError || savedErrors[key];
                        }, null);

                    if (nextError) {
                        // Now that they've fixed the current error, show another one.
                        errorMessage.innerText = nextError;
                    } else {
                        // The user fixed the last error; no more errors.
                        error.classList.remove('visible');
                        $('div#errordiv').find('span').html('');
                        $("#btnServicePayment").attr("disabled", false);

                    }
                }
            });
        });

        form.addEventListener('submit', function (event) {
            $("#btnServicePayment").attr("disabled", true);
            event.preventDefault();
            stripe.createPaymentMethod('card', elements[0]).then(function (result) {
                if (result.error) {
                    // Inform the customer that there was an error
                    var errorElement = document.getElementById('error');
                    errorElement.textContent = result.error.message;
                    $("#btnServicePayment").attr("disabled", false);
                } else {
                    // Insert the token ID into the form so it gets submitted to the server
                    //var form = document.getElementById('add-new-card');
                    // disable button after click
                    $("#btnServicePayment").attr("disabled", true);

                    var hiddenInput = document.createElement('input');
                    hiddenInput.setAttribute('type', 'hidden');
                    hiddenInput.setAttribute('name', 'sourceToken');
                    hiddenInput.setAttribute('value', result.paymentMethod.id);

                    var hiddenInputSID = document.createElement('input');
                    hiddenInputSID.setAttribute('type', 'hidden');
                    hiddenInputSID.setAttribute('name', 'selectedServiceIds');
                    hiddenInputSID.setAttribute('value', carteServicePayment.SSID);

                    var hiddenInputTP = document.createElement('input');
                    hiddenInputTP.setAttribute('type', 'hidden');
                    hiddenInputTP.setAttribute('name', 'totalPrice');
                    if (discountDetails.IsPromoCodeApplied) {
                        hiddenInputTP.setAttribute('value', discountDetails.TotalPrice);
                    }
                    else {
                        hiddenInputTP.setAttribute('value', carteServicePayment.TotalPrice);
                    }

                    var hiddenInputDP = document.createElement('input');
                    hiddenInputDP.setAttribute('type', 'hidden');
                    hiddenInputDP.setAttribute('name', 'discountPrice');
                    hiddenInputDP.setAttribute('value', discountDetails.DiscountPrice);


                    var hiddenInputPromoCode = document.createElement('input');
                    hiddenInputPromoCode.setAttribute('type', 'hidden');
                    hiddenInputPromoCode.setAttribute('name', 'promoCode');
                    hiddenInputPromoCode.setAttribute('value', discountDetails.PromoCode);


                    var hiddenInputIsPromoCodeApplied = document.createElement('input');
                    hiddenInputIsPromoCodeApplied.setAttribute('type', 'hidden');
                    hiddenInputIsPromoCodeApplied.setAttribute('name', 'isPromoCode');
                    hiddenInputIsPromoCodeApplied.setAttribute('value', discountDetails.IsPromoCodeApplied);


                    form.appendChild(hiddenInput);
                    form.appendChild(hiddenInputSID);
                    form.appendChild(hiddenInputTP);
                    form.appendChild(hiddenInputDP);
                    form.appendChild(hiddenInputPromoCode);
                    form.appendChild(hiddenInputIsPromoCodeApplied);

                    var x = document.getElementById("snackbar");
                    x.className = "show";
                    setTimeout(function () { x.className = x.className.replace("show", ""); }, 5000);
                    // post form to server
                    $.post(carteServicePayment.MakeServicePayment, {
                        SourceToken: result.paymentMethod.id,
                        SelectedServiceIds: carteServicePayment.SSID,
                        TotalPrice: discountDetails.IsPromoCodeApplied ? discountDetails.TotalPrice : carteServicePayment.TotalPrice,
                        DiscountPrice: discountDetails.DiscountPrice,
                        PromoCode: discountDetails.PromoCode,
                        IsPromoCodeApplied: discountDetails.IsPromoCodeApplied
                    }, function (response, status) {
                        if (response.status) {
                            swal({
                                title: "Done!",
                                text: "Your payment has been processed",
                                type: "success",
                                confirmButtonColor: "black",
                                confirmButtonText: "Ok",
                            }).then(function (result) {
                                if (result.value) {
                                    window.location = "/thank-you"
                                }
                            })
                        }
                        else {
                            $("#btnServicePayment").attr("disabled", false);
                            swal({
                                title: "Failed",
                                text: response.message,
                                type: "warning",
                                confirmButtonColor: "black",
                                confirmButtonText: "Ok",
                            });
                        }
                    });

                }
            });

        });

    }


});