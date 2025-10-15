namespace Legal4Creatives.Models
{   /// <summary>
    /// Faq Management View Model
    /// </summary>
    /// Created By :- Pranjal Chaudhari
    public class FaqManagementViewModel
    {
        public string Id { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
        public sbyte Status { get; set; }
        public int DisplayOrder { get; set; }
    }
}
