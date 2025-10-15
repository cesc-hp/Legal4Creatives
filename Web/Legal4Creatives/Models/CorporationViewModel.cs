using System;
using System.ComponentModel.DataAnnotations;

namespace Legal4Creatives.Models
{
    public class CorporationViewModel
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string UserServicePurchasedId { get; set; }
        public short IsCorporationStatementConfirmed { get; set; }

        [Display(Name = "Corporation Name")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(500, ErrorMessage = "{0} cannot be longer than 500 characters.")]
        [RegularExpression("^(?=.{1,450}$)[a-zA-Z]+(?:[-'\\s][a-zA-Z]+)*$", ErrorMessage = "Please enter a valid {0}")]
        public string CorporationName { get; set; }

        [Display(Name = "Country")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(100, ErrorMessage = "{0} cannot be longer than 100 characters.")]
        public string IsaCountry { get; set; }

        [Display(Name = "Street Address")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(1000, ErrorMessage = "{0} cannot be longer than 1000 characters.")]
        public string IsaStreetAddress { get; set; }

        [Display(Name = "City")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(400, ErrorMessage = "{0} cannot be longer than 400 characters.")]
        public string IsaCity { get; set; }

        [Display(Name = "Country")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(100, ErrorMessage = "{0} cannot be longer than 100 characters.")]
        public string ImaCountry { get; set; }

        [Display(Name = "Street Address")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(1000, ErrorMessage = "{0} cannot be longer than 1000 characters.")]
        public string ImaStreetAddress { get; set; }

        [Display(Name = "City")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(400, ErrorMessage = "{0} cannot be longer than 400 characters.")]
        public string ImaCity { get; set; }
        public short TypeOfServiceProcess { get; set; }
        public string CorportationTypeOfServiceProcess { get; set; }

        [Display(Name = "First and Last Name")]
        [StringLength(800, ErrorMessage = "{0} cannot be longer than 800 characters.")]
        [MinLength(2, ErrorMessage = "Individual First & Last Name cannot be less than 2 characters.")]
        [RegularExpression("^(?=.{1,200}$)[a-zA-Z]+(?:[-'\\s][a-zA-Z]+)*$", ErrorMessage = "Please enter a valid {0}")]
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
        
        [Display(Name = "Total Number of Shares")]
        [Required(ErrorMessage = "{0} is required.")]
        [Range(0, 999999, ErrorMessage ="{0} will be greater than 0 and cannot be longer than 999999")]
        [RegularExpression("^[0-9]+$",ErrorMessage ="Decimal Value Not allowed, Enter only Integer value as Total number of Shares")]
        public int TotalNumberOfShares { get; set; }

        [Display(Name = "Filling Date Selection")]
        [Required(ErrorMessage = "{0} is required.")]
        public short FillingDateSelection { get; set; }
        public string FutureFileDate { get; set; }
        public DateTime? CorporationFutureFileDate { get; set; }
        public short Status { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }

    }
}
