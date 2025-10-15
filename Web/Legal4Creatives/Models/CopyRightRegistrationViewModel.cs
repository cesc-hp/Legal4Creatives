using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace Legal4Creatives.Models
{
    public class CopyRightRegistrationViewModel
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string UserServicePurchasedId { get; set; }

        [Display(Name = "Title of Work")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(500, ErrorMessage = "{0} cannot be longer than 500 characters.")]
        [RegularExpression("^(?=.{1,300}$)[a-zA-Z]+(?:[-'\\s][a-zA-Z]+)*$", ErrorMessage = "Please enter a valid {0}")]
        public string TitleOfWork { get; set; }

        [Display(Name = "Previous or Alternate Title")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(500, ErrorMessage = "{0} cannot be longer than 500 characters.")]
        [RegularExpression("^(?=.{1,400}$)[a-zA-Z]+(?:[-'\\s][a-zA-Z]+)*$", ErrorMessage = "Please enter a valid {0}")]

        public string PreviousOrAlternateTitle { get; set; }

        [Display(Name = "Nature of Work")]
        [Required(ErrorMessage = "{0} is required.")]
        public short NatureOfWork { get; set; }

        [Display(Name = "Is Author work made for hire")]
        [Required(ErrorMessage = "{0} is required.")]
        public short IsAuthorWorkMadeForHire { get; set; }
        public string CopyRightAuthorDob { get; set; }

        [Display(Name = "CopyRight Author Year of Death")]
        [Required(ErrorMessage = "{0} is required.")]
        public string CopyRightAuthorDod { get; set; }

        [Display(Name = "Author's citizenship or place of domicile")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(500, ErrorMessage = "{0} cannot be longer than 500 characters.")]
        public string CitizenshipOrDomicile { get; set; }

        [Display(Name = "Nature of Authorship")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(500, ErrorMessage = "{0} cannot be longer than 500 characters.")]
        public string NatureOfAuthorship { get; set; }

        [Display(Name = "Creation of work completed")]
        [Required(ErrorMessage = "{0} is required.")]
        public string CreationWorkYear { get; set; }
        public string DateOfPublication { get; set; }

        [Display(Name = "Address")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(1000, ErrorMessage = "{0} cannot be longer than 1000 characters.")]
        public string CcAddress { get; set; }

        [Display(Name = "Phone")]
        [Required(ErrorMessage = "{0} is required.")]
        [MinLength(14, ErrorMessage = "Invalid Phone Number")]
        [MaxLength(14, ErrorMessage = "Invalid Phone Number")]
        public string CcPhone { get; set; }

        [Display(Name = "Email Address")]
        [Required(ErrorMessage = "{0} is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        [RegularExpression(@"^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$", ErrorMessage = "Please enter a valid email address")]
        [DataType(DataType.EmailAddress)]
        [StringLength(255, ErrorMessage = "{0} cannot be longer than 255 characters.")]
        public string CcEmail { get; set; }

        [Display(Name = "Registration of work")]
        [Required(ErrorMessage = "{0} is required.")]
        public short RegistrationOfWork { get; set; }
        
        [Display(Name = "Version of Work")]
        [Required(ErrorMessage = "{0} is required.")]
        public short WorkVersion { get; set; }

        [Display(Name = "Additional Notes and Comments")]
        [StringLength(800, ErrorMessage = "{0} cannot be longer than 800 characters.")]
        public string AdditionalNotes { get; set; }
        public string SubmitWorkFilePath { get; set; }

        [Display(Name = "Print Name")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(500, ErrorMessage = "{0} cannot be longer than 500 characters.")]
        [RegularExpression("^(?=.{1,300}$)[a-zA-Z]+(?:[-'\\s][a-zA-Z]+)*$", ErrorMessage = "Please enter a valid {0}")]
        public string PrintName { get; set; }

        [Display(Name = "Signature Name")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(300, ErrorMessage = "{0} cannot be longer than 00 characters.")]
        [RegularExpression("^(?=.{1,300}$)[a-zA-Z]+(?:[-'\\s][a-zA-Z]+)*$", ErrorMessage = "Please enter a valid {0}")]
        public string Signature { get; set; }
        public string Date { get; set; }
        public short Status { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }

        // for submit of work file upload
        [Required(ErrorMessage = "Copy of work with CopyRight Office Required")]
        [DataType(DataType.Upload)]
        public IFormFile SubmitOfWorkFile { get; set; }
        public DateTime? LLCCopyRightAuthorDob { get; set; }
        public DateTime? LLCDateOfPublication { get; set; }
        public DateTime? LLCDate { get; set; }
        public string PreviewFilePath { get; set; }
    }
}
