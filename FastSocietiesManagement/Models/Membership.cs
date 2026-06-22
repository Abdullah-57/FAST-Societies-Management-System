namespace FastSocietiesManagement.Models
{
    public class Membership
    {
        public int MembershipID { get; set; }
        public int StudentID { get; set; }
        public int SocietyID { get; set; }
        public string Status { get; set; }
    }
}