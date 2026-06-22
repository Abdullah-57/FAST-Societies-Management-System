using System;

namespace FastSocietiesManagement.Models
{
    public class EventRegistration
    {
        public int RegistrationID { get; set; }
        public int? StudentID { get; set; }
        public int? EventID { get; set; }
        public DateTime? RegistrationDate { get; set; }
        public string TicketPassCode { get; set; }
    }
}