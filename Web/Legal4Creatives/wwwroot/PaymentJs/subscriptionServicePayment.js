var stripe;
stripe = Stripe(subscriptionServicePayment.StripePublishKey);
var elements = stripe.elements();

$(function () {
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
                    $("#btnSubscriptionServicePayment").attr("disabled", true);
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
                        $("#btnSubscriptionServicePayment").attr("disabled", false);
                    }
                }
            });
        });

        form.addEventListener('submit', function (event) {
            $("#btnSubscriptionServicePayment").attr("disabled", true);
            event.preventDefault();
            stripe.createPaymentMethod('card', elements[0]).then(function (result) {
                if (result.error) {
                    // Inform the customer that there was an error
                    var errorElement = document.getElementById('error');
                    errorElement.textContent = result.error.message;
                    $("#btnSubscriptionServicePayment").attr("disabled", false);
                } else {
                    // Insert the token ID into the form so it gets submitted to the server
                    //var form = document.getElementById('add-new-card');
                    // disable button after click
                    $("#btnSubscriptionServicePayment").attr("disabled", true);

                    var hiddenInput = document.createElement('input');
                    hiddenInput.setAttribute('type', 'hidden');
                    hiddenInput.setAttribute('name', 'sourceToken');
                    hiddenInput.setAttribute('value', result.paymentMethod.id);

                    var hiddenInputSID = document.createElement('input');
                    hiddenInputSID.setAttribute('type', 'hidden');
                    hiddenInputSID.setAttribute('name', 'selectedServiceIds');
                    hiddenInputSID.setAttribute('value', subscriptionServicePayment.SSID);

                    var hiddenInputTP = document.createElement('input');
                    hiddenInputTP.setAttribute('type', 'hidden');
                    hiddenInputTP.setAttribute('name', 'totalPrice');
                    hiddenInputTP.setAttribute('value', discountDetails.TotalPrice);

                    var hiddenInputSubP = document.createElement('input');
                    hiddenInputSubP.setAttribute('type', 'hidden');
                    hiddenInputSubP.setAttribute('name', 'subscriptionPrice');
                    hiddenInputSubP.setAttribute('value', discountDetails.SubPrice);

                    var hiddenInputSubName = document.createElement('input');
                    hiddenInputSubName.setAttribute('type', 'hidden');
                    hiddenInputSubName.setAttribute('name', 'selectedSubscriptionName');
                    hiddenInputSubName.setAttribute('value', subscriptionServicePayment.SubName);

                    var hiddenInputSubDP = document.createElement('input');
                    hiddenInputSubDP.setAttribute('type', 'hidden');
                    hiddenInputSubDP.setAttribute('name', 'subscriptionDiscount');
                    hiddenInputSubDP.setAttribute('value', discountDetails.SubDiscount);

                    var hiddenInputSerDP = document.createElement('input');
                    hiddenInputSerDP.setAttribute('type', 'hidden');
                    hiddenInputSerDP.setAttribute('name', 'serviceDiscount');
                    hiddenInputSerDP.setAttribute('value', discountDetails.ServiceDiscount);

                    var hiddenInputSubPromoCode = document.createElement('input');
                    hiddenInputSubPromoCode.setAttribute('type', 'hidden');
                    hiddenInputSubPromoCode.setAttribute('name', 'subscriptionPromoCode');
                    hiddenInputSubPromoCode.setAttribute('value', discountDetails.SubPromoCode);

                    var hiddenInputSerPromoCode = document.createElement('input');
                    hiddenInputSerPromoCode.setAttribute('type', 'hidden');
                    hiddenInputSerPromoCode.setAttribute('name', 'servicePromoCode');
                    hiddenInputSerPromoCode.setAttribute('value', discountDetails.SerPromoCode);

                    var hiddenInputIsSerPromoCodeApplied = document.createElement('input');
                    hiddenInputIsSerPromoCodeApplied.setAttribute('type', 'hidden');
                    hiddenInputIsSerPromoCodeApplied.setAttribute('name', 'isServicePromoCode');
                    hiddenInputIsSerPromoCodeApplied.setAttribute('value', discountDetails.IsSerPromoCodeApplied);

                    var hiddenInputIsSubPromoCodeApplied = document.createElement('input');
                    hiddenInputIsSubPromoCodeApplied.setAttribute('type', 'hidden');
                    hiddenInputIsSubPromoCodeApplied.setAttribute('name', 'isSubscriptionPromoCode');
                    hiddenInputIsSubPromoCodeApplied.setAttribute('value', discountDetails.IsSubPromoCodeApplied);

                    form.appendChild(hiddenInput);
                    form.appendChild(hiddenInputSID);
                    form.appendChild(hiddenInputTP);
                    form.appendChild(hiddenInputSubP);
                    form.appendChild(hiddenInputSubName);
                    form.appendChild(hiddenInputSubDP);
                    form.appendChild(hiddenInputSerDP);
                    form.appendChild(hiddenInputSubPromoCode);
                    form.appendChild(hiddenInputSerPromoCode);
                    form.appendChild(hiddenInputIsSerPromoCodeApplied);
                    form.appendChild(hiddenInputIsSubPromoCodeApplied);

                    var x = document.getElementById("snackbar");
                    x.className = "show";
                    setTimeout(function () { x.className = x.className.replace("show", ""); }, 5000);


                    // post form to server
                    $.post(subscriptionServicePayment.MakeSubscriptionServicePayment,
                        {
                            SourceToken: result.paymentMethod.id,
                            SelectedServiceIds: subscriptionServicePayment.SSID,
                            TotalPrice: parseFloat(discountDetails.ServicePrice) + parseFloat(discountDetails.SubPrice),
                            SubscriptionPrice: discountDetails.SubPrice,
                            SelectedSubscriptionName: subscriptionServicePayment.SubName,
                            SubscriptionDiscountPrice: discountDetails.SubDiscount,
                            ServiceDiscountPrice: discountDetails.SerDiscount,
                            SubscriptionPromoCode: discountDetails.SubPromoCode,
                            ServicePromoCode: discountDetails.SerPromoCode,
                            IsServicePromoCodeApplied: discountDetails.IsSerPromoCodeApplied,
                            IsSubscriptionPromoCodeApplied: discountDetails.IsSubPromoCodeApplied,
                            SubscriptionPromoCodeId: discountDetails.SubscriptionPromoCodeId,
                            SubscriptionCouponCodeId: discountDetails.SubscriptionCouponCodeId
                        }, function (response, status) {
                        if (response.status) {
                            swal({
                                title: "Done!",
                                text: response.message,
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
                            $("#btnSubscriptionServicePayment").attr("disabled", false);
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