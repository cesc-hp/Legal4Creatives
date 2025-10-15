using Evince.Utility;
using Legal4Creatives.Model.User;
using Legal4Creatives.Models;
using Legal4Creatives.Service.Contract.User;
using Microsoft.AspNetCore.Mvc;

namespace Legal4Creatives.Controllers
{
    /// <summary>
    /// Contact Us Controller
    /// Created By:- Pranjal Chaudhari
    /// </summary>
    /// <seealso cref="Microsoft.AspNetCore.Mvc.Controller" />
    public class ContactUsController : BaseController
    {

        #region || *** Private Variables *** ||
        private readonly IContactUsService _contactUsService;
        #endregion

        #region || *** CTOR *** ||
        public ContactUsController(IContactUsService contactUsService)
        {
            _contactUsService = contactUsService;
        }
        #endregion

        #region || *** Methods *** ||

        /// <summary>
        /// Contact Us Screen
        /// </summary>
        [Route(RoutingHelpers.ContactUs)]
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Contact Us mail send method
        /// </summary>
        [HttpPost]
        public IActionResult SendContactUsMail(ContactUsViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.PhoneNumber))
            {
                ModelState.AddModelError("PhoneNumber", StateCityErrorMessages.PhoneNumberNull);
            }
            else
            {
                model.PhoneNumber = model.PhoneNumber.Trim();
            }
            if (ModelState.IsValid)
            {
                var contactModel = model.ToType<ContactUsModel>();
                var sendMail = _contactUsService.SendContactUsMail(contactModel).Result;
                if (sendMail.Status)
                {
                    return Json(sendMail.Status);
                }
            }
            return RedirectToAction(nameof(ContactUsController.Index), "ContactUs");
        }

        [HttpPost]
        public IActionResult AddNewsLetter(string email)
        {
             
            var response = _contactUsService.AddNewsLetter(email);
            if (response.Status)
            {
                // send news letter subscription mail to user
                _contactUsService.SendNewsLetterSubscriptionMail(email);
            }
            return Json(response.Status);
        }
        #endregion

    }
}
