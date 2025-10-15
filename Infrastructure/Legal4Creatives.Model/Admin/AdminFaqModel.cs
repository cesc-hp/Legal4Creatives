using System;

namespace Legal4Creatives.Model.Admin
{
    /// <summary>
    /// Faq Model
    /// </summary>
    /// Created By: - Pranjal Chaudhari

    public class AdminFaqModel : BaseModel
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier
        public Guid? Id { get; set; }

        /// <summary>
        /// Gets or sets the Question.
        /// </summary>
        /// <value>
        /// Question
        /// </value>
        public string Question { get; set; }

        /// <summary>
        /// Gets or sets the Answer.
        /// </summary>
        /// <value>
        /// The Answer.
        /// </value>
        public string Answer { get; set; }

        /// <summary>
        /// Gets or sets the display order.
        /// </summary>
        /// <value>
        /// The display order.
        /// </value>
        public int DisplayOrder { get; set; }
    }
}
