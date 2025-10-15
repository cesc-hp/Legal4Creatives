using System;
using System.ComponentModel.DataAnnotations;

namespace Legal4Creatives.Model.Admin
{
  public  class AdminNewsLetterModel : BaseModel
    {
       

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
    }
}
