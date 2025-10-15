using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace Legal4Creatives.Models
{
    public class TradeMarkViewModel
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string UserServicePurchasedId { get; set; }

        [Display(Name = "Type of Trademark")]
        [Required(ErrorMessage = "{0} is required.")]
        public short TypeOfTradeMark { get; set; }

        [Display(Name = "Name of the Contact Person")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(500, ErrorMessage = "{0} cannot be longer than 500 characters.")]
        [MinLength(2, ErrorMessage = "Contact Person Name cannot be less than 2 characters.")]
        [RegularExpression("^(?=.{1,300}$)[a-zA-Z]+(?:[-'\\s][a-zA-Z]+)*$", ErrorMessage = "Please enter a valid {0}")]
        public string ContactPersonName { get; set; }

        [Display(Name = "Address")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(1000, ErrorMessage = "{0} cannot be longer than 1000 characters.")]
        public string Address { get; set; }

        [Display(Name = "Telephone")]
        [Required(ErrorMessage = "{0} is required.")]
        [MinLength(14, ErrorMessage = "Invalid Phone Number")]
        [MaxLength(14, ErrorMessage = "Invalid Phone Number")]
        public string TelePhone { get; set; }

        [Display(Name = "Email Address")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        [Required(ErrorMessage = "{0} is required.")]
        [RegularExpression(@"^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$", ErrorMessage = "Please enter a valid email address")]
        [DataType(DataType.EmailAddress)]
        [StringLength(255, ErrorMessage = "{0} cannot be longer than 255 characters.")]
        public string Email { get; set; }

        [Display(Name = "Owner of the Trademark")]
        [Required(ErrorMessage = "{0} is required.")]
        public short OwnerOfTheTradeMark { get; set; }

        [Display(Name = "Individual/Sole Proprietor")]
        [StringLength(500, ErrorMessage = "{0} cannot be longer than 500 characters.")]
        public string IndividualSoleProprietor { get; set; }
         
        [Display(Name = "Name")]
        [StringLength(100, ErrorMessage = "{0} cannot be longer than 100 characters.")]
        [MinLength(2, ErrorMessage = "Individual Name cannot be less than 2 characters.")]
        [RegularExpression("^(?=.{1,90}$)[a-zA-Z]+(?:[-'\\s][a-zA-Z]+)*$", ErrorMessage = "Please enter a valid {0}")]
        public string IndividualName { get; set; }

        [Display(Name = "Business Name")]
        [StringLength(500, ErrorMessage = "{0} cannot be longer than 500 characters.")]
        [RegularExpression("^(?=.{1,400}$)[a-zA-Z]+(?:[-'\\s][a-zA-Z]+)*$", ErrorMessage = "Please enter a valid {0}")]
        public string IndividualBusinessName { get; set; }

        [Display(Name = "Address")]
        [StringLength(1000, ErrorMessage = "{0} cannot be longer than 1000 characters.")]
        public string IndividualAddress { get; set; }

        [Display(Name = "Partnership Name")]
        [StringLength(500, ErrorMessage = "{0} cannot be longer than 500 characters.")]
        [RegularExpression("^(?=.{1,500}$)[a-zA-Z]+(?:[-'\\s][a-zA-Z]+)*$", ErrorMessage = "Please enter a valid {0}")]
        public string PartnershipName { get; set; }

        [Display(Name = "State Organized")]
        [StringLength(500, ErrorMessage = "{0} cannot be longer than 500 characters.")]
        public string PartnerShipStateOrganized { get; set; }

        [Display(Name = "Address")]
        [StringLength(1000, ErrorMessage = "{0} cannot be longer than 1000 characters.")]
        public string PartnershipAddress { get; set; }

        [Display(Name = "General Partner")]
        [StringLength(500, ErrorMessage = "{0} cannot be longer than 500 characters.")]
        public string PartnershipGeneralPartner { get; set; }

        [Display(Name = "State Organized")]
        [StringLength(500, ErrorMessage = "{0} cannot be longer than 500 characters.")]
        public string GeneralPartnerStateOrganized { get; set; }


        [Display(Name = "Name of Person authorized to file the Application")]
        [StringLength(500, ErrorMessage = "{0} cannot be longer than 500 characters.")]
        [MinLength(2, ErrorMessage = "Name cannot be less than 2 characters.")]
        [RegularExpression("^(?=.{1,300}$)[a-zA-Z]+(?:[-'\\s][a-zA-Z]+)*$", ErrorMessage = "Please enter a valid {0}")]
        public string NameOfPersonAuthorizedToApplication { get; set; }

        [Display(Name = "Title")]
        [StringLength(500, ErrorMessage = "{0} cannot be longer than 500 characters.")]
        [RegularExpression("^(?=.{1,400}$)[a-zA-Z]+(?:[-'\\s][a-zA-Z]+)*$", ErrorMessage = "Please enter a valid {0}")]
        public string PartnershipTitle { get; set; }

        [Display(Name = "Company Name")]
        [StringLength(500, ErrorMessage = "{0} cannot be longer than 500 characters.")]
        [RegularExpression("^(?=.{1,500}$)[a-zA-Z]+(?:[-'\\s][a-zA-Z]+)*$", ErrorMessage = "Please enter a valid {0}")]
        public string CllcCompanyName { get; set; }

        [Display(Name = "State Organized")]
        [StringLength(500, ErrorMessage = "{0} cannot be longer than 500 characters.")]
        public string CllcStateOrganized { get; set; }

        [Display(Name = "Address")]
        [StringLength(1000, ErrorMessage = "{0} cannot be longer than 1000 characters.")]
        public string CllcAddress { get; set; }

        [Display(Name = "Registered Agent")]
        [StringLength(500, ErrorMessage = "{0} cannot be longer than 500 characters.")]
        public string CllcRegisteredAgent { get; set; }

        [Display(Name = "Name of Person authorized to file the Application")]
        [StringLength(500, ErrorMessage = "{0} cannot be longer than 500 characters.")]
        [MinLength(2, ErrorMessage = "Person Name cannot be less than 2 characters.")]
        [RegularExpression("^(?=.{1,500}$)[a-zA-Z]+(?:[-'\\s][a-zA-Z]+)*$", ErrorMessage = "Please enter a valid {0}")]
        public string CllcPersonName { get; set; }

        [Display(Name = "Title")]
        [StringLength(500, ErrorMessage = "{0} cannot be longer than 500 characters.")]
        [RegularExpression("^(?=.{1,500}$)[a-zA-Z]+(?:[-'\\s][a-zA-Z]+)*$", ErrorMessage = "Please enter a valid {0}")]
        public string CllcTitle { get; set; }

        [Display(Name = "Describe the mark for registration")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(1000, ErrorMessage = "{0} cannot be longer than 1000 characters.")]
        public string DescribeTheMark { get; set; }

        [Display(Name = "Include color as a Mark")]
        [Required(ErrorMessage = "{0} is required.")]
        public short IncludeColorAsMark { get; set; }
        public string FirstDateCommerce { get; set; }
        public string FirstDateAnywhere { get; set; }
        public string EstimatedDate { get; set; }

        [Display(Name = "Federal Application or registration")]
        [Required(ErrorMessage = "{0} is required.")]
        public short IsAnyFedralApplications { get; set; }

        [Display(Name = "Federal application or registration information")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(1000, ErrorMessage = "{0} cannot be longer than 1000 characters.")]
        public string FedralApplicationInformation { get; set; }

        [Display(Name = "Print Name")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(100, ErrorMessage = "{0} cannot be longer than 500 characters.")]
        [RegularExpression("^(?=.{1,100}$)[a-zA-Z]+(?:[-'\\s][a-zA-Z]+)*$", ErrorMessage = "Please enter a valid {0}")]
        public string PrintName { get; set; }

        [Display(Name = "Signature Name")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(100, ErrorMessage = "{0} cannot be longer than 100 characters.")]
        [RegularExpression("^(?=.{1,100}$)[a-zA-Z]+(?:[-'\\s][a-zA-Z]+)*$", ErrorMessage = "Please enter a valid {0}")]
        public string Signature { get; set; }
        public string Date { get; set; }
        public short Status { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }

        public DateTime? TradeMarkFirstDateCommerce { get; set; }
        public DateTime? TradeMarkFirstDateAnywhere { get; set; }
        public DateTime? TradeMarkEstimatedDate { get; set; }
        public DateTime? TradeMarkDate { get; set; }
        public string DesignMarkLogoFilePath { get; set; }

        [Required(ErrorMessage = "Logo file is required")]
        [DataType(DataType.Upload)]
        public IFormFile LogoFile { get; set; }     

        public string LogoFilePreviewFilePath { get; set; }
    }
}
