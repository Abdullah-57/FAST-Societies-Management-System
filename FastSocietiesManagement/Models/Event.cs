using System;

namespace FastSocietiesManagement.Models
{
    public class Event
    {
        public int EventID { get; set; }
        public int? SocietyID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime? EventDate { get; set; }
        public string ApprovalStatus { get; set; }
    }
}