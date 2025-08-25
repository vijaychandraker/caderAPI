namespace CaderAPI.Models
{
    public class UserRecord
    {
        public int EntryID { get; set; }
        public int DistID { get; set; }
        public int BlockID { get; set; }
        public int GPID { get; set; }
        public int VillageID { get; set; }
        public int SHGID { get; set; }
        public int MemberID { get; set; }
        public string MobileNo { get; set; }

        public string? Q1 { get; set; }
        public string? Q2 { get; set; }
        public string? Q3 { get; set; }
        public byte[]? Q4 { get; set; }   // File Upload
        public string? Q5 { get; set; }
        public string? Q6 { get; set; }
        public string? Q7 { get; set; }
        public DateTime? Q8 { get; set; } // Date
        public string? Q9 { get; set; }
        public string? Q10 { get; set; }
        public string? Q11 { get; set; }
        public string? Q12 { get; set; }
        public DateTime? Q13 { get; set; } // Date
        public string? Q14 { get; set; }
        public string? Q15 { get; set; }
    }
}
