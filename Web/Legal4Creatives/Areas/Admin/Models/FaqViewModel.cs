using System.ComponentModel.DataAnnotations;

namespace Legal4Creatives.Areas.Admin.Models
{
    /// <summary>
    /// Faq View Model
    /// </summary>
    /// Created By :- Pranjal Chaudhari

    public class FaqViewModel
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        //  [HiddenInput(DisplayValue = false)]
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the Question.
        /// </summary>
        /// <value>
        /// Question
        /// </value>
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(500, ErrorMessage = "{0} cannot be longer than 500 characters.")]
        [Display(Name = "Question")]
        public string Question { get; set; }

        /// <summary>
        /// Gets or sets the Answer.
        /// </summary>
        /// <value>
        /// The Answer.
        /// </value>
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(1000, ErrorMessage = "{0} cannot be longer than 1000 characters.")]
        [Display(Name = "Answer")]

        public string Answer { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        // [Required(ErrorMessage = "{0} is required.")]
        public sbyte Status { get; set; }

        /// <summary>
        /// Gets or sets the display order.
        /// </summary>
        /// <value>
        /// The display order.
        /// </value>
        [Display(Name = "Display Order")]
        [Required(ErrorMessage = "{0} is required.")]
        public int DisplayOrder { get; set; }
    }
}
