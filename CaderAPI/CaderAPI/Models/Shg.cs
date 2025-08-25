namespace CaderAPI.Models
{
    public class Shg
    {
        public int SHGID { get; set; }
        public int VillageID { get; set; }
        public int GPID { get; set; }
        public int BlockID { get; set; }
        public int DistID { get; set; }
        public string ShgName { get; set; } = string.Empty;
    }
}
