using System;

namespace Legal4Creatives.Model.User
{
    /// <summary>
    /// Faq Management Model
    /// </summary>
    /// Created By: - Pranjal Chaudhari
    public class FaqManagementModel : BaseModel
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
