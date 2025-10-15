using System;

namespace Legal4Creatives.Model.Admin
{
    public class AdminEmailTemplateModel : BaseModel
    {
        public Guid? Id { get; set; }
        public string Key { get; set; }
        public string Title { get; set; }
        public string Subject { get; set; }
        public string FromEmail { get; set; }
        public string FromName { get; set; }
        public string Body { get; set; }
    }
}
