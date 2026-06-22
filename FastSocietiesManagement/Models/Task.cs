namespace FastSocietiesManagement.Models
{
    public class Task
    {
        public int TaskID { get; set; }
        public int? SocietyID { get; set; }
        public int? AssignedToStudentID { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
    }
}