namespace ZioReseller.Models
{
    public class ZioSchoolUserViewModel
    {
        public int UserID { get; set; }

        public string UserName { get; set; } = "";

        public string LoginName { get; set; } = "";

        public string EmailID { get; set; } = "";

        public string Role { get; set; } = "";

        public DateTime? CreationDate { get; set; }
    }
}
