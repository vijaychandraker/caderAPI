namespace CaderAPI.Models
{
    public class Village
    {
        public int VillageID { get; set; }
        public int GPID { get; set; }
        public int BlockID { get; set; }
        public int DistID { get; set; }
        public string VillageName { get; set; } = string.Empty;
    }
}
