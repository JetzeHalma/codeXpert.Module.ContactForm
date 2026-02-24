using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace codeXpert.Module.ContactForm.Models
{
    [Table("codeXpertContactForm")]
    public class ContactForm
    {
        public int SiteId { get; set; }
        public int VisitorId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public string Title { get; set; }
        public string Recipient { get; set; }
        public string Response { get; set; }
        public string IP_Address { get; set; }

        [NotMapped]
        public string Fax { get; set; } // Honeypot field

        [NotMapped]
        public string SendToEmail { get; set; } // Honeypot field
        [NotMapped]
        public string SendToName { get; set; } // Honeypot field

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }
}
