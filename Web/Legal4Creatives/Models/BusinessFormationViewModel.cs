using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.ComponentModel.DataAnnotations;

namespace Legal4Creatives.Models
{
    public class BusinessFormationViewModel
    {
        public string UserId { get; set; }
        public string UserServicePurchaseId { get; set; }

        [Display(Name = "Limited Liability Company Name")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(500, ErrorMessage = "{0} cannot be longer than 500 characters.")]
        [RegularExpression("^(?=.{1,400}$)[a-zA-Z]+(?:[-'\\s][a-zA-Z]+)*$", ErrorMessage = "Please enter a valid {0}")]
        public string Llcname { get; set; }


        [Display(Name = "Street Address")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(1000, ErrorMessage = "{0} cannot be longer than 1000 characters.")]
        public string IsaStreetAddress { get; set; }

        [Display(Name = "City")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(400, ErrorMessage = "{0} cannot be longer than 400 characters.")]
        public string IsaCity { get; set; }

        [Display(Name = "State")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(400, ErrorMessage = "{0} cannot be longer than 400 characters.")]
        public string IsaState { get; set; }

        [Display(Name = "Zip/Postal Code")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(5, ErrorMessage = "{0} cannot be longer than 5 characters.")]
        public string IsaZipPostalCode { get; set; }

        [Display(Name = "Street Address")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(1000, ErrorMessage = "{0} cannot be longer than 1000 characters.")]
        public string ImaStreetAddress { get; set; }

        [Display(Name = "City")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(400, ErrorMessage = "{0} cannot be longer than 400 characters.")]
        public string ImaCity { get; set; }

        [Display(Name = "State")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(400, ErrorMessage = "{0} cannot be longer than 400 characters.")]
        public string ImaState { get; set; }

        [Display(Name = "Zip/Postal Code")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(5, ErrorMessage = "{0} cannot be longer than 5 characters.")]
        public string ImaZipPostalCode { get; set; }
        public string TypeOfServiceProcess { get; set; }


        [Display(Name = "First and Last Name")]
        [MinLength(2, ErrorMessage = "Individual First & Last Name cannot be less than 2 characters.")]
        [StringLength(200, ErrorMessage = "{0} cannot be longer than 200 characters.")]
        [RegularExpression("^(?=.{1,180}$)[a-zA-Z]+(?:[-'\\s][a-zA-Z]+)*$", ErrorMessage = "Please enter a valid {0}")]
        public string IndividualFirstLastName { get; set; }

        [Display(Name = "Street Address")]
        [StringLength(1000, ErrorMessage = "{0} cannot be longer than 1000 characters.")]
        public string IndividualStreetAddress { get; set; }

        [Display(Name = "City")]
        [StringLength(400, ErrorMessage = "{0} cannot be longer than 400 characters.")]
        public string IndividualCity { get; set; }

        [Display(Name = "State")]
        [StringLength(400, ErrorMessage = "{0} cannot be longer than 400 characters.")]
        public string IndividualState { get; set; }

        [Display(Name = "Zip/Postal Code")]
        [StringLength(5, ErrorMessage = "{0} cannot be longer than 5 characters.")]
        public string IndividualZipPostalCode { get; set; }

        [Display(Name = "Information for California Registered Corporate Agent (1505)")]
        [StringLength(500, ErrorMessage = "{0} cannot be longer than 500 characters.")]
        public string AgentInformation { get; set; }


        [Display(Name = "Organizer Name")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(200, ErrorMessage = "{0} cannot be longer than 200 characters.")]
        [RegularExpression("^(?=.{1,80}$)[a-zA-Z]+(?:[-'\\s][a-zA-Z]+)*$", ErrorMessage = "Please enter a valid {0}")]
        public string OrganizerName { get; set; }

        [Display(Name = "Organizer Email Address")]
        [Required(ErrorMessage = "{0} is required.")]
        [RegularExpression(@"^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$", ErrorMessage = "Please enter a valid organizer email address")]
        [DataType(DataType.EmailAddress)]
        [StringLength(255, ErrorMessage = "{0} cannot be longer than 255 characters.")]
        public string OrganizerEmail { get; set; }

        [Display(Name = "Organizer Re-Enter Email Address")]
        [Required(ErrorMessage = "{0} is required.")]
        [RegularExpression(@"^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$", ErrorMessage = "Please enter a valid organizer email address")]
        [Compare("OrganizerEmail", ErrorMessage = "The organizer email address and re entered organizer email address do not match.")]
        [DataType(DataType.EmailAddress)]
        [StringLength(255, ErrorMessage = "{0} cannot be longer than 255 characters.")]
        public string OrganizerReEnterEmail { get; set; }

        public string FutureFileDate { get; set; }
        public short Status { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }

        [Display(Name = "LLC Identifier")]
        [Required(ErrorMessage = "{0} is required.")]
        public short LLCidentifier { get; set; }

        [Display(Name = "LLC Management Structure")]
        [Required(ErrorMessage = "{0} is required.")]
        public short LLCmanagementStructure { get; set; }
        public short LLCTypeOfProcess { get; set; }

        [Display(Name = "Future File Date")]
        [Required(ErrorMessage = "{0} is required.")]
        public short LLCIsFutureFileDateSelect { get; set; }
        public DateTime? LLCFutureFileDate { get; set; }

    }
}
