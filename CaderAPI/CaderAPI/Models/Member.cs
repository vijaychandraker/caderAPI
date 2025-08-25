namespace CaderAPI.Models
{
    public class Member
    {
        public int MemberID { get; set; }
        public int SHGID { get; set; }
        public int VillageID { get; set; }
        public int GPID { get; set; }
        public int BlockID { get; set; }
        public int DistID { get; set; }
        public string ShgMemberName { get; set; } = string.Empty;
    }
}
