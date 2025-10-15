using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Legal4Creatives.Models
{
    public class UserProfileViewModel
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the =first name.
        /// </summary>
        /// <value>
        /// The first name.
        /// </value>
        [Display(Name = "First Name")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(100, ErrorMessage = "{0} cannot be longer than 100 characters.")]
        [MinLength(2, ErrorMessage = "First Name cannot be less than 2 characters.")]
        [RegularExpression("^(?=.{1,40}$)[a-zA-Z]+(?:[-'\\s][a-zA-Z]+)*$", ErrorMessage = "Please enter a valid First Name")]
        public string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the last name.
        /// </summary>
        /// <value>
        /// The last name.
        /// </value>
        [Display(Name = "Last Name")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(100, ErrorMessage = "{0} cannot be longer than 100 characters.")]
        [MinLength(2, ErrorMessage = "Last Name cannot be less than 2 characters.")]
        [RegularExpression("^(?=.{1,40}$)[a-zA-Z]+(?:[-'\\s][a-zA-Z]+)*$", ErrorMessage = "Please enter a valid Last Name")]
        public string LastName { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        [Display(Name = "Email Address")]
        [Required(ErrorMessage = "{0} is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        [DataType(DataType.EmailAddress)]
        [RegularExpression(@"^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$", ErrorMessage = "Please enter a valid email address")]
        [StringLength(255, ErrorMessage = "{0} cannot be longer than 255 characters.")]
        [Remote("CheckExistingEmail", "Profile", ErrorMessage = "Email address already exists!")]
        public string Email { get; set; }


        /// <summary>
        /// Gets or sets the password.
        /// </summary>
        /// <value>
        /// The password.
        /// </value>
        [Display(Name = "Password")]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(20, MinimumLength = 6, ErrorMessage = "Password cannot be longer than 20 characters and less than 6 characters")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)[A-Za-z\d!#$%&'()*+,-./:;<=>?@[\]^_`{|}~]{6,20}$", ErrorMessage = "Password should be minimum 6 and maximum 20 characters and should contain atleast one uppercase letter,one lowercase letter and one numeric value")]
        public string Password { get; set; }


        ///// <summary>
        ///// Gets or sets the confirm password.
        ///// </summary>
        ///// <value>
        ///// The confirm password.
        ///// </value>
        //[Display(Name = "Confirm password")]
        //[DataType(DataType.Password)]
        //[Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        //[Required(ErrorMessage = "{0} is required.")]
        //public string ConfirmPassword { get; set; }

        /// <summary>
        /// Gets or sets the profile image path.
        /// </summary>
        /// <value>
        /// The profile image path.
        /// </value>
        public string ProfileImagePath { get; set; }

        /// <summary>
        /// Gets or sets the profile image.
        /// </summary>
        /// <value>
        /// The profile image.
        /// </value>
        public string ProfileImage { get; set; }

        /// <summary>
        /// Gets or sets the profile image.
        /// </summary>
        /// <value>
        /// The profile image.
        /// </value>
        public IFormFile Image { get; set; }

        ///// <summary>
        ///// Gets or sets the status.
        ///// </summary>
        ///// <value>
        ///// The status.
        ///// </value>
        //public string Status { get; set; }

        [Required(ErrorMessage = "{0} is required.")]
        public string Country { get; set; }

        [Required(ErrorMessage = "{0} is required.")]
        public string State { get; set; }

        [Required(ErrorMessage = "{0} is required.")]
        public string City { get; set; }

        [Display(Name = "Phone Number")]
        [Required(ErrorMessage = "{0} is required.")]
        [MinLength(14, ErrorMessage = "Invalid Phone Number")]
        [MaxLength(14, ErrorMessage = "Invalid Phone Number")]
        public string PhoneNumber { get; set; }

        //[Required(ErrorMessage = "Please accept terms and conditions")]
        //[Display(Name = "Is Terms Accepted")]
        //public bool IsTermsAccepted { get; set; }

        [Required(ErrorMessage = "{0} is required.")]
        public string Address { get; set; }

        public string Profession { get; set; }

        [Display(Name = "Company Name")]
        public string CompanyName { get; set; }

        [Display(Name = "Company Email")]
        [EmailAddress(ErrorMessage = "Please enter a valid company email address")]
        [DataType(DataType.EmailAddress)]
        [RegularExpression(@"^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$", ErrorMessage = "Please enter a valid company email address")]
        public string CompanyEmail { get; set; }

        [Display(Name = "Company Address")]
        public string CompanyAddress { get; set; }

        public string Industry { get; set; }

        // status check properties
        public bool IsUserSubscribed { get; set; }
        public bool IsUserHasAnyServicePurchased { get; set; }
    }
}
