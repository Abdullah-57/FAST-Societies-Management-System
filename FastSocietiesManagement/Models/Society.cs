namespace FastSocietiesManagement.Models
{
    public class Society
    {
        public int SocietyID { get; set; }
        public int? HeadUserID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ApprovalStatus { get; set; }
    }
}